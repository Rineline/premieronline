using System.Globalization;

namespace PlaywrightTests.Helper;

public static class DateHelper
{
    // ───────────── CURRENT DATE ─────────────

    public static DateTime DateCurrent()
        => DateTime.Now;

    public static DateTime DateToday()
        => DateTime.Today;

    // ───────────── FUTURE DATE ─────────────

    public static DateTime DateFuture(int days = 1)
        => DateTime.Now.AddDays(days);

    // ───────────── PAST DATE ─────────────

    public static DateTime DatePast(int days = 1)
        => DateTime.Now.AddDays(-days);

    // ───────────── RELATIVE DATE ─────────────

    public static DateTime DateRelative(int days)
        => DateTime.Now.AddDays(days);

    // ───────────── UTC DATE ─────────────

    public static DateTime DateCurrentUtc()
        => DateTime.UtcNow;

    public static DateTime DateRelativeUtc(int days)
        => DateTime.UtcNow.AddDays(days);

    // ───────────── DATE FORMATTING ─────────────

    public static string FormatDate(
        DateTime date,
        string format)
        => date.ToString(
            format,
            CultureInfo.InvariantCulture);
}