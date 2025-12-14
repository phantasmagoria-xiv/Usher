using System.Globalization;

namespace Usher.Tutorials;

// An ImGui ID as the inspector writes it: eight hexadecimal digits after 0x.
internal static class ItemId
{
    public static bool CanRead(string text) => Read(text) is not null;

    public static uint? Read(string text)
    {
        var digits = text.Trim();
        digits = digits.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? digits[2..] : digits;
        return uint.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var id) && id != 0 ? id : null;
    }

    public static string Write(uint id) => $"0x{id:X8}";
}
