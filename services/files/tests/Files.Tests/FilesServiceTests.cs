using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using SikkhaMontri.Files.Application;
using SkiaSharp;

namespace SikkhaMontri.Files.Tests;

public class FilesServiceTests(FilesFactory files) : IClassFixture<FilesFactory>
{
    private sealed record Envelope<T>(T Data);
    private sealed record Problem(string Code);

    private HttpClient As(string userId, string role = "student")
    {
        var c = files.CreateClient();
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", files.Token(userId, role));
        return c;
    }

    private static byte[] Png(int w, int h)
    {
        using var bmp = new SKBitmap(w, h);
        using (var canvas = new SKCanvas(bmp)) canvas.Clear(SKColors.Teal);
        using var img = SKImage.FromBitmap(bmp);
        using var data = img.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private async Task<FileDto> UploadAsync(HttpClient c, string purpose, string type, byte[] bytes)
    {
        var slot = (await (await c.PostAsJsonAsync("/v1/uploads", new { purpose, fileName = "x", contentType = type, sizeBytes = bytes.Length }))
            .Content.ReadFromJsonAsync<Envelope<CreateUploadResponse>>())!.Data;
        var put = new ByteArrayContent(bytes);
        put.Headers.ContentType = new MediaTypeHeaderValue(type);
        (await files.CreateClient().PutAsync(new Uri(slot.UploadUrl).PathAndQuery, put)).EnsureSuccessStatusCode();
        var done = await c.PostAsync($"/v1/uploads/{slot.FileId}/complete", null);
        return (await done.Content.ReadFromJsonAsync<Envelope<FileDto>>())!.Data;
    }

    [Fact]
    public async Task Health_returns_200_on_its_own_database()
    {
        (await files.CreateClient().GetAsync("/health")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Upload_requires_a_valid_student_token()
    {
        (await files.CreateClient().PostAsJsonAsync("/v1/uploads", new { })).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var expired = files.CreateClient();
        expired.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", files.Token("u_a", expires: DateTime.UtcNow.AddMinutes(-5)));
        var res = await expired.GetAsync("/v1/files/f_000000000000");
        (await res.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("token_expired");

        var wrongAudience = files.CreateClient();
        wrongAudience.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", files.Token("u_a", audience: "other"));
        (await wrongAudience.GetAsync("/v1/files/f_000000000000")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Public_image_becomes_ready_with_variants()
    {
        var file = await UploadAsync(As("u_pub00001"), "avatar", "image/png", Png(1000, 500));
        file.Status.Should().Be("ready");
        file.Visibility.Should().Be("public");
        file.Url.Should().StartWith("http://files.test/public/avatar/");
        file.Variants["md_800"].Should().EndWith("/md_800.png");
        var md = await files.CreateClient().GetByteArrayAsync(new Uri(file.Variants["md_800"]).PathAndQuery);
        using var decoded = SKBitmap.Decode(md);
        decoded.Width.Should().Be(800);
        decoded.Height.Should().Be(400);
    }

    [Fact]
    public async Task Private_file_gets_a_signed_link_that_cannot_be_altered()
    {
        var c = As("u_priv0001");
        var file = await UploadAsync(c, "support_image", "image/png", Png(60, 60));
        file.Url.Should().BeNull();
        var link = (await c.GetFromJsonAsync<Envelope<FileUrlResponse>>($"/v1/files/{file.Id}/url"))!.Data;
        link.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(10), TimeSpan.FromMinutes(1));

        var path = new Uri(link.Url).PathAndQuery;
        (await files.CreateClient().GetAsync(path)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await files.CreateClient().GetAsync(path[..^2] + "xx")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Students_cannot_use_staff_purposes()
    {
        var res = await As("u_role0001").PostAsJsonAsync("/v1/uploads",
            new { purpose = "question_image", fileName = "q.png", contentType = "image/png", sizeBytes = 100 });
        res.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Upload_link_refuses_more_bytes_than_declared()
    {
        var c = As("u_size0001");
        var slot = (await (await c.PostAsJsonAsync("/v1/uploads", new { purpose = "avatar", fileName = "a.png", contentType = "image/png", sizeBytes = 10 }))
            .Content.ReadFromJsonAsync<Envelope<CreateUploadResponse>>())!.Data;
        var put = new ByteArrayContent(Png(50, 50));
        put.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        (await files.CreateClient().PutAsync(new Uri(slot.UploadUrl).PathAndQuery, put)).StatusCode.Should().Be(HttpStatusCode.RequestEntityTooLarge);
    }

    [Fact]
    public async Task Csv_import_is_accepted_for_the_right_role_and_kept_private()
    {
        var file = await UploadAsync(As("s_editor01", "content_editor"), "question_import", "text/csv", Encoding.UTF8.GetBytes("question,answer\n১+১,২\n"));
        file.Status.Should().Be("ready");
        file.Visibility.Should().Be("private");
    }

    [Fact]
    public async Task Public_paths_cannot_escape_the_bucket()
    {
        (await files.CreateClient().GetAsync("/public/..%2F..%2Fappsettings.json")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
