namespace DateRecurrenceR.Recurrences;

/// <summary>
/// Defines the base contract for a date recurrence pattern.
/// </summary>
public interface IRecurrence
{
    // Bounds and size

    /// <summary>Gets the first date of the recurrence.</summary>
    DateOnly StartDate { get; }

    /// <summary>Gets the last date of the recurrence.</summary>
    DateOnly StopDate { get; }

    /// <summary>Gets the total count of occurrences in the recurrence.</summary>
    int Count { get; }

    /// <summary>Determines whether the recurrence has at least one occurrence.</summary>
    /// <returns><see langword="true"/> if the recurrence is not empty; otherwise, <see langword="false"/>.</returns>
    bool Any();

    // Single occurrences

    /// <summary>Returns the first occurrence of the recurrence.</summary>
    /// <exception cref="InvalidOperationException">The recurrence is empty.</exception>
    DateOnly First();

    /// <summary>Tries to get the first occurrence of the recurrence.</summary>
    /// <param name="result">When this method returns <see langword="true"/>, contains the first occurrence.</param>
    /// <returns><see langword="true"/> if the recurrence is not empty; otherwise, <see langword="false"/>.</returns>
    bool TryGetFirst(out DateOnly result);

    /// <summary>Returns the last occurrence of the recurrence.</summary>
    /// <exception cref="InvalidOperationException">The recurrence is empty.</exception>
    DateOnly Last();

    /// <summary>Tries to get the last occurrence of the recurrence.</summary>
    /// <param name="result">When this method returns <see langword="true"/>, contains the last occurrence.</param>
    /// <returns><see langword="true"/> if the recurrence is not empty; otherwise, <see langword="false"/>.</returns>
    bool TryGetLast(out DateOnly result);

    /// <summary>Returns the occurrence at the specified position. The date is calculated, not enumerated.</summary>
    /// <param name="index">The zero-based position of the occurrence.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="index"/> is negative, or not less than <see cref="Count"/>.
    /// </exception>
    DateOnly ElementAt(int index);

    /// <summary>Returns the occurrence at the specified position. The date is calculated, not enumerated.</summary>
    /// <param name="index">The position of the occurrence, from the start or from the end.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the recurrence.</exception>
    DateOnly ElementAt(Index index);

    // Lookup by date

    /// <summary>Determines whether the specified date falls within the recurrence.</summary>
    /// <param name="dateToCheck">The date to check.</param>
    /// <returns><see langword="true"/> if the date is part of the recurrence; otherwise, <see langword="false"/>.</returns>
    bool Contains(DateOnly dateToCheck);

    /// <summary>Returns the zero-based position of the specified date. The position is calculated, not searched.</summary>
    /// <param name="dateToFind">The date to locate.</param>
    /// <returns>The position of the date, or -1 if the date is not an occurrence of the recurrence.</returns>
    int IndexOf(DateOnly dateToFind);

    // Smaller recurrences

    /// <summary>Returns a sub-range of the recurrence limited to the specified count from the start.</summary>
    /// <param name="takeCount">The maximum number of occurrences.</param>
    IRecurrence GetSubRange(int takeCount);

    /// <summary>Returns a sub-range of the recurrence starting from the specified date, limited to the specified count.</summary>
    /// <param name="fromDate">The date from which to start the sub-range.</param>
    /// <param name="takeCount">The maximum number of occurrences.</param>
    IRecurrence GetSubRange(DateOnly fromDate, int takeCount);

    /// <summary>Returns a sub-range of the recurrence within the specified date bounds.</summary>
    /// <param name="fromDate">The start date of the sub-range.</param>
    /// <param name="toDate">The end date of the sub-range.</param>
    IRecurrence GetSubRange(DateOnly fromDate, DateOnly toDate);

    /// <summary>Returns the first occurrences of the recurrence.</summary>
    /// <param name="count">The maximum number of occurrences to take from the start.</param>
    IRecurrence Take(int count);

    /// <summary>Returns the occurrences within the specified range of positions.</summary>
    /// <param name="range">The range of positions; bounds outside the recurrence are clamped.</param>
    IRecurrence Take(Range range);

    /// <summary>Returns the last occurrences of the recurrence.</summary>
    /// <param name="count">The maximum number of occurrences to take from the end.</param>
    IRecurrence TakeLast(int count);

    /// <summary>Returns the recurrence without its first occurrences.</summary>
    /// <param name="count">The number of occurrences to skip from the start.</param>
    IRecurrence Skip(int count);

    /// <summary>Returns the recurrence without its last occurrences.</summary>
    /// <param name="count">The number of occurrences to skip from the end.</param>
    IRecurrence SkipLast(int count);

    // All occurrences

    /// <summary>Returns an enumerator that iterates through the recurrence dates.</summary>
    IEnumerator<DateOnly> GetEnumerator();

    /// <summary>Writes all occurrences to the destination without allocating.</summary>
    /// <param name="destination">The span to write to. It must hold at least <see cref="Count"/> dates.</param>
    /// <returns>The number of dates written.</returns>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Count"/>.</exception>
    int CopyTo(Span<DateOnly> destination);

    /// <summary>Creates an array of exactly <see cref="Count"/> dates with all occurrences.</summary>
    DateOnly[] ToArray();

    /// <summary>Creates a list with all occurrences, sized once to <see cref="Count"/>.</summary>
    List<DateOnly> ToList();
}
