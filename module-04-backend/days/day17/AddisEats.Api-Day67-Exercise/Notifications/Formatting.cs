namespace AddisEats.Api.Notifications;

public static class Formatting
{
    // Money: decimal all the way, formatted once at the edge.
    public static string Etb(decimal amount) => $"{amount:N2} ETB";

    // Stored UTC, displayed Addis local (UTC+3 all year).
    public static DateTime AddisLocal(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(utc,
            TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa"));

    public static string PlacedAt(DateTime utc) =>
        AddisLocal(utc).ToString("HH:mm, d MMMM yyyy");

    // A reference a person can read over the phone; the raw id
    // leaks how many orders we have taken.
    public static string OrderRef(int id, DateTime utc) =>
        $"AE-{AddisLocal(utc):yyyy}-{id:D4}";

    // Providers want one form: +251 followed by 9 digits.
    public static string NormalisePhone(string phone)
    {
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.StartsWith("251")) return "+" + digits;
        if (digits.StartsWith("0")) return "+251" + digits[1..];
        return "+" + digits;
    }
}
