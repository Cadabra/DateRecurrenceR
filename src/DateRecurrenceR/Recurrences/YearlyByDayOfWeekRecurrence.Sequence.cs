using DateRecurrenceR.Helpers;

namespace DateRecurrenceR.Recurrences;

public readonly partial struct YearlyByDayOfWeekRecurrence
{
    // Trusted constructor: the caller has already calculated the bounds and the count,
    // so nothing is validated or recalculated here.
    private YearlyByDayOfWeekRecurrence(DateOnly startDate, DateOnly stopDate, int count, YearlyByDayOfWeekPattern pattern)
    {
        _pattern = pattern;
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

        return (dateToFind.Year - _startDate.Year) / _pattern.Interval;
    }

    /// <inheritdoc />
    public YearlyByDayOfWeekRecurrence Skip(int count)
    {
        return Slice(SequenceHelper.Skip(_count, count));
    }

    /// <inheritdoc />
    public YearlyByDayOfWeekRecurrence SkipLast(int count)
    {
        return Slice(SequenceHelper.SkipLast(_count, count));
    }

    /// <inheritdoc />
    public YearlyByDayOfWeekRecurrence Take(int count)
    {
        return Slice(SequenceHelper.Take(_count, count));
    }

    /// <inheritdoc />
    public YearlyByDayOfWeekRecurrence Take(Range range)
    {
        return Slice(SequenceHelper.Take(_count, range));
    }

    /// <inheritdoc />
    public YearlyByDayOfWeekRecurrence TakeLast(int count)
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
        return DateOnlyHelper.GetDateByDayOfMonth(
            _startDate.Year + index * _pattern.Interval,
            _pattern.MonthOfYear,
            _pattern.DayOfWeek,
            _pattern.IndexOfDay);
    }

    private YearlyByDayOfWeekRecurrence Slice((int Start, int Length) slice)
    {
        if (slice.Length == _count) return this;

        if (slice.Length == 0)
        {
            return new YearlyByDayOfWeekRecurrence(DateOnly.MaxValue, DateOnly.MinValue, 0, _pattern);
        }

        var last = slice.Start + slice.Length - 1;

        return new YearlyByDayOfWeekRecurrence(
            slice.Start == 0 ? _startDate : GetAt(slice.Start),
            last == _count - 1 ? _stopDate : GetAt(last),
            slice.Length,
            _pattern);
    }
}
