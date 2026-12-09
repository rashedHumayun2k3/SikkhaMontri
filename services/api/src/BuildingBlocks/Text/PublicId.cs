using System.Security.Cryptography;

namespace SikkhaMontri.BuildingBlocks.Text;

/// <summary>Short random ids for URLs and API responses (e.g. <c>u_K3x9QmPz</c>). Database integer ids never leave the server.</summary>
public static class PublicId
{
    private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    /// <param name="prefix">Type prefix without the underscore, e.g. "u" for users.</param>
    /// <param name="length">Random characters after the prefix.</param>
    public static string New(string prefix, int length = 8) => $"{prefix}_{RandomString(length)}";

    public static string RandomString(int length)
    {
        Span<char> chars = stackalloc char[length];
        for (var i = 0; i < length; i++) chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        return new string(chars);
    }
}
