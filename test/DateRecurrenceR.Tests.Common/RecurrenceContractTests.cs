using DateRecurrenceR.Core;
using DateRecurrenceR.Recurrences;
using FluentAssertions;
using Xunit;

namespace DateRecurrenceR.Tests.Common;

/// <summary>
/// Contract tests for the invariants every <see cref="IRecurrence"/> implementation must hold:
/// the precomputed bounds match the enumerator, <c>Contains</c> agrees with the enumerator,
/// empty recurrences contain nothing, and sub-ranges contain only original occurrences.
/// Derive per recurrence type and supply the single range factory.
/// </summary>
/// <typeparam name="TRecurrence">The recurrence type under test.</typeparam>
public abstract class RecurrenceContractTests<TRecurrence> where TRecurrence : struct, IRecurrence
{
    /// <summary>Creates a recurrence from the specified range and the type's sample pattern.</summary>
    protected abstract TRecurrence Create(DateRange range);

    private TRecurrence CreateByCount(DateOnly beginDate, int count)
    {
        return Create(new DateRange(beginDate, count));
    }

    private TRecurrence CreateByEndDate(DateOnly beginDate, DateOnly endDate)
    {
        return Create(new DateRange(beginDate, endDate));
    }

    /// <summary>The begin date used by the contract facts.</summary>
    protected virtual DateOnly BeginDate => new(2026, 1, 15);

    /// <summary>Days probed beyond both ends in the Contains agreement check.</summary>
    protected virtual int ContainsWindowDays => 45;

    [Fact]
    public void ByCount_bounds_and_count_match_the_enumerator()
    {
        var sut = CreateByCount(BeginDate, 10);

        var dates = Collector.Collect(sut);

        dates.Should().HaveCount(10);
        sut.Count.Should().Be(10);
        sut.StartDate.Should().Be(dates.First());
        sut.StopDate.Should().Be(dates.Last());
        dates.Should().BeInAscendingOrder();
    }

    [Fact]
    public void ByEndDate_bounds_and_count_match_the_enumerator()
    {
        var probe = CreateByCount(BeginDate, 8);
        var sut = CreateByEndDate(BeginDate, probe.StopDate);

        var dates = Collector.Collect(sut);

        dates.Should().Equal(Collector.Collect(probe));
        sut.Count.Should().Be(8);
        sut.StartDate.Should().Be(dates.First());
        sut.StopDate.Should().Be(dates.Last());
    }

    [Fact]
    public void Contains_agrees_with_the_enumerator_for_every_date_in_the_window()
    {
        var sut = CreateByCount(BeginDate, 6);

        var dates = Collector.Collect(sut);
        var expected = new HashSet<DateOnly>(dates);

        for (var date = dates.First().AddDays(-ContainsWindowDays);
             date <= dates.Last().AddDays(ContainsWindowDays);
             date = date.AddDays(1))
        {
            sut.Contains(date).Should().Be(expected.Contains(date),
                $"Contains({date:yyyy-MM-dd}) must agree with the enumerator");
        }
    }

    [Fact]
    public void Empty_recurrence_contains_nothing_and_stays_empty()
    {
        var sut = CreateByCount(BeginDate, 0);

        sut.Count.Should().Be(0);
        Collector.Collect(sut).Should().BeEmpty();
        sut.Contains(sut.StartDate).Should().BeFalse();
        sut.Contains(BeginDate).Should().BeFalse();
        Collector.Collect(sut.GetSubRange(3)).Should().BeEmpty();
        Collector.Collect(sut.GetSubRange(BeginDate, 3)).Should().BeEmpty();
        Collector.Collect(sut.GetSubRange(BeginDate, BeginDate.AddDays(30))).Should().BeEmpty();
    }

    [Fact]
    public void SubRange_by_count_is_a_prefix_of_the_recurrence()
    {
        var sut = CreateByCount(BeginDate, 8);

        var dates = Collector.Collect(sut);
        var subRange = sut.GetSubRange(3);

        Collector.Collect(subRange).Should().Equal(dates.Take(3));
    }

    [Fact]
    public void SubRange_from_date_yields_only_original_occurrences()
    {
        var sut = CreateByCount(BeginDate, 8);

        var dates = Collector.Collect(sut);
        var subRange = sut.GetSubRange(dates[2].AddDays(1), 3);

        Collector.Collect(subRange).Should().Equal(dates.Skip(3).Take(3));
    }

    [Fact]
    public void SubRange_by_dates_yields_the_occurrences_within_the_bounds()
    {
        var sut = CreateByCount(BeginDate, 8);

        var dates = Collector.Collect(sut);
        var subRange = sut.GetSubRange(dates[2], dates[5]);

        Collector.Collect(subRange).Should().Equal(dates.Skip(2).Take(4));
    }

    [Fact]
    public void SubRange_by_dates_on_the_boxed_interface_yields_the_same_occurrences()
    {
        IRecurrence sut = CreateByCount(BeginDate, 8);

        var dates = Collector.Collect(sut);
        var subRange = sut.GetSubRange(dates[2], dates[5]);

        Collector.Collect(subRange).Should().Equal(dates.Skip(2).Take(4));
    }

    [Fact]
    public void Open_ended_range_without_count_or_end_date_creates_an_empty_recurrence()
    {
        // default(DateRange) has neither a count nor an end date, exercising the New(...) fallback.
        var sut = Create(default);

        sut.Count.Should().Be(0);
        Collector.Collect(sut).Should().BeEmpty();
        sut.Contains(sut.StartDate).Should().BeFalse();
    }

    /// <summary>
    /// Regression: <c>GetSubRange(takeCount)</c> ignored the size of the recurrence and
    /// returned occurrences after its last date.
    /// </summary>
    [Fact]
    public void SubRange_by_count_never_exceeds_the_recurrence()
    {
        var sut = CreateByCount(BeginDate, 4);

        var dates = Collector.Collect(sut);
        var subRange = sut.GetSubRange(10);

        Collector.Collect(subRange).Should().Equal(dates);
        subRange.Count.Should().Be(4);
        subRange.StopDate.Should().Be(sut.StopDate);
    }

    /// <summary>
    /// Regression: <c>GetSubRange(fromDate, takeCount)</c> continued the series past the
    /// last date of the recurrence when <c>takeCount</c> was larger than what is left.
    /// </summary>
    [Fact]
    public void SubRange_from_date_by_count_never_exceeds_the_recurrence()
    {
        var sut = CreateByCount(BeginDate, 6);

        var dates = Collector.Collect(sut);
        var subRange = sut.GetSubRange(dates[2], 10);

        Collector.Collect(subRange).Should().Equal(dates.Skip(2));
        subRange.StopDate.Should().Be(sut.StopDate);
    }

    /// <summary>
    /// Regression: <c>GetSubRange(fromDate, toDate)</c> with bounds wider than the recurrence
    /// returned dates before its first and after its last occurrence.
    /// </summary>
    [Fact]
    public void SubRange_by_dates_wider_than_the_recurrence_yields_the_recurrence()
    {
        var sut = CreateByCount(BeginDate, 6);

        var dates = Collector.Collect(sut);
        var subRange = sut.GetSubRange(sut.StartDate.AddYears(-1), sut.StopDate.AddYears(5));

        Collector.Collect(subRange).Should().Equal(dates);
        subRange.StartDate.Should().Be(sut.StartDate);
        subRange.StopDate.Should().Be(sut.StopDate);
        subRange.Count.Should().Be(6);
    }

    /// <summary>
    /// Regression: a sub-range with no occurrence in its bounds kept a real start/stop pair
    /// (weekly) or a negative count (monthly, yearly) instead of the empty state.
    /// </summary>
    [Fact]
    public void SubRange_by_dates_without_occurrences_is_empty()
    {
        var sut = CreateByCount(BeginDate, 8);

        var dates = Collector.Collect(sut);
        var between = sut.GetSubRange(dates[2].AddDays(1), dates[3].AddDays(-1));
        var inverted = sut.GetSubRange(dates[6], dates[1]);

        foreach (var subRange in new[] { between, inverted })
        {
            subRange.Count.Should().Be(0);
            Collector.Collect(subRange).Should().BeEmpty();
            for (var date = sut.StartDate; date <= sut.StopDate; date = date.AddDays(1))
            {
                subRange.Contains(date).Should().BeFalse($"an empty sub-range must not contain {date:O}");
            }
        }
    }

    /// <summary>
    /// Regression: an end date before the first occurrence produced a negative count
    /// (monthly, yearly) or a recurrence that still contained dates (weekly).
    /// </summary>
    [Fact]
    public void End_date_before_the_first_occurrence_creates_an_empty_recurrence()
    {
        var firstOccurrence = CreateByCount(BeginDate, 1).StartDate;

        var dayBefore = CreateByEndDate(BeginDate, firstOccurrence.AddDays(-1));
        var yearsBefore = CreateByEndDate(BeginDate, BeginDate.AddYears(-3));

        foreach (var sut in new[] { dayBefore, yearsBefore })
        {
            sut.Count.Should().Be(0);
            Collector.Collect(sut).Should().BeEmpty();
            sut.Contains(firstOccurrence).Should().BeFalse();
            sut.Contains(sut.StartDate).Should().BeFalse();
        }
    }

    [Fact]
    public void Any_First_and_Last_match_the_enumerator()
    {
        var sut = CreateByCount(BeginDate, 8);

        var dates = Collector.Collect(sut);

        sut.Any().Should().BeTrue();
        sut.First().Should().Be(dates.First());
        sut.Last().Should().Be(dates.Last());
        sut.TryGetFirst(out var first).Should().BeTrue();
        first.Should().Be(dates.First());
        sut.TryGetLast(out var last).Should().BeTrue();
        last.Should().Be(dates.Last());
    }

    [Fact]
    public void Sequence_methods_on_an_empty_recurrence_report_no_occurrences()
    {
        var sut = CreateByCount(BeginDate, 0);

        sut.Any().Should().BeFalse();
        FluentActions.Invoking(() => sut.First()).Should().Throw<InvalidOperationException>();
        FluentActions.Invoking(() => sut.Last()).Should().Throw<InvalidOperationException>();
        sut.TryGetFirst(out var first).Should().BeFalse();
        first.Should().Be(default(DateOnly));
        sut.TryGetLast(out var last).Should().BeFalse();
        last.Should().Be(default(DateOnly));
        FluentActions.Invoking(() => sut.ElementAt(0)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => sut.ElementAt(^1)).Should().Throw<ArgumentOutOfRangeException>();
        sut.IndexOf(BeginDate).Should().Be(-1);
        sut.IndexOf(sut.StartDate).Should().Be(-1);

        foreach (var slice in new[]
                 {
                     sut.Skip(1), sut.Skip(0), sut.SkipLast(1), sut.Take(3), sut.Take(..), sut.Take(1..^1),
                     sut.TakeLast(3)
                 })
        {
            AssertSequence(slice, [], "a slice of an empty recurrence is empty");
        }

        sut.ToArray().Should().BeEmpty();
        sut.ToList().Should().BeEmpty();
        sut.CopyTo(Span<DateOnly>.Empty).Should().Be(0);
    }

    [Fact]
    public void ElementAt_matches_the_enumerator_for_every_position()
    {
        var sut = CreateByCount(BeginDate, 12);

        var dates = Collector.Collect(sut);

        for (var i = 0; i < dates.Count; i++)
        {
            sut.ElementAt(i).Should().Be(dates[i], $"ElementAt({i}) must match the enumerator");
            sut.ElementAt(new Index(i)).Should().Be(dates[i], $"ElementAt(Index {i}) must match the enumerator");
            sut.ElementAt(^(i + 1)).Should().Be(dates[^(i + 1)], $"ElementAt(^{i + 1}) must match the enumerator");
        }
    }

    [Fact]
    public void ElementAt_outside_the_recurrence_throws()
    {
        var sut = CreateByCount(BeginDate, 5);

        FluentActions.Invoking(() => sut.ElementAt(-1)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => sut.ElementAt(5)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => sut.ElementAt(int.MaxValue)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => sut.ElementAt(int.MinValue)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => sut.ElementAt(^0)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => sut.ElementAt(^6)).Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => sut.ElementAt(new Index(5))).Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void IndexOf_agrees_with_the_enumerator_for_every_date_in_the_window()
    {
        var sut = CreateByCount(BeginDate, 6);

        var dates = Collector.Collect(sut);

        for (var date = dates.First().AddDays(-ContainsWindowDays);
             date <= dates.Last().AddDays(ContainsWindowDays);
             date = date.AddDays(1))
        {
            sut.IndexOf(date).Should().Be(dates.IndexOf(date),
                $"IndexOf({date:yyyy-MM-dd}) must agree with the enumerator");
        }
    }

    [Fact]
    public void Skip_and_Take_by_count_match_the_enumerator_for_every_count()
    {
        var sut = CreateByCount(BeginDate, 7);

        var dates = Collector.Collect(sut);

        for (var count = -2; count <= dates.Count + 2; count++)
        {
            AssertSequence(sut.Skip(count), dates.Skip(count).ToList(), $"Skip({count})");
            AssertSequence(sut.SkipLast(count), dates.SkipLast(count).ToList(), $"SkipLast({count})");
            AssertSequence(sut.Take(count), dates.Take(count).ToList(), $"Take({count})");
            AssertSequence(sut.TakeLast(count), dates.TakeLast(count).ToList(), $"TakeLast({count})");
        }

        AssertSequence(sut.Skip(int.MaxValue), [], "Skip(int.MaxValue)");
        AssertSequence(sut.SkipLast(int.MinValue), dates, "SkipLast(int.MinValue)");
        AssertSequence(sut.Take(int.MaxValue), dates, "Take(int.MaxValue)");
        AssertSequence(sut.TakeLast(int.MinValue), [], "TakeLast(int.MinValue)");
    }

    [Fact]
    public void Take_by_range_matches_the_enumerator_for_every_range()
    {
        var sut = CreateByCount(BeginDate, 6);

        var dates = Collector.Collect(sut);
        var bounds = new List<Index>();
        for (var value = 0; value <= dates.Count + 2; value++)
        {
            bounds.Add(new Index(value));
            bounds.Add(new Index(value, fromEnd: true));
        }

        foreach (var start in bounds)
        {
            foreach (var end in bounds)
            {
                var range = new Range(start, end);

                AssertSequence(sut.Take(range), dates.Take(range).ToList(), $"Take({range})");
            }
        }
    }

    [Fact]
    public void Slices_compose_and_stay_on_the_original_occurrences()
    {
        var sut = CreateByCount(BeginDate, 12);

        var dates = Collector.Collect(sut);
        var slice = sut.Skip(2).Take(8).SkipLast(1).TakeLast(5).Take(1..^1);

        AssertSequence(slice, dates.Skip(2).Take(8).SkipLast(1).TakeLast(5).Take(1..^1).ToList(), "chained slices");
        AssertSequence(slice.GetSubRange(2), dates.Skip(5).Take(2).ToList(), "GetSubRange(count) of a slice");
        AssertSequence(slice.GetSubRange(dates[5], dates[6]), dates.Skip(5).Take(2).ToList(),
            "GetSubRange(dates) of a slice");
        AssertSequence(slice.GetSubRange(dates[5].AddDays(1), 5), dates.Skip(6).Take(2).ToList(),
            "GetSubRange(date, count) of a slice");
    }

    [Fact]
    public void CopyTo_ToArray_and_ToList_match_the_enumerator()
    {
        var sut = CreateByCount(BeginDate, 9);

        var dates = Collector.Collect(sut);

        sut.ToArray().Should().Equal(dates);
        sut.ToList().Should().Equal(dates);
        sut.ToList().Capacity.Should().Be(dates.Count);

        var exact = new DateOnly[dates.Count];
        sut.CopyTo(exact).Should().Be(dates.Count);
        exact.Should().Equal(dates);

        var longer = new DateOnly[dates.Count + 3];
        sut.CopyTo(longer).Should().Be(dates.Count);
        longer.Take(dates.Count).Should().Equal(dates);
        longer.Skip(dates.Count).Should().OnlyContain(date => date == default);

        var shorter = new DateOnly[dates.Count - 1];
        FluentActions.Invoking(() => sut.CopyTo(shorter)).Should().Throw<ArgumentException>();
        shorter.Should().OnlyContain(date => date == default, "nothing is written when the destination is too short");
    }

    /// <summary>
    /// Overflow guard: positions are calculated with plain integer arithmetic, which must stay
    /// inside the calendar for a recurrence that is clamped at <see cref="DateOnly.MaxValue"/>.
    /// </summary>
    [Fact]
    public void Sequence_methods_at_the_calendar_end_match_the_enumerator()
    {
        var sut = CreateByCount(new DateOnly(9990, 1, 1), int.MaxValue);

        var dates = Collector.Collect(sut);

        dates.Should().NotBeEmpty();
        sut.Count.Should().Be(dates.Count);
        sut.ElementAt(^1).Should().Be(dates[^1]);
        sut.ElementAt(dates.Count - 1).Should().Be(sut.StopDate);
        sut.IndexOf(sut.StopDate).Should().Be(dates.Count - 1);
        for (var i = 0; i < dates.Count; i++)
        {
            if (sut.ElementAt(i) != dates[i] || sut.IndexOf(dates[i]) != i)
            {
                Assert.Fail($"position {i} ({dates[i]:yyyy-MM-dd}) does not match the enumerator");
            }
        }

        AssertSequence(sut.TakeLast(3), dates.TakeLast(3).ToList(), "TakeLast(3) at the calendar end");
        AssertSequence(sut.Skip(dates.Count - 2), dates.Skip(dates.Count - 2).ToList(), "Skip at the calendar end");
        AssertSequence(sut.SkipLast(1).TakeLast(2), dates.SkipLast(1).TakeLast(2).ToList(),
            "SkipLast then TakeLast at the calendar end");
    }

    /// <summary>
    /// Asserts that a recurrence produced by a sequence method is a consistent recurrence of its own:
    /// its enumerator, bounds, count, positions and <c>Contains</c> all describe the expected dates.
    /// </summary>
    private static void AssertSequence(IRecurrence actual, List<DateOnly> expected, string because)
    {
        Collector.Collect(actual).Should().Equal(expected, because);
        actual.Count.Should().Be(expected.Count, because);
        actual.Any().Should().Be(expected.Count > 0, because);
        actual.ToArray().Should().Equal(expected, because);

        if (expected.Count == 0)
        {
            actual.Contains(actual.StartDate).Should().BeFalse(because);
            actual.Contains(actual.StopDate).Should().BeFalse(because);
            return;
        }

        actual.StartDate.Should().Be(expected[0], because);
        actual.StopDate.Should().Be(expected[^1], because);

        for (var i = 0; i < expected.Count; i++)
        {
            actual.ElementAt(i).Should().Be(expected[i], because);
            actual.IndexOf(expected[i]).Should().Be(i, because);
            actual.Contains(expected[i]).Should().BeTrue(because);
        }

        actual.Contains(expected[0].AddDays(-1)).Should().BeFalse(because);
        actual.Contains(expected[^1].AddDays(1)).Should().BeFalse(because);
    }
}
