using DateRecurrenceR.Core;
using FluentAssertions;
using JetBrains.Annotations;

namespace DateRecurrenceR.Tests.Unit;

[TestSubject(typeof(Recurrence))]
public sealed class RecurrenceWeeklyTests
{
    private static List<DateOnly> Collect(IEnumerator<DateOnly> e)
    {
        var list = new List<DateOnly>();
        while (e.MoveNext()) list.Add(e.Current);
        return list;
    }

    // --- by count ---

    [Fact]
    public void Weekly_ByCount_returns_empty_when_count_is_zero()
    {
        var weekDays = new WeekDays(DayOfWeek.Monday);
        var dates = Collect(Recurrence.Weekly(new DateOnly(2025, 1, 6), 0, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().BeEmpty();
    }

    /// <summary>
    /// Regression: a negative count near the calendar start produced a negative day number
    /// and threw <see cref="ArgumentOutOfRangeException"/> instead of yielding nothing.
    /// </summary>
    [Fact]
    public void Weekly_ByCount_returns_empty_when_count_is_negative()
    {
        var weekDays = new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday);
        var dates = Collect(Recurrence.Weekly(new DateOnly(1, 1, 1), -5, weekDays, DayOfWeek.Sunday, new Interval(1)));

        dates.Should().BeEmpty();
    }

    /// <summary>
    /// Regression: an empty <see cref="WeekDays"/> (reachable via <c>default</c> or the all-false
    /// constructor) reached the weekly helpers, which divide by the number of selected days,
    /// and threw <see cref="DivideByZeroException"/>.
    /// </summary>
    [Fact]
    public void Weekly_ByCount_returns_empty_when_weekDays_is_empty()
    {
        var dates = Collect(Recurrence.Weekly(new DateOnly(2025, 1, 6), 5, default(WeekDays), DayOfWeek.Monday, new Interval(1)));

        dates.Should().BeEmpty();
    }

    /// <inheritdoc cref="Weekly_ByCount_returns_empty_when_weekDays_is_empty"/>
    [Fact]
    public void Weekly_ByEndDate_returns_empty_when_weekDays_is_empty()
    {
        var weekDays = new WeekDays(false, false, false, false, false, false, false);
        var dates = Collect(Recurrence.Weekly(new DateOnly(2025, 1, 6), new DateOnly(2025, 3, 1), weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().BeEmpty();
    }

    [Fact]
    public void Weekly_ByCount_single_day_every_week()
    {
        // 2025-01-06 is Monday
        var begin = new DateOnly(2025, 1, 6);
        var weekDays = new WeekDays(DayOfWeek.Monday);

        var dates = Collect(Recurrence.Weekly(begin, 4, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().Equal(
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 13),
            new DateOnly(2025, 1, 20),
            new DateOnly(2025, 1, 27));
    }

    [Fact]
    public void Weekly_ByCount_two_days_every_week()
    {
        // 2025-01-06 is Monday
        var begin = new DateOnly(2025, 1, 6);
        var weekDays = new WeekDays(DayOfWeek.Monday, DayOfWeek.Wednesday);

        var dates = Collect(Recurrence.Weekly(begin, 4, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().Equal(
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 8),
            new DateOnly(2025, 1, 13),
            new DateOnly(2025, 1, 15));
    }

    [Fact]
    public void Weekly_ByCount_all_seven_days()
    {
        var begin = new DateOnly(2025, 1, 6); // Monday
        var weekDays = new WeekDays(true, true, true, true, true, true, true);

        var dates = Collect(Recurrence.Weekly(begin, 7, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().HaveCount(7);
        dates.Should().BeInAscendingOrder();
        // 7 consecutive days starting from Monday
        dates[0].Should().Be(new DateOnly(2025, 1, 6));
        dates[6].Should().Be(new DateOnly(2025, 1, 12));
    }

    [Fact]
    public void Weekly_ByCount_with_interval_2_skips_alternate_weeks()
    {
        var begin = new DateOnly(2025, 1, 6); // Monday
        var weekDays = new WeekDays(DayOfWeek.Monday);

        var dates = Collect(Recurrence.Weekly(begin, 3, weekDays, DayOfWeek.Monday, new Interval(2)));

        dates.Should().Equal(
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 20),
            new DateOnly(2025, 2, 3));
    }

    [Fact]
    public void Weekly_ByCount_beginDate_not_on_selected_day_starts_from_next_occurrence()
    {
        var begin = new DateOnly(2025, 1, 7); // Tuesday
        var weekDays = new WeekDays(DayOfWeek.Friday);

        var dates = Collect(Recurrence.Weekly(begin, 2, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates[0].DayOfWeek.Should().Be(DayOfWeek.Friday);
        dates[0].Should().Be(new DateOnly(2025, 1, 10));
    }

    [Fact]
    public void Weekly_ByCount_different_firstDayOfWeek()
    {
        var begin = new DateOnly(2025, 1, 5); // Sunday
        var weekDays = new WeekDays(DayOfWeek.Sunday);

        var dates = Collect(Recurrence.Weekly(begin, 3, weekDays, DayOfWeek.Sunday, new Interval(1)));

        dates.Should().Equal(
            new DateOnly(2025, 1, 5),
            new DateOnly(2025, 1, 12),
            new DateOnly(2025, 1, 19));
    }

    // --- by endDate ---

    [Fact]
    public void Weekly_ByEndDate_does_not_exceed_endDate()
    {
        var begin = new DateOnly(2025, 1, 6); // Monday
        var end = new DateOnly(2025, 1, 20);
        var weekDays = new WeekDays(DayOfWeek.Monday);

        var dates = Collect(Recurrence.Weekly(begin, end, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().Equal(
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 13),
            new DateOnly(2025, 1, 20));
        dates.Should().AllSatisfy(d => d.Should().BeOnOrBefore(end));
    }

    [Fact]
    public void Weekly_ByEndDate_crosses_year_boundary()
    {
        var begin = new DateOnly(2025, 12, 29); // Monday
        var end = new DateOnly(2026, 1, 12);
        var weekDays = new WeekDays(DayOfWeek.Monday);

        var dates = Collect(Recurrence.Weekly(begin, end, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().Equal(
            new DateOnly(2025, 12, 29),
            new DateOnly(2026, 1, 5),
            new DateOnly(2026, 1, 12));
    }

    // --- ordering ---

    [Fact]
    public void Weekly_all_dates_are_in_ascending_order()
    {
        var begin = new DateOnly(2025, 1, 1);
        var weekDays = new WeekDays(DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday);

        var dates = Collect(Recurrence.Weekly(begin, 50, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().BeInAscendingOrder();
    }

    /// <summary>The by-dates overload clips to the earlier of toDate and endDate.</summary>
    [Fact]
    public void Weekly_ByDates_clips_to_the_earlier_of_toDate_and_endDate()
    {
        var weekDays = new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday);
        // toDate before endDate: stop at toDate.
        var byTo = Collect(Recurrence.Weekly(
            new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31),
            new DateOnly(2026, 1, 12), new DateOnly(2026, 1, 23), weekDays, DayOfWeek.Monday, new Interval(1)));
        // toDate after endDate: stop at endDate (same window).
        var byEnd = Collect(Recurrence.Weekly(
            new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 23),
            new DateOnly(2026, 1, 12), new DateOnly(2026, 3, 31), weekDays, DayOfWeek.Monday, new Interval(1)));

        byTo.Should().Equal(byEnd).And.OnlyContain(d => d >= new DateOnly(2026, 1, 12) && d <= new DateOnly(2026, 1, 23));
        byTo.Should().NotBeEmpty();
    }

    /// <summary>
    /// Regression: a count larger than the occurrences left before <see cref="DateOnly.MaxValue"/>
    /// threw <see cref="ArgumentOutOfRangeException"/> instead of stopping at the last valid date.
    /// </summary>
    [Fact]
    public void Weekly_ByCount_stops_at_the_last_date_before_MaxValue()
    {
        var weekDays = new WeekDays(DayOfWeek.Monday);

        var dates = Collect(Recurrence.Weekly(
            new DateOnly(9999, 12, 1), int.MaxValue, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().Equal(
            new DateOnly(9999, 12, 6),
            new DateOnly(9999, 12, 13),
            new DateOnly(9999, 12, 20),
            new DateOnly(9999, 12, 27));
    }

    /// <summary>Regression: a large interval whose second occurrence is past year 9999 threw.</summary>
    [Fact]
    public void Weekly_ByCount_with_interval_past_MaxValue_yields_only_the_first_date()
    {
        var weekDays = new WeekDays(DayOfWeek.Monday);

        var dates = Collect(Recurrence.Weekly(
            new DateOnly(2024, 1, 1), 3, weekDays, DayOfWeek.Monday, new Interval(600_000)));

        dates.Should().Equal(new DateOnly(2024, 1, 1));
    }

    /// <summary>Regression: near the calendar end the result held more dates than requested.</summary>
    [Fact]
    public void Weekly_ByCount_near_MaxValue_respects_the_requested_count()
    {
        var weekDays = new WeekDays(true, true, true, true, true, true, true);

        var dates = Collect(Recurrence.Weekly(
            new DateOnly(9999, 12, 27), 2, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().Equal(new DateOnly(9999, 12, 27), new DateOnly(9999, 12, 28));
    }

    /// <summary>
    /// Regression: with <c>fromDate</c> before <c>beginDate</c> the series started on the first
    /// selected day of the begin week, which can be earlier than <c>beginDate</c>.
    /// </summary>
    [Fact]
    public void Weekly_ByCount_never_starts_before_beginDate_when_fromDate_is_earlier()
    {
        var weekDays = new WeekDays(DayOfWeek.Monday, DayOfWeek.Wednesday);

        // 2024-01-10 is a Wednesday; the Monday of that week (2024-01-08) is before the begin date.
        var dates = Collect(Recurrence.Weekly(
            new DateOnly(2024, 1, 10), new DateOnly(2023, 12, 1), 3, weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().Equal(
            new DateOnly(2024, 1, 10),
            new DateOnly(2024, 1, 15),
            new DateOnly(2024, 1, 17));
    }

    /// <summary>
    /// Regression: an end date before the first occurrence near the calendar start produced a
    /// negative day number and threw <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    [Fact]
    public void Weekly_ByDates_returns_empty_when_endDate_is_before_the_first_occurrence_near_MinValue()
    {
        var weekDays = new WeekDays(DayOfWeek.Wednesday);

        var dates = Collect(Recurrence.Weekly(
            new DateOnly(1, 1, 3), new DateOnly(1, 1, 1), weekDays, DayOfWeek.Monday, new Interval(1)));

        dates.Should().BeEmpty();
    }

    /// <summary>
    /// Regression: with a very large interval the length of the period in days wrapped around
    /// <see cref="int"/> and the call threw <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    [Theory]
    [InlineData(400_000_000)]
    [InlineData(613_566_757)] // 7 * 613,566,757 = 2^32 + 3, which wraps to 3 in int
    [InlineData(int.MaxValue)]
    public void Weekly_with_a_very_large_interval_yields_only_the_first_week(int interval)
    {
        var weekDays = new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday);
        var begin = new DateOnly(2024, 1, 1);
        var firstWeek = new[] { new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 5) };

        var byCount = Collect(Recurrence.Weekly(begin, 5, weekDays, DayOfWeek.Monday, new Interval(interval)));
        var byDates = Collect(Recurrence.Weekly(
            begin, DateOnly.MaxValue, weekDays, DayOfWeek.Monday, new Interval(interval)));
        var fromNextWeek = Collect(Recurrence.Weekly(
            begin, new DateOnly(2024, 1, 8), 5, weekDays, DayOfWeek.Monday, new Interval(interval)));

        byCount.Should().Equal(firstWeek);
        byDates.Should().Equal(firstWeek);
        fromNextWeek.Should().BeEmpty();
    }
}
