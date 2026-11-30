using DateRecurrenceR.Recurrences;

namespace DateRecurrenceR.Docs.Models;

/// <summary>
/// The outcome of one "generate" click. It keeps the recurrence objects instead of a list of
/// dates: the count, any page of dates and the calendar highlights are calculated on demand.
/// </summary>
public sealed class RecurrenceResult
{
    // Single pattern: the whole series.
    private readonly IRecurrence? _recurrence;

    // Union: one recurrence per pattern slot, and the merged dates that are listed.
    private readonly IReadOnlyList<IRecurrence>? _sources;
    private readonly List<DateOnly> _unionDates = [];

    private RecurrenceResult(IRecurrence recurrence)
    {
        _recurrence = recurrence;
        TotalCount = recurrence.Count;
    }

    private RecurrenceResult(IReadOnlyList<IRecurrence> sources, List<DateOnly> listedDates, int totalCount)
    {
        _sources = sources;
        _unionDates = listedDates;
        TotalCount = totalCount;
    }

    /// <summary>The number of dates in the series.</summary>
    public int TotalCount { get; }

    /// <summary>The number of dates the date list can page through.</summary>
    public int ListedCount => _recurrence?.Count ?? _unionDates.Count;

    /// <summary><see langword="true"/> when the date list does not show the whole series.</summary>
    public bool IsTruncated => ListedCount < TotalCount;

    /// <summary><see langword="true"/> for a union, where each date knows the patterns that produced it.</summary>
    public bool HasSources => _sources is not null;

    public string CSharpSnippet { get; private init; } = string.Empty;

    /// <summary>The same example expressed with the pattern / <c>IRecurrence</c> object API.</summary>
    public string PatternSnippet { get; private init; } = string.Empty;

    /// <summary>The same example restored from the compact string with <c>Recurrence.FromString</c>.</summary>
    public string StringSnippet { get; private init; } = string.Empty;

    /// <summary>
    /// The full recurrence strings, such as <c>20260101D2C10</c>: one for a single pattern,
    /// and one per pattern slot for a union.
    /// </summary>
    public IReadOnlyList<string> RecurrenceStrings { get; private init; } = [];

    /// <summary>
    /// <see langword="true"/> when the dates are a sub-range of the series.
    /// The recurrence string always describes the whole series.
    /// </summary>
    public bool IsSubRange { get; private init; }

    /// <summary>The first date of the series, or <see langword="null"/> when the series is empty.</summary>
    public DateOnly? FirstDate
    {
        get
        {
            if (_recurrence is not null)
                return _recurrence.TryGetFirst(out var first) ? first : null;

            return _unionDates.Count > 0 ? _unionDates[0] : null;
        }
    }

    public static RecurrenceResult ForRecurrence(
        IRecurrence recurrence, string snippet, string patternSnippet, string stringSnippet,
        string recurrenceString, bool isSubRange)
    {
        return new RecurrenceResult(recurrence)
        {
            CSharpSnippet = snippet,
            PatternSnippet = patternSnippet,
            StringSnippet = stringSnippet,
            RecurrenceStrings = [recurrenceString],
            IsSubRange = isSubRange
        };
    }

    public static RecurrenceResult ForUnion(
        IReadOnlyList<IRecurrence> sources, List<DateOnly> listedDates, int totalCount,
        string snippet, string patternSnippet, string stringSnippet, IReadOnlyList<string> recurrenceStrings)
    {
        return new RecurrenceResult(sources, listedDates, totalCount)
        {
            CSharpSnippet = snippet,
            PatternSnippet = patternSnippet,
            StringSnippet = stringSnippet,
            RecurrenceStrings = recurrenceStrings
        };
    }

    /// <summary>
    /// Returns a copy of this result that reads its dates from <paramref name="recurrence"/>.
    /// The snippets and the recurrence string are kept; <paramref name="stringSnippet"/> replaces
    /// the string snippet when it is given.
    /// </summary>
    public RecurrenceResult WithRecurrence(IRecurrence recurrence, string? stringSnippet = null)
    {
        return new RecurrenceResult(recurrence)
        {
            CSharpSnippet = CSharpSnippet,
            PatternSnippet = PatternSnippet,
            StringSnippet = stringSnippet ?? StringSnippet,
            RecurrenceStrings = RecurrenceStrings,
            IsSubRange = IsSubRange
        };
    }

    /// <summary>Returns one page of dates. For a single pattern the page is calculated, not enumerated from the start.</summary>
    public IReadOnlyList<DateOnly> GetPage(int startIndex, int pageSize)
    {
        if (_recurrence is not null)
            return _recurrence.Skip(startIndex).Take(pageSize).ToArray();

        if (startIndex >= _unionDates.Count) return [];

        return _unionDates.GetRange(startIndex, Math.Min(pageSize, _unionDates.Count - startIndex));
    }

    /// <summary>Determines whether the date is an occurrence of the series.</summary>
    public bool Contains(DateOnly date)
    {
        if (_recurrence is not null) return _recurrence.Contains(date);

        foreach (var source in _sources!)
        {
            if (source.Contains(date)) return true;
        }

        return false;
    }

    /// <summary>Union only: the 0-based indices of the pattern slots that produce the date.</summary>
    public IReadOnlyList<int> GetSources(DateOnly date)
    {
        if (_sources is null) return [];

        var result = new List<int>(_sources.Count);
        for (var i = 0; i < _sources.Count; i++)
        {
            if (_sources[i].Contains(date)) result.Add(i);
        }

        return result;
    }
}
