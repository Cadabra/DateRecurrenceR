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
}
