using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using DateRecurrenceR.Core;
using DateRecurrenceR.Docs.Models;
using DateRecurrenceR.Recurrences;

namespace DateRecurrenceR.Docs.Services;

/// <summary>
/// Splits a compact recurrence string into its parts and says what each part means.
/// <para>
/// It uses only the public parsing API of the library. The library answers only "valid" or
/// "not valid"; this class adds the explanation and, for an invalid string, a hint about the
/// part that is wrong. The dates on the page always come from <c>Recurrence.FromString</c>.
/// </para>
/// </summary>
public static class RecurrenceStringExplainer
{
    private const string DateFormat = "yyyyMMdd";
    private const int DateLength = 8;

    /// <summary>
    /// <see langword="true"/> when the string has no leading start date, so it needs a date range
    /// from the caller: <c>Recurrence.FromString(s, dateRange)</c>.
    /// </summary>
    public static bool IsPatternOnly(string? text)
    {
        var s = text.AsSpan().Trim();
        return !s.IsEmpty && !char.IsAsciiDigit(s[0]);
    }

    /// <summary>Splits a full or a pattern-only string into its parts.</summary>
    /// <param name="text">The string to explain.</param>
    /// <param name="info">When this method returns <see langword="true"/>, the parts of the string.</param>
    /// <param name="hint">When this method returns <see langword="false"/>, what is wrong with the string.</param>
    public static bool TryExplain(
        string? text,
        [NotNullWhen(true)] out RecurrenceStringInfo? info,
        [NotNullWhen(false)] out string? hint)
    {
        info = null;

        // The library ignores case and surrounding white space.
        var s = (text ?? string.Empty).Trim().ToUpperInvariant();
        if (s.Length == 0)
        {
            hint = "Enter a recurrence string, for example 20260101D2C10.";
            return false;
        }

        var tokens = new List<StringToken>();

        DateOnly? start = null;
        var rest = s;
        if (char.IsAsciiDigit(s[0]))
        {
            if (!TryReadDate(s, out var startDate))
            {
                hint = "A full string starts with the start date as 8 digits (yyyyMMdd), for example 20260101.";
                return false;
            }

            start = startDate;
            rest = s[DateLength..];
            tokens.Add(new StringToken(s[..DateLength], TokenRole.Start, $"starting {startDate:yyyy-MM-dd}"));
        }

        // No pattern letter is C or U, so the first of them starts the limit.
        var limitAt = rest.IndexOfAny(['C', 'U']);
        var patternPart = limitAt < 0 ? rest : rest[..limitAt];
        var limitPart = limitAt < 0 ? string.Empty : rest[limitAt..];

        if (start is null && limitPart.Length > 0)
        {
            hint = "A count (C) or an end date (U) needs the start date in front of the pattern, " +
                   "for example 20260101D2C10.";
            return false;
        }

        if (!TryExplainPattern(patternPart, start is not null, out var pattern, out var patternString,
                out var patternTokens, out hint))
        {
            return false;
        }

        tokens.AddRange(patternTokens);

        int? count = null;
        DateOnly? until = null;
        if (limitPart.Length > 0)
        {
            if (!TryExplainLimit(limitPart, out count, out until, out var limitToken, out hint)) return false;
            tokens.Add(limitToken);
        }

        DateRange? dateRange = start is null
            ? null
            : count is not null
                ? new DateRange(start.Value, count.Value)
                : until is not null
                    ? new DateRange(start.Value, until.Value)
                    : new DateRange(start.Value);

        var canonical = dateRange is { } range ? FormatFull(pattern, range) : patternString;

        info = new RecurrenceStringInfo(canonical, patternString, pattern, dateRange, tokens);
        hint = null;
        return true;
    }

    private static bool TryExplainPattern(
        string s, bool hasStart, out object pattern, out string patternString,
        out List<StringToken> tokens, [NotNullWhen(false)] out string? hint)
    {
        hint = null;

        // Each pattern struct accepts only its own kind, so at most one TryParse succeeds.
        if (DailyPattern.TryParse(s, null, out var daily))
        {
            pattern = daily;
            tokens = [Kind('D', daily.Interval, "day")];
        }
        else if (WeeklyByWeekDaysPattern.TryParse(s, null, out var weekly))
        {
            pattern = weekly;
            tokens =
            [
                Kind('W', weekly.Interval, "week"),
                new StringToken("D" + WeekDayDigits(weekly.WeekDays), TokenRole.Field,
                    "on " + WeekDayNames(weekly.WeekDays)),
                new StringToken($"S{(int)weekly.FirstDayOfWeek}", TokenRole.Field,
                    $"week starts on {weekly.FirstDayOfWeek}")
            ];
        }
        else if (MonthlyByDayOfMonthPattern.TryParse(s, null, out var monthlyByDay))
        {
            pattern = monthlyByDay;
            tokens =
            [
                Kind('M', monthlyByDay.Interval, "month"),
                DayOfMonthToken(monthlyByDay.DayOfMonth)
            ];
        }
        else if (MonthlyByDayOfWeekPattern.TryParse(s, null, out var monthlyByWeekDay))
        {
            pattern = monthlyByWeekDay;
            tokens =
            [
                Kind('M', monthlyByWeekDay.Interval, "month"),
                IndexToken(monthlyByWeekDay.IndexOfDay, monthlyByWeekDay.DayOfWeek)
            ];
        }
        else if (YearlyByDayOfMonthPattern.TryParse(s, null, out var yearlyByDay))
        {
            pattern = yearlyByDay;
            tokens =
            [
                Kind('Y', yearlyByDay.Interval, "year"),
                MonthToken(yearlyByDay.MonthOfYear),
                DayOfMonthToken(yearlyByDay.DayOfMonth)
            ];
        }
        else if (YearlyByDayOfWeekPattern.TryParse(s, null, out var yearlyByWeekDay))
        {
            pattern = yearlyByWeekDay;
            tokens =
            [
                Kind('Y', yearlyByWeekDay.Interval, "year"),
                MonthToken(yearlyByWeekDay.MonthOfYear),
                IndexToken(yearlyByWeekDay.IndexOfDay, yearlyByWeekDay.DayOfWeek)
            ];
        }
        else if (YearlyByDayOfYearPattern.TryParse(s, null, out var yearlyByDayOfYear))
        {
            pattern = yearlyByDayOfYear;
            tokens =
            [
                Kind('Y', yearlyByDayOfYear.Interval, "year"),
                new StringToken($"D{(int)yearlyByDayOfYear.DayOfYear}", TokenRole.Field,
                    $"on day {(int)yearlyByDayOfYear.DayOfYear} of the year")
            ];
        }
        else
        {
            pattern = null!;
            patternString = string.Empty;
            tokens = [];
            hint = PatternHint(s, hasStart);
            return false;
        }

        patternString = pattern.ToString()!;

        // The tokens are built from the parsed values. If they ever disagree with ToString(),
        // show the pattern as one part instead of a wrong split.
        if (string.Concat(tokens.Select(token => token.Text)) != patternString)
        {
            tokens = [new StringToken(patternString, TokenRole.Kind, "the pattern")];
        }

        return true;
    }

    private static bool TryExplainLimit(
        string s, out int? count, out DateOnly? until,
        [NotNullWhen(true)] out StringToken? token, [NotNullWhen(false)] out string? hint)
    {
        count = null;
        until = null;
        token = null;

        var value = s[1..];
        if (value.Contains('C') || value.Contains('U'))
        {
            hint = "Use a count (C) or an end date (U), not both.";
            return false;
        }

        if (s[0] == 'C')
        {
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var c))
            {
                hint = "The count after C must be a whole number, for example C10.";
                return false;
            }

            count = c;
            token = new StringToken($"C{c}", TokenRole.Limit, c == 1 ? "1 occurrence" : $"{c} occurrences");
            hint = null;
            return true;
        }

        if (value.Length != DateLength || !TryReadDate(value, out var endDate))
        {
            hint = "The end date after U must be a valid date as 8 digits (yyyyMMdd), for example U20261231.";
            return false;
        }

        until = endDate;
        token = new StringToken($"U{endDate:yyyyMMdd}", TokenRole.Limit, $"until {endDate:yyyy-MM-dd}");
        hint = null;
        return true;
    }

    private static string PatternHint(string s, bool hasStart)
    {
        if (s.Length == 0)
        {
            return hasStart
                ? "The pattern is missing after the start date, for example 20260101D2."
                : "Enter a recurrence string, for example 20260101D2C10.";
        }

        return s[0] switch
        {
            'D' => $"'{s}' is not a valid daily pattern. Use D[interval] with an interval of 1 or more, " +
                   "for example D2.",
            'W' => $"'{s}' is not a valid weekly pattern. Use W[interval]D[days](S[firstDay]), for example " +
                   "W2D15S1. Days are digits from 0 (Sunday) to 6 (Saturday), each one time only.",
            'M' => $"'{s}' is not a valid monthly pattern. Use M[interval]D[dayOfMonth] or " +
                   "M[interval]I[index][dayOfWeek], for example M1D15 or M1I22. The index is 1 to 4, or L for last.",
            'Y' => $"'{s}' is not a valid yearly pattern. Use Y[interval]M[month]D[dayOfMonth], " +
                   "Y[interval]M[month]I[index][dayOfWeek] or Y[interval]D[dayOfYear], " +
                   "for example Y1M3D10, Y1M3I22 or Y1D100.",
            _ => $"Unknown pattern letter '{s[0]}'. A pattern starts with D (daily), W (weekly), " +
                 "M (monthly) or Y (yearly)."
        };
    }

    /// <summary>Calls the <c>ToString(DateRange)</c> of the concrete pattern struct.</summary>
    private static string FormatFull(object pattern, DateRange range)
    {
        return pattern switch
        {
            DailyPattern p => p.ToString(range),
            WeeklyByWeekDaysPattern p => p.ToString(range),
            MonthlyByDayOfMonthPattern p => p.ToString(range),
            MonthlyByDayOfWeekPattern p => p.ToString(range),
            YearlyByDayOfMonthPattern p => p.ToString(range),
            YearlyByDayOfWeekPattern p => p.ToString(range),
            YearlyByDayOfYearPattern p => p.ToString(range),
            _ => throw new ArgumentOutOfRangeException(nameof(pattern))
        };
    }

    private static bool TryReadDate(string s, out DateOnly date)
    {
        date = default;
        return s.Length >= DateLength &&
               DateOnly.TryParseExact(s.AsSpan(0, DateLength), DateFormat, CultureInfo.InvariantCulture,
                   DateTimeStyles.None, out date);
    }

    private static StringToken Kind(char letter, Interval interval, string unit)
    {
        var meaning = interval == 1 ? $"every {unit}" : $"every {(int)interval} {unit}s";
        return new StringToken($"{letter}{(int)interval}", TokenRole.Kind, meaning);
    }

    private static StringToken DayOfMonthToken(DayOfMonth dayOfMonth)
    {
        var day = (int)dayOfMonth;

        // A day that a month does not have falls back to the last day of that month.
        var meaning = day > 28 ? $"on day {day} or the last day" : $"on day {day}";
        return new StringToken($"D{day}", TokenRole.Field, meaning);
    }

    private static StringToken MonthToken(MonthOfYear monthOfYear)
    {
        var month = (int)monthOfYear;
        var name = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month);
        return new StringToken($"M{month}", TokenRole.Field, $"in {name}");
    }

    private static StringToken IndexToken(IndexOfDay indexOfDay, DayOfWeek dayOfWeek)
    {
        var (digit, word) = indexOfDay switch
        {
            IndexOfDay.First => ('1', "first"),
            IndexOfDay.Second => ('2', "second"),
            IndexOfDay.Third => ('3', "third"),
            IndexOfDay.Fourth => ('4', "fourth"),
            IndexOfDay.Last => ('L', "last"),
            _ => throw new ArgumentOutOfRangeException(nameof(indexOfDay))
        };

        return new StringToken($"I{digit}{(int)dayOfWeek}", TokenRole.Field, $"on the {word} {dayOfWeek}");
    }

    private static string WeekDayDigits(WeekDays weekDays)
    {
        return string.Concat(Enum.GetValues<DayOfWeek>().Where(day => weekDays[day]).Select(day => (int)day));
    }

    private static string WeekDayNames(WeekDays weekDays)
    {
        var names = Enum.GetValues<DayOfWeek>().Where(day => weekDays[day]).Select(day => day.ToString()).ToArray();
        return names.Length == 1 ? names[0] : string.Join(", ", names[..^1]) + " and " + names[^1];
    }
}
