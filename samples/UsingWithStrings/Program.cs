using DateRecurrenceR;
using DateRecurrenceR.Core;
using DateRecurrenceR.Recurrences;

// Every second Monday and Friday in 2026.
var pattern = new WeeklyByWeekDaysPattern(
    new Interval(2),
    new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday),
    DayOfWeek.Monday);
var dateRange = new DateRange(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

// 1. Convert to strings.
//    ToString() gives the pattern only. ToString(dateRange) also gives the start date and the limit,
//    so the string alone is enough to restore the series.
var patternString = pattern.ToString();
var recurrenceString = pattern.ToString(dateRange);

Console.WriteLine("1. Convert to strings");
Console.WriteLine($"   pattern.ToString()          {patternString}");
Console.WriteLine($"   pattern.ToString(dateRange) {recurrenceString}");

// 2. Parse a pattern string back into the same pattern.
//    The format does not depend on the culture, so the format provider is ignored.
var parsedPattern = WeeklyByWeekDaysPattern.Parse(patternString, null);

Console.WriteLine();
Console.WriteLine("2. Parse a pattern string");
Console.WriteLine($"   WeeklyByWeekDaysPattern.Parse(\"{patternString}\") equals the pattern: {parsedPattern.Equals(pattern)}");

// Each pattern type accepts only its own kind of string.
Console.WriteLine($"   DailyPattern.TryParse(\"{patternString}\"): {DailyPattern.TryParse(patternString, null, out _)}");

// 3. Restore the whole series from a full string. The result is an IRecurrence;
//    its concrete type depends on the pattern in the string.
var recurrence = Recurrence.FromString(recurrenceString);

Console.WriteLine();
Console.WriteLine($"3. Recurrence.FromString(\"{recurrenceString}\")");
Console.WriteLine($"   {recurrence.GetType().Name}: {recurrence.Count} dates, " +
                  $"{recurrence.StartDate:yyyy-MM-dd} .. {recurrence.StopDate:yyyy-MM-dd}");
WriteDates(recurrence.Take(4));

// The string always holds the whole series. Take a part of it after the parse.
Console.WriteLine("   dates 11 to 13:");
WriteDates(recurrence.Skip(10).Take(3));

// 4. A pattern-only string has no dates, so you supply the date range.
var lastFridays = Recurrence.FromString("M1IL5", new DateRange(new DateOnly(2026, 1, 1), 3));

Console.WriteLine();
Console.WriteLine("4. Recurrence.FromString(\"M1IL5\", dateRange): the last Friday of each month");
WriteDates(lastFridays);

// 5. Use TryFromString for input that you do not control, such as a database column or a URL.
string[] inputs =
[
    "20260101D2C10",          // every second day, 10 dates
    " 20260101d2c10 ",        // case and surrounding spaces do not matter
    "20260101Y1M11I44C5",     // the fourth Thursday of November, 5 dates
    "20260101D2C10U20261231", // a count and an end date together
    "D2C10",                  // a count without a start date
    "20260101W1D7"            // day 7 does not exist: days are 0 (Sunday) to 6 (Saturday)
];

Console.WriteLine();
Console.WriteLine("5. Recurrence.TryFromString");
foreach (var input in inputs)
{
    var text = Recurrence.TryFromString(input, out var parsed)
        ? $"{parsed.GetType().Name}, {parsed.Count} dates from {parsed.StartDate:yyyy-MM-dd}"
        : "not a valid recurrence string";

    Console.WriteLine($"   {$"\"{input}\"",-26} {text}");
}

return;

static void WriteDates(IRecurrence dates)
{
    foreach (var date in dates)
    {
        Console.WriteLine($"     {date:yyyy-MM-dd} {date.DayOfWeek}");
    }
}
