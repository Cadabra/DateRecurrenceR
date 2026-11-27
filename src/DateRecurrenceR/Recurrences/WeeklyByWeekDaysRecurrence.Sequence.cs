using DateRecurrenceR.Helpers;
using DateRecurrenceR.Internals;

namespace DateRecurrenceR.Recurrences;

public readonly partial struct WeeklyByWeekDaysRecurrence
{
    // Trusted constructor: the caller has already calculated the bounds and the count,
    // so nothing is validated or recalculated here.
    private WeeklyByWeekDaysRecurrence(DateOnly startDate, DateOnly stopDate, int count, WeeklyHash weeklyHash,
        WeeklyByWeekDaysPattern pattern)
    {
        _pattern = pattern;
        _weeklyHash = weeklyHash;
        _startDate = startDate;
        _stopDate = stopDate;
        _count = count;
    }

    /// <inheritdoc />
    public bool Any()
    {
        return _count > 0;
    }

    /// <inheritdoc />
    public DateOnly First()
    {
        if (_count == 0) SequenceHelper.ThrowNoElements();

        return _startDate;
    }

    /// <inheritdoc />
    public DateOnly Last()
    {
        if (_count == 0) SequenceHelper.ThrowNoElements();

        return _stopDate;
    }

    /// <inheritdoc />
    public bool TryGetFirst(out DateOnly result)
    {
        result = _count > 0 ? _startDate : default;

        return _count > 0;
    }

    /// <inheritdoc />
    public bool TryGetLast(out DateOnly result)
    {
        result = _count > 0 ? _stopDate : default;

        return _count > 0;
    }

    /// <inheritdoc />
    public DateOnly ElementAt(int index)
    {
        if ((uint)index >= (uint)_count) SequenceHelper.ThrowIndexOutOfRange();

        return GetAt(index);
    }

    /// <inheritdoc />
    public DateOnly ElementAt(Index index)
    {
        return GetAt(SequenceHelper.GetOffset(_count, index));
    }

    /// <inheritdoc />
    public int IndexOf(DateOnly dateToFind)
    {
        if (!Contains(dateToFind)) return -1;

        // Every period of "interval" weeks counted from the start date holds the same number of
        // occurrences. Within the period, the position of the date equals the number of selected
        // days between the weekday of the start date and the weekday of the date.
        var startDayOfWeek = _startDate.DayOfWeek;
        var periods = (int)((dateToFind.DayNumber - _startDate.DayNumber) / ((long)DaysInWeek * _pattern.Interval));
        var daysFromStartDay = WeekDaysHelper.GetDiffToDay(startDayOfWeek, dateToFind.DayOfWeek);

        return periods * _pattern.WeekDays.CountOfSelected
               + _pattern.WeekDays.GetCountOfSelected(daysFromStartDay - 1, startDayOfWeek);
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence Skip(int count)
    {
        return Slice(SequenceHelper.Skip(_count, count));
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence SkipLast(int count)
    {
        return Slice(SequenceHelper.SkipLast(_count, count));
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence Take(int count)
    {
        return Slice(SequenceHelper.Take(_count, count));
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence Take(Range range)
    {
        return Slice(SequenceHelper.Take(_count, range));
    }

    /// <inheritdoc />
    public WeeklyByWeekDaysRecurrence TakeLast(int count)
    {
        return Slice(SequenceHelper.TakeLast(_count, count));
    }

    /// <inheritdoc />
    public int CopyTo(Span<DateOnly> destination)
    {
        return SequenceHelper.CopyTo(GetEnumerator(), _count, destination);
    }

    /// <inheritdoc />
    public DateOnly[] ToArray()
    {
        return SequenceHelper.ToArray(GetEnumerator(), _count);
    }

    /// <inheritdoc />
    public List<DateOnly> ToList()
    {
        return SequenceHelper.ToList(GetEnumerator(), _count);
    }

    IRecurrence IRecurrence.Skip(int count)
    {
        return Skip(count);
    }

    IRecurrence IRecurrence.SkipLast(int count)
    {
        return SkipLast(count);
    }

    IRecurrence IRecurrence.Take(int count)
    {
        return Take(count);
    }

    IRecurrence IRecurrence.Take(Range range)
    {
        return Take(range);
    }

    IRecurrence IRecurrence.TakeLast(int count)
    {
        return TakeLast(count);
    }

    // Calculates the occurrence at a position that the caller has already validated.
    private DateOnly GetAt(int index)
    {
        return DateOnly.FromDayNumber(WeeklyRecurrenceHelper.GetEndDateNumber(
            _startDate,
            _pattern.WeekDays,
            _pattern.FirstDayOfWeek,
            _pattern.Interval,
            index + 1));
    }

    private WeeklyByWeekDaysRecurrence Slice((int Start, int Length) slice)
    {
        if (slice.Length == _count) return this;

        if (slice.Length == 0)
        {
            return new WeeklyByWeekDaysRecurrence(DateOnly.MaxValue, DateOnly.MinValue, 0, _weeklyHash, _pattern);
        }

        var last = slice.Start + slice.Length - 1;

        return new WeeklyByWeekDaysRecurrence(
            slice.Start == 0 ? _startDate : GetAt(slice.Start),
            last == _count - 1 ? _stopDate : GetAt(last),
            slice.Length,
            _weeklyHash, _pattern);
    }
}
