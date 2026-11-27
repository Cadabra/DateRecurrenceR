using DateRecurrenceR.Collections;
using DateRecurrenceR.Core;
using DateRecurrenceR.Helpers;
using DateRecurrenceR.Internals;

namespace DateRecurrenceR.Recurrences;

/// <summary>
/// Represents a yearly recurrence based on a specific day of the month within a year.
/// </summary>
public readonly partial struct YearlyByDayOfMonthRecurrence : IRecurrence<YearlyByDayOfMonthRecurrence, YearlyEnumerator>
{
    private readonly YearlyByDayOfMonthPattern _pattern;
    private readonly DateOnly _startDate;
    private readonly DateOnly _stopDate;
    private readonly int _count;

    /// <summary>
    /// Creates a new <see cref="YearlyByDayOfMonthRecurrence"/> from the specified range and pattern.
    /// </summary>
    /// <param name="dateRange">The date range for the recurrence.</param>
    /// <param name="pattern">The yearly recurrence pattern.</param>
    /// <returns>A new <see cref="YearlyByDayOfMonthRecurrence"/> instance.</returns>
    public static YearlyByDayOfMonthRecurrence New(DateRange dateRange, YearlyByDayOfMonthPattern pattern)
    {
        if (dateRange.Count is not null)
        {
            return New(dateRange.BeginDate, dateRange.BeginDate, dateRange.Count.Value, pattern);
        }

        if (dateRange.EndDate is not null)
        {
            return New(dateRange.BeginDate, dateRange.BeginDate, dateRange.EndDate.Value, pattern);
        }

        return new YearlyByDayOfMonthRecurrence(dateRange.BeginDate, 0, pattern);
    }

    private static YearlyByDayOfMonthRecurrence New(DateOnly beginDate, DateOnly fromDate, DateOnly toDate,
        YearlyByDayOfMonthPattern pattern)
    {
        var canStart = YearlyRecurrenceHelper.TryGetStartDate(
            beginDate,
            fromDate,
            YearlyDateResolver.ByDayOfMonth(pattern.MonthOfYear, pattern.DayOfMonth),
            pattern.Interval,
            out var startDate);

        if (!canStart)
        {
            return new YearlyByDayOfMonthRecurrence(beginDate, 0, pattern);
        }

        return new YearlyByDayOfMonthRecurrence(startDate, toDate, pattern);
    }

    private static YearlyByDayOfMonthRecurrence New(DateOnly beginDate, DateOnly fromDate, int count,
        YearlyByDayOfMonthPattern pattern)
    {
        var canStart = YearlyRecurrenceHelper.TryGetStartDate(
            beginDate,
            fromDate,
            YearlyDateResolver.ByDayOfMonth(pattern.MonthOfYear, pattern.DayOfMonth),
            pattern.Interval,
            out var startDate);

        if (!canStart)
        {
            return new YearlyByDayOfMonthRecurrence(beginDate, 0, pattern);
        }

        return new YearlyByDayOfMonthRecurrence(startDate, count, pattern);
    }

    private YearlyByDayOfMonthRecurrence(DateOnly startDate, int count, YearlyByDayOfMonthPattern pattern)
    {
        _pattern = pattern;

        if (count < 1)
        {
            _startDate = DateOnly.MaxValue;
            _stopDate = DateOnly.MinValue;
            _count = 0;
            return;
        }

        _startDate = startDate;

        (_stopDate, _count) = YearlyRecurrenceHelper.GetEndDateAndCount(
            _startDate,
            YearlyDateResolver.ByDayOfMonth(_pattern.MonthOfYear, _pattern.DayOfMonth),
            _pattern.Interval,
            count);
    }

    private YearlyByDayOfMonthRecurrence(DateOnly startDate, DateOnly endDate, YearlyByDayOfMonthPattern pattern)
    {
        _startDate = startDate;
        _pattern = pattern;

        (_stopDate, _count) = YearlyRecurrenceHelper.GetEndDateAndCount(
            _startDate,
            YearlyDateResolver.ByDayOfMonth(_pattern.MonthOfYear, _pattern.DayOfMonth),
            _pattern.Interval,
            endDate);

        if (_count < 1)
        {
            _startDate = DateOnly.MaxValue;
            _stopDate = DateOnly.MinValue;
            _count = 0;
        }
    }

    /// <inheritdoc />
    public DateOnly StartDate => _startDate;

    /// <inheritdoc />
    public DateOnly StopDate => _stopDate;

    /// <inheritdoc />
    public int Count => _count;

    /// <inheritdoc />
    public bool Contains(DateOnly dateToCheck)
    {
        if (dateToCheck.Month != _pattern.MonthOfYear) return false;

        if (dateToCheck < _startDate || _stopDate < dateToCheck) return false;

        if (dateToCheck.Day != Math.Min(DateTime.DaysInMonth(dateToCheck.Year, dateToCheck.Month), _pattern.DayOfMonth)) return false;

        return (dateToCheck.Year - _startDate.Year) % _pattern.Interval == 0;
    }

    /// <inheritdoc />
    public YearlyByDayOfMonthRecurrence GetSubRange(int takeCount)
    {
        if (_count == 0) return this;

        return new YearlyByDayOfMonthRecurrence(_startDate, Math.Min(takeCount, _count), _pattern);
    }

    /// <inheritdoc />
    public YearlyByDayOfMonthRecurrence GetSubRange(DateOnly fromDate, int takeCount)
    {
        if (_count == 0) return this;

        var bounded = New(_startDate, fromDate, _stopDate, _pattern);
        if (takeCount >= bounded._count) return bounded;

        return new YearlyByDayOfMonthRecurrence(bounded._startDate, takeCount, _pattern);
    }

    /// <inheritdoc />
    public YearlyByDayOfMonthRecurrence GetSubRange(DateOnly fromDate, DateOnly toDate)
    {
        if (_count == 0) return this;

        return New(_startDate, fromDate, toDate < _stopDate ? toDate : _stopDate, _pattern);
    }

    IRecurrence IRecurrence.GetSubRange(int takeCount)
    {
        return GetSubRange(takeCount);
    }

    IRecurrence IRecurrence.GetSubRange(DateOnly fromDate, int takeCount)
    {
        return GetSubRange(fromDate, takeCount);
    }

    IRecurrence IRecurrence.GetSubRange(DateOnly fromDate, DateOnly toDate)
    {
        return GetSubRange(fromDate, toDate);
    }

    /// <inheritdoc />
    public YearlyEnumerator GetEnumerator()
    {
        return new YearlyEnumerator(
            _startDate.Year,
            _count,
            _pattern.Interval,
            YearlyDateResolver.ByDayOfMonth(_pattern.MonthOfYear, _pattern.DayOfMonth));
    }

    IEnumerator<DateOnly> IRecurrence.GetEnumerator()
    {
        return GetEnumerator();
    }
}