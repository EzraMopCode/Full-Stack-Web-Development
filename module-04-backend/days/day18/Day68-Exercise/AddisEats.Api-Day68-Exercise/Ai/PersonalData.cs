using System.Text.RegularExpressions;

namespace AddisEats.Api.Ai;

// Nothing personal reaches a model: Ethiopian mobiles in
// 09/07/+251 forms are stripped before the call.
public static partial class PersonalData
{
    [GeneratedRegex(@"(?:\+251|0)(?:9|7)\d{8}")]
    private static partial Regex PhonePattern();

    public static string Strip(string text) =>
        PhonePattern().Replace(text, "[phone]");
}
