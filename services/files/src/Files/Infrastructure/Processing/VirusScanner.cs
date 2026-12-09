using System.Text;

namespace SikkhaMontri.Files.Infrastructure.Processing;

/// <summary>Virus scan. ClamAV in production; the fake used locally and in tests rejects the standard EICAR test file.</summary>
public interface IVirusScanner
{
    /// <returns>null when clean, otherwise the threat name.</returns>
    Task<string?> ScanAsync(Stream content, CancellationToken ct);
}

public sealed class FakeVirusScanner : IVirusScanner
{
    private static readonly byte[] Eicar = Encoding.ASCII.GetBytes("EICAR-STANDARD-ANTIVIRUS-TEST-FILE");

    public async Task<string?> ScanAsync(Stream content, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        await content.CopyToAsync(ms, ct);
        return ms.GetBuffer().AsSpan(0, (int)ms.Length).IndexOf(Eicar) >= 0 ? "Eicar-Test-Signature" : null;
    }
}
