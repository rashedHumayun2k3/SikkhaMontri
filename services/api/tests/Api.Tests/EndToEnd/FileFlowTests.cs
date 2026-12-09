using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using SikkhaMontri.Api.Tests.Infrastructure;
using SikkhaMontri.Files.Application;
using SikkhaMontri.Files.Infrastructure.Processing;
using SikkhaMontri.Modules.Identity.Application.Me;

namespace SikkhaMontri.Api.Tests.EndToEnd;

/// <summary>Main API + File Service together: JWKS (T1.2), upload flow (T1.4), internal API (T1.5), profile photo (T1.6).</summary>
public class FileFlowTests(EndToEndFixture fx) : IClassFixture<EndToEndFixture>
{
    private HttpClient FilesClient(string accessToken)
    {
        var c = fx.Files.CreateClient();
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return c;
    }

    private static string Path(string url) => new Uri(url).PathAndQuery;

    /// <summary>Request a slot, PUT the bytes, complete. Returns the complete response.</summary>
    private async Task<(HttpResponseMessage Complete, string FileId)> UploadAsync(HttpClient files, string purpose, string contentType, byte[] bytes)
    {
        var slotRes = await files.PostAsJsonAsync("/v1/uploads", new { purpose, fileName = "file", contentType, sizeBytes = bytes.Length });
        slotRes.StatusCode.Should().Be(HttpStatusCode.OK, await slotRes.Content.ReadAsStringAsync());
        var slot = (await slotRes.Content.ReadFromJsonAsync<Envelope<CreateUploadResponse>>())!.Data;
        slot.FileId.Should().MatchRegex("^f_[0-9A-Za-z]{12}$");

        var put = new ByteArrayContent(bytes);
        put.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        (await fx.Files.CreateClient().PutAsync(Path(slot.UploadUrl), put)).StatusCode.Should().Be(HttpStatusCode.OK);

        return (await files.PostAsync($"/v1/uploads/{slot.FileId}/complete", null), slot.FileId);
    }

    [Fact]
    public async Task Token_from_the_main_api_is_accepted_and_a_tampered_one_rejected()
    {
        var (_, auth) = await fx.Api.SignInAsync();
        (await FilesClient(auth.AccessToken).GetAsync("/v1/files/f_000000000000")).StatusCode.Should().Be(HttpStatusCode.NotFound);

        var tampered = await FilesClient(auth.AccessToken[..^4] + "AAAA").GetAsync("/v1/files/f_000000000000");
        tampered.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await FilesClient("").GetAsync("/v1/files/f_000000000000")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Photo_uploads_end_to_end_with_exif_removed_and_thumbnails()
    {
        var (api, auth) = await fx.Api.SignInAsync();
        var files = FilesClient(auth.AccessToken);
        var jpeg = TestImages.JpegWithExif(1600, 1200, "SECRET-GPS-48.85N");
        Encoding.ASCII.GetString(jpeg).Should().Contain("Exif");

        var (complete, fileId) = await UploadAsync(files, "avatar", "image/jpeg", jpeg);
        complete.StatusCode.Should().Be(HttpStatusCode.OK);
        var file = (await complete.Content.ReadFromJsonAsync<Envelope<FileDto>>())!.Data;
        file.Status.Should().Be("ready");
        file.Width.Should().Be(1600);
        file.Variants.Keys.Should().BeEquivalentTo("thumb_200", "md_800");

        var stored = await fx.Files.CreateClient().GetByteArrayAsync(Path(file.Url!));
        var text = Encoding.ASCII.GetString(stored);
        text.Should().NotContain("Exif").And.NotContain("SECRET-GPS");
        stored[..3].Should().Equal(0xFF, 0xD8, 0xFF);

        var thumb = await fx.Files.CreateClient().GetAsync(Path(file.Variants["thumb_200"]));
        thumb.StatusCode.Should().Be(HttpStatusCode.OK);
        thumb.Headers.CacheControl!.Public.Should().BeTrue();

        var photo = await api.PutAsJsonAsync("/v1/me/photo", new { fileId });
        photo.StatusCode.Should().Be(HttpStatusCode.OK, await photo.Content.ReadAsStringAsync());
        var me = (await api.GetFromJsonAsync<Envelope<MeDto>>("/v1/me"))!.Data;
        me.AvatarUrl.Should().Be(file.Variants["md_800"]);
    }

    [Fact]
    public async Task Wrong_type_and_oversize_are_rejected()
    {
        var (_, auth) = await fx.Api.SignInAsync();
        var files = FilesClient(auth.AccessToken);

        var gif = await files.PostAsJsonAsync("/v1/uploads", new { purpose = "avatar", fileName = "a.gif", contentType = "image/gif", sizeBytes = 100 });
        gif.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await gif.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("file_type_not_allowed");

        var big = await files.PostAsJsonAsync("/v1/uploads", new { purpose = "avatar", fileName = "a.png", contentType = "image/png", sizeBytes = 3 * 1024 * 1024 });
        big.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await big.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("file_too_large");

        // Declared PNG, real content is text: caught by the magic-byte check on complete.
        var (complete, fileId) = await UploadAsync(files, "avatar", "image/png", Encoding.UTF8.GetBytes("this is not an image at all"));
        complete.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await complete.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("file_type_not_allowed");
        var status = (await files.GetFromJsonAsync<Envelope<FileDto>>($"/v1/files/{fileId}"))!.Data.Status;
        status.Should().Be("rejected");
    }

    [Fact]
    public async Task Virus_test_file_is_rejected()
    {
        var (_, auth) = await fx.Api.SignInAsync();
        var files = FilesClient(auth.AccessToken);
        var png = TestImages.Png(50, 50).Concat(Encoding.ASCII.GetBytes("X5O!P%@AP[4\\PZX54(P^)7CC)7}$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*")).ToArray();
        var (complete, _) = await UploadAsync(files, "avatar", "image/png", png);
        (await complete.Content.ReadFromJsonAsync<Envelope<FileDto>>())!.Data.Status.Should().Be("rejected");
    }

    [Fact]
    public async Task Someone_elses_file_cannot_be_attached()
    {
        var (_, owner) = await fx.Api.SignInAsync();
        var (_, fileId) = await UploadAsync(FilesClient(owner.AccessToken), "avatar", "image/png", TestImages.Png(300, 300));

        var (other, _) = await fx.Api.SignInAsync();
        var res = await other.PutAsJsonAsync("/v1/me/photo", new { fileId });
        res.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await res.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("forbidden");

        // and the other student cannot even see it
        var (_, otherAuth) = await fx.Api.SignInAsync();
        (await FilesClient(otherAuth.AccessToken).GetAsync($"/v1/files/{fileId}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Internal_api_needs_the_service_key()
    {
        var res = await fx.Files.CreateClient().PostAsJsonAsync("/internal/files/f_000000000000/attach",
            new { ownerUserId = "u_x", purpose = "avatar", refType = "user", refId = "u_x" });
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Daily_quota_returns_limit_reached()
    {
        var (_, auth) = await fx.Api.SignInAsync();
        var files = FilesClient(auth.AccessToken);
        const int mb100 = 100 * 1024 * 1024;
        for (var i = 0; i < 2; i++)
            (await files.PostAsJsonAsync("/v1/uploads", new { purpose = "support_video", fileName = "v.mp4", contentType = "video/mp4", sizeBytes = mb100 }))
                .StatusCode.Should().Be(HttpStatusCode.OK);

        var third = await files.PostAsJsonAsync("/v1/uploads", new { purpose = "support_video", fileName = "v.mp4", contentType = "video/mp4", sizeBytes = 1024 });
        third.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        (await third.Content.ReadFromJsonAsync<Problem>())!.Code.Should().Be("limit_reached");
    }

    [Fact]
    public async Task Unattached_files_are_cleaned_up_after_24_hours_and_attached_ones_kept()
    {
        var (api, auth) = await fx.Api.SignInAsync();
        var files = FilesClient(auth.AccessToken);
        var (_, loose) = await UploadAsync(files, "avatar", "image/png", TestImages.Png(100, 100));
        var (_, kept) = await UploadAsync(files, "avatar", "image/png", TestImages.Png(120, 120));
        (await api.PutAsJsonAsync("/v1/me/photo", new { fileId = kept })).StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = fx.Files.Services.CreateScope())
            await scope.ServiceProvider.GetRequiredService<FileCleanup>().RunAsync(DateTime.UtcNow.AddHours(25), CancellationToken.None);

        (await files.GetAsync($"/v1/files/{loose}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await files.GetAsync($"/v1/files/{kept}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Replacing_the_photo_releases_the_old_file()
    {
        var (api, auth) = await fx.Api.SignInAsync();
        var files = FilesClient(auth.AccessToken);
        var (_, first) = await UploadAsync(files, "avatar", "image/png", TestImages.Png(100, 100));
        var (_, second) = await UploadAsync(files, "avatar", "image/png", TestImages.Png(110, 110));
        (await api.PutAsJsonAsync("/v1/me/photo", new { fileId = first })).EnsureSuccessStatusCode();
        (await api.PutAsJsonAsync("/v1/me/photo", new { fileId = second })).EnsureSuccessStatusCode();

        // the first file can now be deleted by its owner (it is no longer attached)
        (await files.DeleteAsync($"/v1/files/{first}")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await files.DeleteAsync($"/v1/files/{second}")).StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}
