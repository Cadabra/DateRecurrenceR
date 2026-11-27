using DateRecurrenceR.Core;
using DateRecurrenceR.Tests.Common;
using DateRecurrenceR.Recurrences;
using FluentAssertions;
using JetBrains.Annotations;

namespace DateRecurrenceR.Tests.Unit.Recurrences;

[TestSubject(typeof(WeeklyByWeekDaysRecurrence))]
public class WeeklyByWeekDaysRecurrenceTests : RecurrenceContractTests<WeeklyByWeekDaysRecurrence>
{
    private static List<DateOnly> Collect(WeeklyByWeekDaysRecurrence recurrence)
    {
        var list = new List<DateOnly>();
        var enumerator = recurrence.GetEnumerator();
        while (enumerator.MoveNext()) list.Add(enumerator.Current);
        return list;
    }

    /// <summary>
    /// Regression: a pattern with no selected days reached the weekly helpers, which divide by
    /// the number of selected days, and threw <see cref="DivideByZeroException"/>.
    /// </summary>
    [Fact]
    public void New_with_empty_weekDays_returns_empty_recurrence()
    {
        // Arrange
        var pattern = new WeeklyByWeekDaysPattern(new Interval(1), default, DayOfWeek.Monday);

        // Act
        var byCount = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2026, 1, 1), 5), pattern);
        var byEndDate = WeeklyByWeekDaysRecurrence.New(
            new DateRange(new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1)), pattern);

        // Assert
        byCount.Count.Should().Be(0);
        Collect(byCount).Should().BeEmpty();
        byCount.Contains(new DateOnly(2026, 1, 1)).Should().BeFalse();
        byEndDate.Count.Should().Be(0);
        Collect(byEndDate).Should().BeEmpty();
    }

    /// <summary>
    /// Regression: the count-based end date landed in an off-grid week when the last occurrence
    /// wraps past the end of the week with interval &gt; 1.
    /// </summary>
    [Fact]
    public void StopDate_by_count_with_interval_2_is_last_enumerated_date()
    {
        // Arrange
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(2),
            new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday),
            DayOfWeek.Monday);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2026, 1, 1), 10), pattern);

        // Act
        var dates = Collect(sut);

        // Assert
        dates.Should().Equal(
            new DateOnly(2026, 1, 2),
            new DateOnly(2026, 1, 12),
            new DateOnly(2026, 1, 16),
            new DateOnly(2026, 1, 26),
            new DateOnly(2026, 1, 30),
            new DateOnly(2026, 2, 9),
            new DateOnly(2026, 2, 13),
            new DateOnly(2026, 2, 23),
            new DateOnly(2026, 2, 27),
            new DateOnly(2026, 3, 9));
        sut.StartDate.Should().Be(dates.First());
        sut.StopDate.Should().Be(dates.Last());
        sut.Count.Should().Be(dates.Count);
        sut.Contains(dates.Last()).Should().BeTrue();
    }

    [Theory]
    [InlineData(2, DayOfWeek.Monday, 1)]
    [InlineData(2, DayOfWeek.Monday, 2)]
    [InlineData(2, DayOfWeek.Monday, 9)]
    [InlineData(2, DayOfWeek.Monday, 10)]
    [InlineData(3, DayOfWeek.Sunday, 7)]
    [InlineData(3, DayOfWeek.Wednesday, 11)]
    [InlineData(4, DayOfWeek.Saturday, 13)]
    public void StopDate_by_count_with_interval_greater_than_1_is_last_enumerated_date(
        int interval, DayOfWeek firstDayOfWeek, int count)
    {
        // Arrange
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(interval),
            new WeekDays(DayOfWeek.Sunday, DayOfWeek.Tuesday, DayOfWeek.Friday),
            firstDayOfWeek);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2026, 1, 1), count), pattern);

        // Act
        var dates = Collect(sut);

        // Assert
        dates.Should().HaveCount(count);
        sut.StopDate.Should().Be(dates.Last());
        sut.Count.Should().Be(count);
    }

    /// <summary>
    /// Regression: the week-grid check in <see cref="WeeklyByWeekDaysRecurrence.Contains"/> accepted
    /// residue 7, the first day of an off-grid week.
    /// </summary>
    [Fact]
    public void Contains_rejects_days_of_off_grid_weeks()
    {
        // Arrange
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(2),
            new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday),
            DayOfWeek.Monday);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2026, 1, 1), 10), pattern);

        // Assert
        // 2026-01-05 is a Monday in the off-grid week Jan 5..11: residue 7
        sut.Contains(new DateOnly(2026, 1, 5)).Should().BeFalse();
        // 2026-01-09 is a Friday in the same off-grid week: residue 11
        sut.Contains(new DateOnly(2026, 1, 9)).Should().BeFalse();
        // on-grid occurrences around the off-grid week
        sut.Contains(new DateOnly(2026, 1, 2)).Should().BeTrue();
        sut.Contains(new DateOnly(2026, 1, 12)).Should().BeTrue();
    }

    /// <summary>
    /// A selected day on the last day of the week has residue 6 (still on-grid) while the next day
    /// has residue 7 (off-grid): both sides of the boundary must be classified correctly.
    /// </summary>
    [Fact]
    public void Contains_boundary_residues_6_and_7()
    {
        // Arrange: weeks start on Monday, so Sunday is the last day (residue 6) of an on-grid week
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(2),
            new WeekDays(DayOfWeek.Sunday, DayOfWeek.Monday),
            DayOfWeek.Monday);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2026, 1, 5), 6), pattern);

        // Act
        var dates = Collect(sut);

        // Assert
        dates.Should().Equal(
            new DateOnly(2026, 1, 5),
            new DateOnly(2026, 1, 11),
            new DateOnly(2026, 1, 19),
            new DateOnly(2026, 1, 25),
            new DateOnly(2026, 2, 2),
            new DateOnly(2026, 2, 8));
        // 2026-01-11 is the on-grid Sunday: residue 6
        sut.Contains(new DateOnly(2026, 1, 11)).Should().BeTrue();
        // 2026-01-12 is the off-grid Monday right after it: residue 7
        sut.Contains(new DateOnly(2026, 1, 12)).Should().BeFalse();
    }

    [Theory]
    [InlineData(1, DayOfWeek.Monday)]
    [InlineData(2, DayOfWeek.Monday)]
    [InlineData(2, DayOfWeek.Sunday)]
    [InlineData(3, DayOfWeek.Thursday)]
    public void Contains_agrees_with_enumerator_for_every_date_in_range(int interval, DayOfWeek firstDayOfWeek)
    {
        // Arrange
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(interval),
            new WeekDays(DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Friday),
            firstDayOfWeek);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2026, 1, 1), 12), pattern);

        // Act
        var dates = Collect(sut);
        var expected = new HashSet<DateOnly>(dates);

        // Assert
        for (var date = dates.First().AddDays(-interval * 7); date <= dates.Last().AddDays(interval * 7); date = date.AddDays(1))
        {
            sut.Contains(date).Should().Be(expected.Contains(date), $"Contains({date:yyyy-MM-dd}) must agree with the enumerator");
        }
    }

    /// <summary>
    /// Regression: the endDate-based count included selected days of an off-grid week right after
    /// the last on-grid occurrence, so the enumerator ran past the end date.
    /// </summary>
    [Fact]
    public void ByEndDate_does_not_enumerate_beyond_endDate_when_endDate_is_in_off_grid_week()
    {
        // Arrange: weeks start on Monday; endDate 2026-01-12 is the off-grid Monday after Sun Jan 11
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(2),
            new WeekDays(DayOfWeek.Sunday, DayOfWeek.Monday),
            DayOfWeek.Monday);
        var sut = WeeklyByWeekDaysRecurrence.New(
            new DateRange(new DateOnly(2026, 1, 5), new DateOnly(2026, 1, 12)), pattern);

        // Act
        var dates = Collect(sut);

        // Assert
        dates.Should().Equal(new DateOnly(2026, 1, 5), new DateOnly(2026, 1, 11));
        sut.StopDate.Should().Be(dates.Last());
        sut.Count.Should().Be(dates.Count);
    }

    [Fact]
    public void Enumerator_matches_Recurrence_all_days_large_interval()
    {
        // Arrange
        var beginDate = new DateOnly(1, 1, 1); // Monday
        var endDate = beginDate.AddDays(6000);
        var weekDays = new WeekDays(true, true, true, true, true, true, true);
        var firstDayOfWeek = DayOfWeek.Monday;
        var interval = new Interval(110);
        var weeklyPattern = new WeeklyByWeekDaysPattern(interval, weekDays, firstDayOfWeek);
        var enumerator = Recurrence.Weekly(beginDate, endDate, weekDays, firstDayOfWeek, interval);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(beginDate, endDate), weeklyPattern);

        // Act
        var list = new List<DateOnly>();
        var allContained = true;
        using var e = sut.GetEnumerator();
        while (enumerator.MoveNext())
        {
            e.MoveNext();
            enumerator.Current.Should().Be(e.Current);
            list.Add(enumerator.Current);
            allContained &= sut.Contains(enumerator.Current);
        }

        e.MoveNext().Should().Be(enumerator.MoveNext());

        // Assert
        beginDate.Should().Be(list.First());
        sut.StartDate.Should().Be(list.First());
        sut.StopDate.Should().Be(list.Last());
        sut.Count.Should().Be(list.Count);
        allContained.Should().BeTrue();
    }

    [Fact]
    public void Enumerator_matches_Contains_all_days_short_range()
    {
        // Arrange
        var beginDate = new DateOnly(1, 1, 3); // Wednesday
        var endDate = beginDate.AddDays(20);
        var weekDays = new WeekDays(true, true, true, true, true, true, true);
        var firstDayOfWeek = DayOfWeek.Monday;
        var interval = new Interval(1);
        var weeklyPattern = new WeeklyByWeekDaysPattern(interval, weekDays, firstDayOfWeek);
        var enumerator = Recurrence.Weekly(beginDate, endDate, weekDays, firstDayOfWeek, interval);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(beginDate, endDate), weeklyPattern);

        // Act
        var list = new List<DateOnly>();
        var allContained = true;
        while (enumerator.MoveNext())
        {
            list.Add(enumerator.Current);
            allContained &= sut.Contains(enumerator.Current);
        }

        // Assert
        beginDate.Should().Be(list.First());
        sut.StartDate.Should().Be(list.First());
        sut.StopDate.Should().Be(list.Last());
        sut.Count.Should().Be(list.Count);
        allContained.Should().BeTrue();
    }

    [Fact]
    public void Enumerator_matches_Contains_two_days_short_range()
    {
        // Arrange
        var beginDate = new DateOnly(1, 1, 5); // Friday
        var endDate = beginDate.AddDays(20);
        var weekDays = new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday);
        var firstDayOfWeek = DayOfWeek.Monday;
        var interval = new Interval(1);
        var weeklyPattern = new WeeklyByWeekDaysPattern(interval, weekDays, firstDayOfWeek);
        var enumerator = Recurrence.Weekly(beginDate, endDate, weekDays, firstDayOfWeek, interval);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(beginDate, endDate), weeklyPattern);

        // Act
        var list = new List<DateOnly>();
        var allContained = true;
        while (enumerator.MoveNext())
        {
            list.Add(enumerator.Current);
            allContained &= sut.Contains(enumerator.Current);
        }

        // Assert
        sut.StartDate.Should().Be(list.First());
        sut.StopDate.Should().Be(list.Last());
        sut.Count.Should().Be(list.Count);
        allContained.Should().BeTrue();
    }

    [Fact]
    public void Enumerator_matches_Contains_all_days_Tuesday_firstDayOfWeek_large_interval()
    {
        // Arrange
        var beginDate = new DateOnly(1, 1, 3); // Wednesday
        var endDate = beginDate.AddDays(6000);
        var weekDays = new WeekDays(true, true, true, true, true, true, true);
        var firstDayOfWeek = DayOfWeek.Tuesday;
        var interval = new Interval(110);
        var weeklyPattern = new WeeklyByWeekDaysPattern(interval, weekDays, firstDayOfWeek);
        var enumerator = Recurrence.Weekly(beginDate, endDate, weekDays, firstDayOfWeek, interval);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(beginDate, endDate), weeklyPattern);

        // Act
        var list = new List<DateOnly>();
        var allContained = true;
        while (enumerator.MoveNext())
        {
            list.Add(enumerator.Current);
            allContained &= sut.Contains(enumerator.Current);
        }

        // Assert
        beginDate.Should().Be(list.First());
        sut.StartDate.Should().Be(list.First());
        sut.StopDate.Should().Be(list.Last());
        sut.Count.Should().Be(list.Count);
        allContained.Should().BeTrue();
    }

    [Fact]
    public void Enumerator_matches_Contains_two_days_Tuesday_firstDayOfWeek_large_interval()
    {
        // Arrange
        var beginDate = new DateOnly(1, 1, 5); // Friday
        var endDate = beginDate.AddDays(6000);
        var weekDays = new WeekDays(DayOfWeek.Tuesday, DayOfWeek.Friday);
        var firstDayOfWeek = DayOfWeek.Tuesday;
        var interval = new Interval(110);
        var weeklyPattern = new WeeklyByWeekDaysPattern(interval, weekDays, firstDayOfWeek);
        var enumerator = Recurrence.Weekly(beginDate, endDate, weekDays, firstDayOfWeek, interval);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(beginDate, endDate), weeklyPattern);

        // Act
        var list = new List<DateOnly>();
        var allContained = true;
        while (enumerator.MoveNext())
        {
            list.Add(enumerator.Current);
            allContained &= sut.Contains(enumerator.Current);
        }

        // Assert
        beginDate.Should().Be(list.First());
        sut.StartDate.Should().Be(list.First());
        sut.StopDate.Should().Be(list.Last());
        sut.Count.Should().Be(list.Count);
        allContained.Should().BeTrue();
    }

    protected override WeeklyByWeekDaysRecurrence Create(DateRange range)
    {
        return WeeklyByWeekDaysRecurrence.New(range, new WeeklyByWeekDaysPattern(new Interval(2), new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday), DayOfWeek.Monday));
    }

    /// <summary>When no selected weekday fits before the calendar end, the recurrence is empty.</summary>
    [Fact]
    public void New_that_cannot_start_before_the_calendar_end_is_empty()
    {
        var end = new DateOnly(9999, 12, 31);
        var otherDay = (DayOfWeek)(((int)end.DayOfWeek + 1) % 7);
        var pattern = new WeeklyByWeekDaysPattern(new Interval(1), new WeekDays(otherDay), DayOfWeek.Monday);

        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(end, 5), pattern);

        sut.Count.Should().Be(0);
        Collect(sut).Should().BeEmpty();
    }

    /// <summary>
    /// Regression: a sub-range taken from a date before the week of the first occurrence started
    /// on an earlier selected day of that week, before the recurrence itself starts.
    /// </summary>
    [Fact]
    public void GetSubRange_from_an_earlier_date_never_starts_before_the_recurrence()
    {
        // Arrange: 2024-01-10 is a Wednesday, so the Monday of that week is not an occurrence.
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(1), new WeekDays(DayOfWeek.Monday, DayOfWeek.Wednesday), DayOfWeek.Monday);
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2024, 1, 10), 5), pattern);

        // Act
        var byCount = sut.GetSubRange(new DateOnly(2024, 1, 1), 3);
        var byDates = sut.GetSubRange(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 16));

        // Assert
        byCount.StartDate.Should().Be(new DateOnly(2024, 1, 10));
        Collect(byCount).Should().Equal(
            new DateOnly(2024, 1, 10), new DateOnly(2024, 1, 15), new DateOnly(2024, 1, 17));
        Collect(byDates).Should().Equal(new DateOnly(2024, 1, 10), new DateOnly(2024, 1, 15));
    }

    /// <summary>
    /// Regression: a count larger than the occurrences left before <see cref="DateOnly.MaxValue"/>
    /// threw <see cref="ArgumentOutOfRangeException"/> when the recurrence was created.
    /// </summary>
    [Fact]
    public void New_by_count_is_limited_by_the_calendar_end()
    {
        // Arrange
        var pattern = new WeeklyByWeekDaysPattern(new Interval(1), new WeekDays(DayOfWeek.Monday), DayOfWeek.Monday);

        // Act
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(9999, 12, 1), int.MaxValue), pattern);

        // Assert
        sut.Count.Should().Be(4);
        sut.StartDate.Should().Be(new DateOnly(9999, 12, 6));
        sut.StopDate.Should().Be(new DateOnly(9999, 12, 27));
        Collect(sut).Should().HaveCount(4);
    }

    /// <summary>
    /// Regression: with a very large interval <c>Contains</c> and the count used a period length
    /// that had wrapped around <see cref="int"/>.
    /// </summary>
    [Theory]
    [InlineData(400_000_000)]
    [InlineData(613_566_757)] // 7 * 613,566,757 = 2^32 + 3, which wraps to 3 in int
    [InlineData(int.MaxValue)]
    public void Recurrence_with_a_very_large_interval_holds_only_the_first_week(int interval)
    {
        // Arrange
        var pattern = new WeeklyByWeekDaysPattern(
            new Interval(interval), new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday), DayOfWeek.Monday);

        // Act
        var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(new DateOnly(2024, 1, 1)), pattern);

        // Assert
        sut.Count.Should().Be(2);
        sut.StopDate.Should().Be(new DateOnly(2024, 1, 5));
        Collect(sut).Should().Equal(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 5));
        sut.Contains(new DateOnly(2024, 1, 5)).Should().BeTrue();
        sut.Contains(new DateOnly(2024, 1, 8)).Should().BeFalse();
        sut.ElementAt(0).Should().Be(new DateOnly(2024, 1, 1));
        sut.ElementAt(^1).Should().Be(new DateOnly(2024, 1, 5));
        sut.IndexOf(new DateOnly(2024, 1, 5)).Should().Be(1);
        sut.IndexOf(new DateOnly(2024, 1, 8)).Should().Be(-1);
        Collect(sut.Skip(1)).Should().Equal(new DateOnly(2024, 1, 5));
    }

    /// <summary>
    /// <c>ElementAt</c> and <c>IndexOf</c> are calculated from the weekday layout instead of being
    /// enumerated, so they are checked against the enumerator for every combination of selected days,
    /// first day of the week and weekday of the begin date.
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ElementAt_and_IndexOf_match_the_enumerator_for_every_weekday_layout(int interval)
    {
        const int count = 17;

        for (var mask = 1; mask < 1 << DaysInWeek; mask++)
        {
            var weekDays = new WeekDays(
                (mask & 1) != 0,
                (mask & 2) != 0,
                (mask & 4) != 0,
                (mask & 8) != 0,
                (mask & 16) != 0,
                (mask & 32) != 0,
                (mask & 64) != 0);

            for (var firstDayOfWeek = DayOfWeek.Sunday; firstDayOfWeek <= DayOfWeek.Saturday; firstDayOfWeek++)
            {
                var pattern = new WeeklyByWeekDaysPattern(new Interval(interval), weekDays, firstDayOfWeek);

                for (var beginOffset = 0; beginOffset < DaysInWeek; beginOffset++)
                {
                    var beginDate = new DateOnly(2026, 1, 1).AddDays(beginOffset);
                    var sut = WeeklyByWeekDaysRecurrence.New(new DateRange(beginDate, count), pattern);
                    var skipped = sut.Skip(3);
                    var dates = Collect(sut);
                    var layout = $"days mask {mask}, week starts on {firstDayOfWeek}, begin date {beginDate:yyyy-MM-dd}";

                    if (dates.Count != count) Assert.Fail($"unexpected count {dates.Count} for {layout}");

                    for (var i = 0; i < count; i++)
                    {
                        if (sut.ElementAt(i) != dates[i])
                        {
                            Assert.Fail($"ElementAt({i}) is {sut.ElementAt(i):yyyy-MM-dd}, expected {dates[i]:yyyy-MM-dd} for {layout}");
                        }

                        if (sut.IndexOf(dates[i]) != i)
                        {
                            Assert.Fail($"IndexOf({dates[i]:yyyy-MM-dd}) is {sut.IndexOf(dates[i])}, expected {i} for {layout}");
                        }

                        // A slice re-anchors the recurrence on a later occurrence and must keep every position.
                        var expectedInSlice = i < 3 ? -1 : i - 3;
                        if (skipped.IndexOf(dates[i]) != expectedInSlice)
                        {
                            Assert.Fail($"Skip(3).IndexOf({dates[i]:yyyy-MM-dd}) is {skipped.IndexOf(dates[i])}, expected {expectedInSlice} for {layout}");
                        }

                        if (i >= 3 && skipped.ElementAt(i - 3) != dates[i])
                        {
                            Assert.Fail($"Skip(3).ElementAt({i - 3}) is {skipped.ElementAt(i - 3):yyyy-MM-dd}, expected {dates[i]:yyyy-MM-dd} for {layout}");
                        }
                    }

                    if (!Collect(skipped).SequenceEqual(dates.Skip(3)))
                    {
                        Assert.Fail($"Skip(3) does not enumerate the remaining occurrences for {layout}");
                    }
                }
            }
        }
    }
}
