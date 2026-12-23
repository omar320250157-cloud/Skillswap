using System.Globalization;

namespace SkillSwap.Models;

// Turns values into the text shown on the pages
public static class DisplayText
{
    public static string For(SessionMode mode) => mode switch
    {
        SessionMode.Online => "Online",
        SessionMode.InPerson => "In person",
        _ => "Online or in person"
    };

    // Accepts the values used in the filter form: "online" and "in-person"
    public static SessionMode? ParseMode(string? value) => value switch
    {
        "online" => SessionMode.Online,
        "in-person" => SessionMode.InPerson,
        _ => null
    };

    // "Sara Ali" becomes "SA"
    public static string Initials(string fullName)
    {
        var words = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "?";

        var first = words[0][..1];
        var last = words.Length > 1 ? words[^1][..1] : "";
        return (first + last).ToUpperInvariant();
    }

    // 4.4 becomes four full stars and one empty star
    public static string Stars(double rating)
    {
        var full = Math.Clamp((int)Math.Round(rating), 0, 5);
        return new string('\u2605', full) + new string('\u2606', 5 - full);
    }

    public static string Number(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);

    // "Sun 22 Nov, 6:00 pm"
    public static string ShortDateTime(DateTime value) => Format(value, "ddd d MMM") + ", " + Time(value);

    // "Sunday, 22 November"
    public static string LongDate(DateTime value) => Format(value, "dddd, d MMMM");

    public static string MonthYear(DateTime value) => Format(value, "MMMM yyyy");

    public static string ShortMonthYear(DateTime value) => Format(value, "MMM yyyy");

    public static string Time(DateTime value) => Format(value, "h:mm tt").ToLowerInvariant();

    // Only the hour for messages of today, with the date for older ones
    public static string ChatTime(DateTime value) =>
        value.Date == DateTime.Today ? Format(value, "HH:mm") : Format(value, "d MMM, HH:mm");

    // Splits a "one item per line" text into a clean list
    public static List<string> Lines(string? text) =>
        (text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private static string Format(DateTime value, string format) =>
        value.ToString(format, CultureInfo.InvariantCulture);
}
