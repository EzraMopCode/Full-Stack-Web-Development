namespace AddisEats.Api.Validation;

// The only check that verifies rather than asks: every image
// format begins with a known signature.
public static class FileSignature
{
    private static readonly Dictionary<string, byte[][]> Signatures =
        new()
        {
            [".jpg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
            [".jpeg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
            [".png"] = new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
            [".webp"] = new[] { new byte[] { 0x52, 0x49, 0x46, 0x46 } }
        };

    public static bool Matches(string ext, byte[] header) =>
        Signatures.TryGetValue(ext, out var sigs) &&
        sigs.Any(sig => header.Take(sig.Length).SequenceEqual(sig));
}
