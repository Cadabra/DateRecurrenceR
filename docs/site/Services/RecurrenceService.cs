using DateRecurrenceR.Core;
using DateRecurrenceR.Docs.Models;
using DateRecurrenceR.Recurrences;
using System.Text;

namespace DateRecurrenceR.Docs.Services;

public class RecurrenceService
{
    // A union has no calculated count or random access, so its date list is capped.
    private const int MaxUnionResults = 500;

    // ─────────────────────────────────────────────
    // Daily
    // ─────────────────────────────────────────────

    public RecurrenceResult GetDaily(
        DateOnly beginDate,
        DateOnly endDate,
        int interval,
        SubrangeMode subrangeMode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        int? count = null)
    {
        var pattern = new DailyPattern(new Interval(interval));
        var recurrence = Build(range => DailyRecurrence.New(range, pattern),
            subrangeMode, beginDate, endDate, fromDate, toDate, count);

        var snippet = BuildDailySnippet(beginDate, endDate, interval, subrangeMode, fromDate, toDate, count);
        var patternSnippet = BuildPatternSnippet(
            "DailyRecurrence", "new DailyPattern(interval)",
            sb =>
            {
                sb.AppendLine($"var beginDate = {Date(beginDate)};");
                sb.AppendLine($"var interval  = new Interval({interval});");
            },
            subrangeMode, beginDate, endDate, fromDate, toDate, count);
        return RecurrenceResult.ForRecurrence(recurrence, snippet, patternSnippet);
    }

    private static string BuildDailySnippet(
        DateOnly beginDate, DateOnly endDate, int interval,
        SubrangeMode mode, DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();
        sb.AppendLine($"var beginDate = new DateOnly({beginDate.Year}, {beginDate.Month}, {beginDate.Day});");
        sb.AppendLine($"var interval  = new Interval({interval});");

        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine($"var fromDate = new DateOnly({fromDate!.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                sb.AppendLine($"var toDate   = new DateOnly({toDate!.Value.Year}, {toDate.Value.Month}, {toDate.Value.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Daily(beginDate, endDate, fromDate, toDate, interval);");
                break;
            case SubrangeMode.ByCount:
                if (fromDate.HasValue)
                {
                    sb.AppendLine($"var fromDate = new DateOnly({fromDate.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Daily(beginDate, fromDate, {count}, interval);");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Daily(beginDate, {count}, interval);");
                }
                break;
            default:
                sb.AppendLine($"var endDate = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Daily(beginDate, endDate, interval);");
                break;
        }

        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Weekly
    // ─────────────────────────────────────────────

    public RecurrenceResult GetWeekly(
        DateOnly beginDate,
        DateOnly endDate,
        int interval,
        WeekDays weekDays,
        DayOfWeek firstDayOfWeek,
        SubrangeMode subrangeMode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        int? count = null)
    {
        var pattern = new WeeklyByWeekDaysPattern(new Interval(interval), weekDays, firstDayOfWeek);
        var recurrence = Build(range => WeeklyByWeekDaysRecurrence.New(range, pattern),
            subrangeMode, beginDate, endDate, fromDate, toDate, count);

        var snippet = BuildWeeklySnippet(beginDate, endDate, interval, weekDays,
            firstDayOfWeek, subrangeMode, fromDate, toDate, count);
        var patternSnippet = BuildPatternSnippet(
            "WeeklyByWeekDaysRecurrence", "new WeeklyByWeekDaysPattern(interval, weekDays, firstDayOfWeek)",
            sb =>
            {
                sb.AppendLine($"var beginDate      = {Date(beginDate)};");
                sb.AppendLine($"var interval       = new Interval({interval});");
                sb.AppendLine($"var weekDays       = {WeekDaysExpr(weekDays)};");
                sb.AppendLine($"var firstDayOfWeek = DayOfWeek.{firstDayOfWeek};");
            },
            subrangeMode, beginDate, endDate, fromDate, toDate, count);
        return RecurrenceResult.ForRecurrence(recurrence, snippet, patternSnippet);
    }

    private static string BuildWeeklySnippet(
        DateOnly beginDate, DateOnly endDate, int interval,
        WeekDays weekDays,
        DayOfWeek firstDayOfWeek, SubrangeMode mode,
        DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();
        sb.AppendLine($"var beginDate     = new DateOnly({beginDate.Year}, {beginDate.Month}, {beginDate.Day});");
        sb.AppendLine($"var interval      = new Interval({interval});");
        sb.AppendLine($"var weekDays      = {WeekDaysExpr(weekDays)};");
        sb.AppendLine($"var firstDayOfWeek = DayOfWeek.{firstDayOfWeek};");

        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine($"var fromDate = new DateOnly({fromDate!.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                sb.AppendLine($"var toDate   = new DateOnly({toDate!.Value.Year}, {toDate.Value.Month}, {toDate.Value.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Weekly(beginDate, endDate, fromDate, toDate, weekDays, firstDayOfWeek, interval);");
                break;
            case SubrangeMode.ByCount:
                if (fromDate.HasValue)
                {
                    sb.AppendLine($"var fromDate = new DateOnly({fromDate.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Weekly(beginDate, fromDate, {count}, weekDays, firstDayOfWeek, interval);");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Weekly(beginDate, {count}, weekDays, firstDayOfWeek, interval);");
                }
                break;
            default:
                sb.AppendLine($"var endDate = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Weekly(beginDate, endDate, weekDays, firstDayOfWeek, interval);");
                break;
        }

        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Monthly — By Day of Month
    // ─────────────────────────────────────────────

    public RecurrenceResult GetMonthlyByDayOfMonth(
        DateOnly beginDate,
        DateOnly endDate,
        int interval,
        int dayOfMonth,
        SubrangeMode subrangeMode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        int? count = null)
    {
        var pattern = new MonthlyByDayOfMonthPattern(new Interval(interval), new DayOfMonth(dayOfMonth));
        var recurrence = Build(range => MonthlyByDayOfMonthRecurrence.New(range, pattern),
            subrangeMode, beginDate, endDate, fromDate, toDate, count);

        var snippet = BuildMonthlyDomSnippet(beginDate, endDate, interval, dayOfMonth, subrangeMode, fromDate, toDate, count);
        var patternSnippet = BuildPatternSnippet(
            "MonthlyByDayOfMonthRecurrence", "new MonthlyByDayOfMonthPattern(interval, dayOfMonth)",
            sb =>
            {
                sb.AppendLine($"var beginDate  = {Date(beginDate)};");
                sb.AppendLine($"var interval   = new Interval({interval});");
                sb.AppendLine($"var dayOfMonth = new DayOfMonth({dayOfMonth});");
            },
            subrangeMode, beginDate, endDate, fromDate, toDate, count);
        return RecurrenceResult.ForRecurrence(recurrence, snippet, patternSnippet);
    }

    private static string BuildMonthlyDomSnippet(
        DateOnly beginDate, DateOnly endDate, int interval, int dayOfMonth,
        SubrangeMode mode, DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();
        sb.AppendLine($"var beginDate  = new DateOnly({beginDate.Year}, {beginDate.Month}, {beginDate.Day});");
        sb.AppendLine($"var interval   = new Interval({interval});");
        sb.AppendLine($"var dayOfMonth = new DayOfMonth({dayOfMonth});");

        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine($"var fromDate = new DateOnly({fromDate!.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                sb.AppendLine($"var toDate   = new DateOnly({toDate!.Value.Year}, {toDate.Value.Month}, {toDate.Value.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Monthly(beginDate, endDate, fromDate, toDate, dayOfMonth, interval);");
                break;
            case SubrangeMode.ByCount:
                if (fromDate.HasValue)
                {
                    sb.AppendLine($"var fromDate = new DateOnly({fromDate.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Monthly(beginDate, fromDate, {count}, dayOfMonth, interval);");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Monthly(beginDate, {count}, dayOfMonth, interval);");
                }
                break;
            default:
                sb.AppendLine($"var endDate = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Monthly(beginDate, endDate, dayOfMonth, interval);");
                break;
        }

        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Monthly — By Day of Week + Index
    // ─────────────────────────────────────────────

    public RecurrenceResult GetMonthlyByDayOfWeek(
        DateOnly beginDate,
        DateOnly endDate,
        int interval,
        DayOfWeek dayOfWeek,
        IndexOfDay indexOfDay,
        SubrangeMode subrangeMode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        int? count = null)
    {
        var pattern = new MonthlyByDayOfWeekPattern(new Interval(interval), dayOfWeek, indexOfDay);
        var recurrence = Build(range => MonthlyByDayOfWeekRecurrence.New(range, pattern),
            subrangeMode, beginDate, endDate, fromDate, toDate, count);

        var snippet = BuildMonthlyDowSnippet(beginDate, endDate, interval, dayOfWeek, indexOfDay, subrangeMode, fromDate, toDate, count);
        var patternSnippet = BuildPatternSnippet(
            "MonthlyByDayOfWeekRecurrence", "new MonthlyByDayOfWeekPattern(interval, dayOfWeek, indexOfDay)",
            sb =>
            {
                sb.AppendLine($"var beginDate  = {Date(beginDate)};");
                sb.AppendLine($"var interval   = new Interval({interval});");
                sb.AppendLine($"var dayOfWeek  = DayOfWeek.{dayOfWeek};");
                sb.AppendLine($"var indexOfDay = IndexOfDay.{indexOfDay};");
            },
            subrangeMode, beginDate, endDate, fromDate, toDate, count);
        return RecurrenceResult.ForRecurrence(recurrence, snippet, patternSnippet);
    }

    private static string BuildMonthlyDowSnippet(
        DateOnly beginDate, DateOnly endDate, int interval,
        DayOfWeek dayOfWeek, IndexOfDay indexOfDay,
        SubrangeMode mode, DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();
        sb.AppendLine($"var beginDate  = new DateOnly({beginDate.Year}, {beginDate.Month}, {beginDate.Day});");
        sb.AppendLine($"var interval   = new Interval({interval});");
        sb.AppendLine($"var dayOfWeek  = DayOfWeek.{dayOfWeek};");
        sb.AppendLine($"var indexOfDay = IndexOfDay.{indexOfDay};");

        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine($"var fromDate = new DateOnly({fromDate!.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                sb.AppendLine($"var toDate   = new DateOnly({toDate!.Value.Year}, {toDate.Value.Month}, {toDate.Value.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Monthly(beginDate, endDate, fromDate, toDate, dayOfWeek, indexOfDay, interval);");
                break;
            case SubrangeMode.ByCount:
                if (fromDate.HasValue)
                {
                    sb.AppendLine($"var fromDate = new DateOnly({fromDate.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Monthly(beginDate, fromDate, {count}, dayOfWeek, indexOfDay, interval);");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Monthly(beginDate, {count}, dayOfWeek, indexOfDay, interval);");
                }
                break;
            default:
                sb.AppendLine($"var endDate = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Monthly(beginDate, endDate, dayOfWeek, indexOfDay, interval);");
                break;
        }

        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Yearly — By Day and Month
    // ─────────────────────────────────────────────

    public RecurrenceResult GetYearlyByDayAndMonth(
        DateOnly beginDate,
        DateOnly endDate,
        int interval,
        int dayOfMonth,
        int monthOfYear,
        SubrangeMode subrangeMode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        int? count = null)
    {
        var pattern = new YearlyByDayOfMonthPattern(
            new Interval(interval), new DayOfMonth(dayOfMonth), new MonthOfYear(monthOfYear));
        var recurrence = Build(range => YearlyByDayOfMonthRecurrence.New(range, pattern),
            subrangeMode, beginDate, endDate, fromDate, toDate, count);

        var snippet = BuildYearlyDayMonthSnippet(beginDate, endDate, interval, dayOfMonth, monthOfYear, subrangeMode, fromDate, toDate, count);
        var patternSnippet = BuildPatternSnippet(
            "YearlyByDayOfMonthRecurrence", "new YearlyByDayOfMonthPattern(interval, dayOfMonth, monthOfYear)",
            sb =>
            {
                sb.AppendLine($"var beginDate   = {Date(beginDate)};");
                sb.AppendLine($"var interval    = new Interval({interval});");
                sb.AppendLine($"var dayOfMonth  = new DayOfMonth({dayOfMonth});");
                sb.AppendLine($"var monthOfYear = new MonthOfYear({monthOfYear});");
            },
            subrangeMode, beginDate, endDate, fromDate, toDate, count);
        return RecurrenceResult.ForRecurrence(recurrence, snippet, patternSnippet);
    }

    private static string BuildYearlyDayMonthSnippet(
        DateOnly beginDate, DateOnly endDate, int interval,
        int dayOfMonth, int monthOfYear, SubrangeMode mode,
        DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();
        sb.AppendLine($"var beginDate   = new DateOnly({beginDate.Year}, {beginDate.Month}, {beginDate.Day});");
        sb.AppendLine($"var interval    = new Interval({interval});");
        sb.AppendLine($"var dayOfMonth  = new DayOfMonth({dayOfMonth});");
        sb.AppendLine($"var monthOfYear = new MonthOfYear({monthOfYear});");

        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine($"var fromDate = new DateOnly({fromDate!.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                sb.AppendLine($"var toDate   = new DateOnly({toDate!.Value.Year}, {toDate.Value.Month}, {toDate.Value.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Yearly(beginDate, endDate, fromDate, toDate, dayOfMonth, monthOfYear, interval);");
                break;
            case SubrangeMode.ByCount:
                if (fromDate.HasValue)
                {
                    sb.AppendLine($"var fromDate = new DateOnly({fromDate.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Yearly(beginDate, fromDate, {count}, dayOfMonth, monthOfYear, interval);");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Yearly(beginDate, {count}, dayOfMonth, monthOfYear, interval);");
                }
                break;
            default:
                sb.AppendLine($"var endDate = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Yearly(beginDate, endDate, dayOfMonth, monthOfYear, interval);");
                break;
        }

        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Yearly — By Day of Week + Index + Month
    // ─────────────────────────────────────────────

    public RecurrenceResult GetYearlyByDayOfWeek(
        DateOnly beginDate,
        DateOnly endDate,
        int interval,
        DayOfWeek dayOfWeek,
        IndexOfDay indexOfDay,
        int monthOfYear,
        SubrangeMode subrangeMode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        int? count = null)
    {
        var pattern = new YearlyByDayOfWeekPattern(
            new Interval(interval), dayOfWeek, indexOfDay, new MonthOfYear(monthOfYear));
        var recurrence = Build(range => YearlyByDayOfWeekRecurrence.New(range, pattern),
            subrangeMode, beginDate, endDate, fromDate, toDate, count);

        var snippet = BuildYearlyDowSnippet(beginDate, endDate, interval, dayOfWeek, indexOfDay, monthOfYear, subrangeMode, fromDate, toDate, count);
        var patternSnippet = BuildPatternSnippet(
            "YearlyByDayOfWeekRecurrence", "new YearlyByDayOfWeekPattern(interval, dayOfWeek, indexOfDay, monthOfYear)",
            sb =>
            {
                sb.AppendLine($"var beginDate   = {Date(beginDate)};");
                sb.AppendLine($"var interval    = new Interval({interval});");
                sb.AppendLine($"var dayOfWeek   = DayOfWeek.{dayOfWeek};");
                sb.AppendLine($"var indexOfDay  = IndexOfDay.{indexOfDay};");
                sb.AppendLine($"var monthOfYear = new MonthOfYear({monthOfYear});");
            },
            subrangeMode, beginDate, endDate, fromDate, toDate, count);
        return RecurrenceResult.ForRecurrence(recurrence, snippet, patternSnippet);
    }

    private static string BuildYearlyDowSnippet(
        DateOnly beginDate, DateOnly endDate, int interval,
        DayOfWeek dayOfWeek, IndexOfDay indexOfDay, int monthOfYear,
        SubrangeMode mode, DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();
        sb.AppendLine($"var beginDate   = new DateOnly({beginDate.Year}, {beginDate.Month}, {beginDate.Day});");
        sb.AppendLine($"var interval    = new Interval({interval});");
        sb.AppendLine($"var dayOfWeek   = DayOfWeek.{dayOfWeek};");
        sb.AppendLine($"var indexOfDay  = IndexOfDay.{indexOfDay};");
        sb.AppendLine($"var monthOfYear = new MonthOfYear({monthOfYear});");

        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine($"var fromDate = new DateOnly({fromDate!.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                sb.AppendLine($"var toDate   = new DateOnly({toDate!.Value.Year}, {toDate.Value.Month}, {toDate.Value.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Yearly(beginDate, endDate, fromDate, toDate, dayOfWeek, indexOfDay, monthOfYear, interval);");
                break;
            case SubrangeMode.ByCount:
                if (fromDate.HasValue)
                {
                    sb.AppendLine($"var fromDate = new DateOnly({fromDate.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Yearly(beginDate, fromDate, {count}, dayOfWeek, indexOfDay, monthOfYear, interval);");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Yearly(beginDate, {count}, dayOfWeek, indexOfDay, monthOfYear, interval);");
                }
                break;
            default:
                sb.AppendLine($"var endDate = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Yearly(beginDate, endDate, dayOfWeek, indexOfDay, monthOfYear, interval);");
                break;
        }

        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Yearly — By Day of Year
    // ─────────────────────────────────────────────

    public RecurrenceResult GetYearlyByDayOfYear(
        DateOnly beginDate,
        DateOnly endDate,
        int interval,
        int dayOfYear,
        SubrangeMode subrangeMode,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        int? count = null)
    {
        var pattern = new YearlyByDayOfYearPattern(new Interval(interval), new DayOfYear(dayOfYear));
        var recurrence = Build(range => YearlyByDayOfYearRecurrence.New(range, pattern),
            subrangeMode, beginDate, endDate, fromDate, toDate, count);

        var snippet = BuildYearlyDoySnippet(beginDate, endDate, interval, dayOfYear, subrangeMode, fromDate, toDate, count);
        var patternSnippet = BuildPatternSnippet(
            "YearlyByDayOfYearRecurrence", "new YearlyByDayOfYearPattern(interval, dayOfYear)",
            sb =>
            {
                sb.AppendLine($"var beginDate = {Date(beginDate)};");
                sb.AppendLine($"var interval  = new Interval({interval});");
                sb.AppendLine($"var dayOfYear = new DayOfYear({dayOfYear});");
            },
            subrangeMode, beginDate, endDate, fromDate, toDate, count);
        return RecurrenceResult.ForRecurrence(recurrence, snippet, patternSnippet);
    }

    private static string BuildYearlyDoySnippet(
        DateOnly beginDate, DateOnly endDate, int interval, int dayOfYear,
        SubrangeMode mode, DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();
        sb.AppendLine($"var beginDate = new DateOnly({beginDate.Year}, {beginDate.Month}, {beginDate.Day});");
        sb.AppendLine($"var interval  = new Interval({interval});");
        sb.AppendLine($"var dayOfYear = new DayOfYear({dayOfYear});");

        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine($"var fromDate = new DateOnly({fromDate!.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                sb.AppendLine($"var toDate   = new DateOnly({toDate!.Value.Year}, {toDate.Value.Month}, {toDate.Value.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Yearly(beginDate, endDate, fromDate, toDate, dayOfYear, interval);");
                break;
            case SubrangeMode.ByCount:
                if (fromDate.HasValue)
                {
                    sb.AppendLine($"var fromDate = new DateOnly({fromDate.Value.Year}, {fromDate.Value.Month}, {fromDate.Value.Day});");
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Yearly(beginDate, fromDate, {count}, dayOfYear, interval);");
                }
                else
                {
                    sb.AppendLine();
                    sb.AppendLine($"var enumerator = Recurrence.Yearly(beginDate, {count}, dayOfYear, interval);");
                }
                break;
            default:
                sb.AppendLine($"var endDate = new DateOnly({endDate.Year}, {endDate.Month}, {endDate.Day});");
                sb.AppendLine();
                sb.AppendLine("var enumerator = Recurrence.Yearly(beginDate, endDate, dayOfYear, interval);");
                break;
        }

        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Union
    // ─────────────────────────────────────────────

    public RecurrenceResult GetUnion(List<UnionPatternSlot> slots)
    {
        // One recurrence per slot. They answer "which patterns produce this date?" with Contains.
        var sources = new IRecurrence[slots.Count];
        var enumerators = new IEnumerator<DateOnly>[slots.Count];
        for (var i = 0; i < slots.Count; i++)
        {
            sources[i] = BuildRecurrenceForSlot(slots[i]);
            enumerators[i] = sources[i].GetEnumerator();
        }

        // Recurrence.Union merges the slots into one sorted stream without duplicates.
        var listedDates = new List<DateOnly>();
        var totalCount = 0;
        using (var union = Recurrence.Union(enumerators))
        {
            while (union.MoveNext())
            {
                totalCount++;
                if (totalCount <= MaxUnionResults)
                    listedDates.Add(union.Current);
            }
        }

        return RecurrenceResult.ForUnion(sources, listedDates, totalCount,
            BuildUnionSnippet(slots), BuildUnionPatternSnippet(slots));
    }

    private static IRecurrence BuildRecurrenceForSlot(UnionPatternSlot slot)
    {
        var range = new DateRange(slot.BeginDate, slot.EndDate);
        var interval = new Interval(slot.Interval);

        return slot.PatternType switch
        {
            PatternType.Daily => DailyRecurrence.New(range, new DailyPattern(interval)),
            PatternType.Weekly => WeeklyByWeekDaysRecurrence.New(range,
                new WeeklyByWeekDaysPattern(interval, slot.WeekDays, slot.FirstDayOfWeek)),
            PatternType.Monthly when slot.MonthlySubMode == MonthlySubMode.ByDayOfMonth =>
                MonthlyByDayOfMonthRecurrence.New(range,
                    new MonthlyByDayOfMonthPattern(interval, new DayOfMonth(slot.DayOfMonth))),
            PatternType.Monthly => MonthlyByDayOfWeekRecurrence.New(range,
                new MonthlyByDayOfWeekPattern(interval, slot.DayOfWeek, slot.IndexOfDay)),
            PatternType.Yearly => YearlyByDayOfMonthRecurrence.New(range,
                new YearlyByDayOfMonthPattern(interval, new DayOfMonth(slot.DayOfMonth),
                    new MonthOfYear(slot.MonthOfYear))),
            _ => throw new InvalidOperationException()
        };
    }

    private static string BuildUnionSnippet(List<UnionPatternSlot> slots)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine();

        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i];
            var iv = s.Interval;
            var begin = $"new DateOnly({s.BeginDate.Year}, {s.BeginDate.Month}, {s.BeginDate.Day})";
            var end = $"new DateOnly({s.EndDate.Year}, {s.EndDate.Month}, {s.EndDate.Day})";
            sb.Append($"var e{i + 1} = ");
            switch (s.PatternType)
            {
                case PatternType.Daily:
                    sb.AppendLine($"Recurrence.Daily({begin}, {end}, new Interval({iv}));");
                    break;
                case PatternType.Weekly:
                    sb.AppendLine($"Recurrence.Weekly({begin}, {end},");
                    sb.AppendLine($"    {WeekDaysExpr(s.WeekDays)},");
                    sb.AppendLine($"    DayOfWeek.{s.FirstDayOfWeek}, new Interval({iv}));");
                    break;
                case PatternType.Monthly when s.MonthlySubMode == MonthlySubMode.ByDayOfMonth:
                    sb.AppendLine($"Recurrence.Monthly({begin}, {end}, new DayOfMonth({s.DayOfMonth}), new Interval({iv}));");
                    break;
                case PatternType.Monthly:
                    sb.AppendLine($"Recurrence.Monthly({begin}, {end}, DayOfWeek.{s.DayOfWeek}, IndexOfDay.{s.IndexOfDay}, new Interval({iv}));");
                    break;
                case PatternType.Yearly:
                    sb.AppendLine($"Recurrence.Yearly({begin}, {end}, new DayOfMonth({s.DayOfMonth}), new MonthOfYear({s.MonthOfYear}), new Interval({iv}));");
                    break;
            }
        }

        var args = string.Join(", ", Enumerable.Range(1, slots.Count).Select(i => $"e{i}"));
        sb.AppendLine();
        sb.AppendLine($"var enumerator = Recurrence.Union({args});");
        AppendLoop(sb);
        return sb.ToString();
    }

    private static string BuildUnionPatternSnippet(List<UnionPatternSlot> slots)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR;");
        sb.AppendLine("using DateRecurrenceR.Core;");
        sb.AppendLine("using DateRecurrenceR.Recurrences;");
        sb.AppendLine();

        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i];
            var iv = s.Interval;
            var range = $"new DateRange({Date(s.BeginDate)}, {Date(s.EndDate)})";
            sb.Append($"var r{i + 1} = ");
            switch (s.PatternType)
            {
                case PatternType.Daily:
                    sb.AppendLine($"DailyRecurrence.New({range}, new DailyPattern(new Interval({iv})));");
                    break;
                case PatternType.Weekly:
                    sb.AppendLine($"WeeklyByWeekDaysRecurrence.New({range},");
                    sb.AppendLine($"    new WeeklyByWeekDaysPattern(new Interval({iv}),");
                    sb.AppendLine($"        {WeekDaysExpr(s.WeekDays)},");
                    sb.AppendLine($"        DayOfWeek.{s.FirstDayOfWeek}));");
                    break;
                case PatternType.Monthly when s.MonthlySubMode == MonthlySubMode.ByDayOfMonth:
                    sb.AppendLine($"MonthlyByDayOfMonthRecurrence.New({range}, new MonthlyByDayOfMonthPattern(new Interval({iv}), new DayOfMonth({s.DayOfMonth})));");
                    break;
                case PatternType.Monthly:
                    sb.AppendLine($"MonthlyByDayOfWeekRecurrence.New({range}, new MonthlyByDayOfWeekPattern(new Interval({iv}), DayOfWeek.{s.DayOfWeek}, IndexOfDay.{s.IndexOfDay}));");
                    break;
                case PatternType.Yearly:
                    sb.AppendLine($"YearlyByDayOfMonthRecurrence.New({range}, new YearlyByDayOfMonthPattern(new Interval({iv}), new DayOfMonth({s.DayOfMonth}), new MonthOfYear({s.MonthOfYear})));");
                    break;
            }
        }

        var args = string.Join(", ", Enumerable.Range(1, slots.Count).Select(i => $"r{i}.GetEnumerator()"));
        sb.AppendLine();
        sb.AppendLine($"var enumerator = Recurrence.Union({args});");
        AppendLoop(sb);
        return sb.ToString();
    }

    // ─────────────────────────────────────────────
    // Helpers
    // ─────────────────────────────────────────────

    /// <summary>
    /// Builds the series for every pattern kind the same way: <paramref name="create"/> makes the
    /// recurrence for a date range, and the sub-range mode narrows it.
    /// </summary>
    private static IRecurrence Build(
        Func<DateRange, IRecurrence> create, SubrangeMode mode,
        DateOnly beginDate, DateOnly endDate, DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        return mode switch
        {
            SubrangeMode.ByDates => create(new DateRange(beginDate, endDate))
                .GetSubRange(fromDate!.Value, toDate!.Value),
            SubrangeMode.ByCount when fromDate.HasValue => create(new DateRange(beginDate))
                .GetSubRange(fromDate.Value, count!.Value),
            SubrangeMode.ByCount => create(new DateRange(beginDate, count!.Value)),
            _ => create(new DateRange(beginDate, endDate))
        };
    }

    /// <summary>The C# expression that creates the same <see cref="WeekDays"/>, for the snippets.</summary>
    private static string WeekDaysExpr(WeekDays weekDays)
    {
        // Enum order is Sunday..Saturday, which is the parameter order of the constructor.
        var flags = Enum.GetValues<DayOfWeek>().Select(day => weekDays[day] ? "true" : "false");
        return $"new WeekDays({string.Join(", ", flags)})";
    }

    private static void AppendLoop(StringBuilder sb)
    {
        sb.AppendLine();
        sb.AppendLine("while (enumerator.MoveNext())");
        sb.AppendLine("    Console.WriteLine(enumerator.Current.ToString(\"yyyy-MM-dd\"));");
    }

    // ─────────────────────────────────────────────
    // Pattern-API snippets
    // ─────────────────────────────────────────────

    private static string Date(DateOnly d) => $"new DateOnly({d.Year}, {d.Month}, {d.Day})";

    /// <summary>
    /// Emits the pattern-API construction and loop shared by every recurrence type.
    /// <paramref name="declareInputs"/> writes the begin date, interval and pattern-specific
    /// variables; <paramref name="patternExpr"/> is the <c>new XxxPattern(...)</c> expression.
    /// </summary>
    private static string BuildPatternSnippet(
        string recurrenceType, string patternExpr, Action<StringBuilder> declareInputs,
        SubrangeMode mode, DateOnly beginDate, DateOnly endDate,
        DateOnly? fromDate, DateOnly? toDate, int? count)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using DateRecurrenceR.Core;");
        sb.AppendLine("using DateRecurrenceR.Recurrences;");
        sb.AppendLine();
        declareInputs(sb);

        string target;
        switch (mode)
        {
            case SubrangeMode.ByDates:
                sb.AppendLine($"var endDate  = {Date(endDate)};");
                sb.AppendLine($"var fromDate = {Date(fromDate!.Value)};");
                sb.AppendLine($"var toDate   = {Date(toDate!.Value)};");
                sb.AppendLine();
                sb.AppendLine($"var recurrence = {recurrenceType}.New(new DateRange(beginDate, endDate), {patternExpr});");
                sb.AppendLine("var subRange   = recurrence.GetSubRange(fromDate, toDate);");
                target = "subRange";
                break;
            case SubrangeMode.ByCount when fromDate.HasValue:
                sb.AppendLine($"var fromDate = {Date(fromDate.Value)};");
                sb.AppendLine();
                sb.AppendLine($"var recurrence = {recurrenceType}.New(new DateRange(beginDate), {patternExpr});");
                sb.AppendLine($"var subRange   = recurrence.GetSubRange(fromDate, {count});");
                target = "subRange";
                break;
            case SubrangeMode.ByCount:
                sb.AppendLine();
                sb.AppendLine($"var recurrence = {recurrenceType}.New(new DateRange(beginDate, {count}), {patternExpr});");
                target = "recurrence";
                break;
            default:
                sb.AppendLine($"var endDate    = {Date(endDate)};");
                sb.AppendLine();
                sb.AppendLine($"var recurrence = {recurrenceType}.New(new DateRange(beginDate, endDate), {patternExpr});");
                target = "recurrence";
                break;
        }

        sb.AppendLine();
        sb.AppendLine($"var enumerator = {target}.GetEnumerator();");
        sb.AppendLine("while (enumerator.MoveNext())");
        sb.AppendLine("    Console.WriteLine(enumerator.Current.ToString(\"yyyy-MM-dd\"));");
        return sb.ToString();
    }
}
