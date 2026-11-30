using DateRecurrenceR.Core;

namespace DateRecurrenceR.Docs.Models;

/// <summary>The part of a recurrence string that a token belongs to. Each role has its own color.</summary>
public enum TokenRole
{
    /// <summary>The start date, <c>yyyyMMdd</c>.</summary>
    Start,

    /// <summary>The pattern letter and its interval, such as <c>W2</c>.</summary>
    Kind,

    /// <summary>A pattern field, such as <c>D15</c> or <c>I22</c>.</summary>
    Field,

    /// <summary>The count (<c>C10</c>) or the end date (<c>U20261231</c>).</summary>
    Limit
}

/// <summary>One part of a recurrence string and what it means.</summary>
public sealed record StringToken(string Text, TokenRole Role, string Meaning);

/// <summary>A recurrence string split into its parts.</summary>
/// <param name="Canonical">The form that <c>ToString</c> writes for the same input.</param>
/// <param name="PatternString">The pattern-only part, as <c>pattern.ToString()</c> writes it.</param>
/// <param name="Pattern">The parsed pattern struct, boxed.</param>
/// <param name="DateRange">The range from the string, or <see langword="null"/> for a pattern-only string.</param>
/// <param name="Tokens">The parts, in order. Their texts joined give <paramref name="Canonical"/>.</param>
public sealed record RecurrenceStringInfo(
    string Canonical,
    string PatternString,
    object Pattern,
    DateRange? DateRange,
    IReadOnlyList<StringToken> Tokens)
{
    /// <summary>The meanings of all parts as one line.</summary>
    public string Summary => string.Join(", ", Tokens.Select(token => token.Meaning));
}
