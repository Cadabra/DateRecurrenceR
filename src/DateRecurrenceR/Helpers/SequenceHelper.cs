using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace DateRecurrenceR.Helpers;

/// <summary>
/// Shared arithmetic for the sequence methods of the recurrence types
/// (<c>Skip</c>, <c>Take</c>, <c>ElementAt</c>, <c>ToArray</c>, ...).
/// A slice is a pair of the zero-based index of its first occurrence and its length;
/// a length of zero means an empty slice.
/// </summary>
internal static class SequenceHelper
{
    public static (int Start, int Length) Skip(int total, int count)
    {
        if (count <= 0) return (0, total);
        if (count >= total) return (0, 0);

        return (count, total - count);
    }

    public static (int Start, int Length) SkipLast(int total, int count)
    {
        if (count <= 0) return (0, total);
        if (count >= total) return (0, 0);

        return (0, total - count);
    }

    public static (int Start, int Length) Take(int total, int count)
    {
        if (count <= 0) return (0, 0);

        return (0, Math.Min(count, total));
    }

    public static (int Start, int Length) TakeLast(int total, int count)
    {
        if (count <= 0) return (0, 0);
        if (count >= total) return (0, total);

        return (total - count, count);
    }

    public static (int Start, int Length) Take(int total, Range range)
    {
        var start = range.Start.IsFromEnd
            ? Math.Max(total - range.Start.Value, 0)
            : Math.Min(range.Start.Value, total);
        var end = range.End.IsFromEnd
            ? Math.Max(total - range.End.Value, 0)
            : Math.Min(range.End.Value, total);

        return end > start ? (start, end - start) : (0, 0);
    }

    /// <summary>Converts an <see cref="Index"/> to a zero-based offset, validating it against the total.</summary>
    public static int GetOffset(int total, Index index)
    {
        var offset = index.IsFromEnd ? total - index.Value : index.Value;
        if ((uint)offset >= (uint)total) ThrowIndexOutOfRange();

        return offset;
    }

    public static int CopyTo<TEnum>(TEnum enumerator, int count, Span<DateOnly> destination)
        where TEnum : struct, IEnumerator<DateOnly>
    {
        if (destination.Length < count)
        {
            throw new ArgumentException("The destination is too short to hold all occurrences.",
                nameof(destination));
        }

        var written = 0;
        while (written < count && enumerator.MoveNext())
        {
            destination[written++] = enumerator.Current;
        }

        return written;
    }

    public static DateOnly[] ToArray<TEnum>(TEnum enumerator, int count)
        where TEnum : struct, IEnumerator<DateOnly>
    {
        if (count == 0) return [];

        var array = new DateOnly[count];
        CopyTo(enumerator, count, array);

        return array;
    }

    public static List<DateOnly> ToList<TEnum>(TEnum enumerator, int count)
        where TEnum : struct, IEnumerator<DateOnly>
    {
        var list = new List<DateOnly>(count);
        if (count == 0) return list;

        // Sizes the list once and writes straight into its backing array.
        CollectionsMarshal.SetCount(list, count);
        CopyTo(enumerator, count, CollectionsMarshal.AsSpan(list));

        return list;
    }

    [DoesNotReturn]
    public static void ThrowNoElements()
    {
        throw new InvalidOperationException("The recurrence contains no occurrences.");
    }

    [DoesNotReturn]
    public static void ThrowIndexOutOfRange()
    {
        // ReSharper disable once NotResolvedInText
#pragma warning disable CA2208 // the helper throws on behalf of the public method that owns the parameter
        throw new ArgumentOutOfRangeException("index",
            "The index must be non-negative and less than the number of occurrences.");
#pragma warning restore CA2208
    }
}
