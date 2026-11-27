using DateRecurrenceR.Collections;
using DateRecurrenceR.Core;
using DateRecurrenceR.Helpers;
using DateRecurrenceR.Internals;

namespace DateRecurrenceR.Recurrences;

/// <summary>
/// Represents a weekly recurrence based on specific days of the week.
/// </summary>
public readonly partial struct WeeklyByWeekDaysRecurrence : IRecurrence<WeeklyByWeekDaysRecurrence, WeeklyEnumerator>
{
    private readonly WeeklyByWeekDaysPattern _pattern;
    private readonly WeeklyHash _weeklyHash;
    private readonly DateOnly _startDate;
    private readonly DateOnly _stopDate;
    private readonly int _count;

    /// <summary>
    /// Creates a new <see cref="WeeklyByWeekDaysRecurrence"/> from the specified range and pattern.
    /// </summary>
    /// <param name="dateRange">The date range for the recurrence.</param>
    /// <param name="pattern">The weekly recurrence pattern.</param>
    /// <returns>A new <see cref="WeeklyByWeekDaysRecurrence"/> instance.</returns>
    public static WeeklyByWeekDaysRecurrence New(DateRange dateRange, WeeklyByWeekDaysPattern pattern)
    {
        // A pattern with no selected days yields nothing; the weekly helpers divide by the
        // number of selected days, so it must not reach them.
        if (pattern.WeekDays.CountOfSelected == 0)
        {
            return new WeeklyByWeekDaysRecurrence(dateRange.BeginDate, 0, default, pattern);
        }

        if (dateRange.Count is not null)
        {
            return New(dateRange.BeginDate, dateRange.BeginDate, dateRange.Count.Value, pattern);
        }

        if (dateRange.EndDate is not null)
        {
            return New(dateRange.BeginDate, dateRange.BeginDate, dateRange.EndDate.Value, pattern);
        }

        return new WeeklyByWeekDaysRecurrence(dateRange.BeginDate, 0, default, pattern);
    }

    private static WeeklyByWeekDaysRecurrence New(DateOnly beginDate, DateOnly fromDate, DateOnly toDate,
        WeeklyByWeekDaysPattern pattern)
    {
        var patternHash =
            WeeklyRecurrenceHelper.GetPatternHash(pattern.WeekDays, pattern.Interval, pattern.FirstDayOfWeek);

        var canStart = WeeklyRecurrenceHelper.TryGetStartDate(
            beginDate,
            fromDate,
            patternHash,
            pattern.WeekDays,
            pattern.FirstDayOfWeek,
            pattern.Interval,
            out var startDate);

        if (!canStart)
        {
            return new WeeklyByWeekDaysRecurrence(beginDate, 0, patternHash, pattern);
        }

        return new WeeklyByWeekDaysRecurrence(startDate, toDate, patternHash, pattern);
    }

    private static WeeklyByWeekDaysRecurrence New(DateOnly beginDate, DateOnly fromDate, int count,
        WeeklyByWeekDaysPattern pattern)
    {
        var patternHash =
            WeeklyRecurrenceHelper.GetPatternHash(pattern.WeekDays, pattern.Interval, pattern.FirstDayOfWeek);

        var canStart = WeeklyRecurrenceHelper.TryGetStartDate(
            beginDate,
            fromDate,
            patternHash,
            pattern.WeekDays,
            pattern.FirstDayOfWeek,
            pattern.Interval,
            out var startDate);

        if (!canStart)
        {
            return new WeeklyByWeekDaysRecurrence(beginDate, 0, patternHash, pattern);
        }

        return new WeeklyByWeekDaysRecurrence(startDate, count, patternHash, pattern);
    }

    private WeeklyByWeekDaysRecurrence(DateOnly startDate, int count, WeeklyHash weeklyHash,
        WeeklyByWeekDaysPattern pattern)
    {
        _weeklyHash = weeklyHash;
        _pattern = pattern;

        if (count < 1)
        {
            _startDate = DateOnly.MaxValue;
            _stopDate = DateOnly.MinValue;
            _count = 0;
            return;
        }

        _startDate = startDate;

        (_stopDate, _count) = WeeklyRecurrenceHelper.GetEndDateAndCount(
            _startDate,
            pattern.WeekDays,
            pattern.FirstDayOfWeek,
            pattern.Interval,
            count);
    }

    private WeeklyByWeekDaysRecurrence(DateOnly startDate, DateOnly endDate, WeeklyHash weeklyHash,
        WeeklyByWeekDaysPattern pattern)
    {
        _startDate = startDate;
        _weeklyHash = weeklyHash;
        _pattern = pattern;

        (_stopDate, _count) = WeeklyRecurrenceHelper.GetEndDateAndCount(
            _startDate,
            pattern.WeekDays,
            pattern.FirstDayOfWeek,
            pattern.Interval,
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
        if (!_pattern.WeekDays[dateToCheck.DayOfWeek]) return false;

        if (dateToCheck < _startDate || _stopDate < dateToCheck) return false;

        var fwdI = WeekDaysHelper.DayToIndex(_startDate.DayOfWeek, _pattern.FirstDayOfWeek);
        if ((dateToCheck.DayNumber - _startDate.DayNumber + fwdI) % ((long)_pattern.Interval * DaysInWeek) >= DaysInWeek)
            return false;

        return true;
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence GetSubRange(int takeCount)
    {
        if (_count == 0) return this;

        return new WeeklyByWeekDaysRecurrence(_startDate, Math.Min(takeCount, _count), _weeklyHash, _pattern);
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence GetSubRange(DateOnly fromDate, int takeCount)
    {
        if (_count == 0) return this;

        var bounded = New(_startDate, fromDate, _stopDate, _pattern);
        if (takeCount >= bounded._count) return bounded;

        return new WeeklyByWeekDaysRecurrence(bounded._startDate, takeCount, _weeklyHash, _pattern);
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence GetSubRange(DateOnly fromDate, DateOnly toDate)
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
    public WeeklyEnumerator GetEnumerator()
    {
        return new WeeklyEnumerator(_startDate, _count, _weeklyHash);
    }

    IEnumerator<DateOnly> IRecurrence.GetEnumerator()
    {
        return GetEnumerator();
    }
}
