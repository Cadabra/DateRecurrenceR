using DateRecurrenceR.Collections;
using DateRecurrenceR.Helpers;
using FluentAssertions;
using JetBrains.Annotations;

namespace DateRecurrenceR.Tests.Unit.Helpers;

[TestSubject(typeof(SequenceHelper))]
public sealed class SequenceHelperTests
{
    private const int Total = 5;

    private static readonly int[] Positions = Enumerable.Range(0, Total).ToArray();

    private static int[] Expand((int Start, int Length) slice)
    {
        return Enumerable.Range(slice.Start, slice.Length).ToArray();
    }

    [Fact]
    public void Slices_by_count_match_LINQ_for_every_count()
    {
        int[] counts = [int.MinValue, -1, 0, 1, 2, Total - 1, Total, Total + 1, int.MaxValue];

        foreach (var count in counts)
        {
            Expand(SequenceHelper.Skip(Total, count)).Should().Equal(Positions.Skip(count), $"Skip({count})");
            Expand(SequenceHelper.SkipLast(Total, count)).Should()
                .Equal(Positions.SkipLast(count), $"SkipLast({count})");
            Expand(SequenceHelper.Take(Total, count)).Should().Equal(Positions.Take(count), $"Take({count})");
            Expand(SequenceHelper.TakeLast(Total, count)).Should()
                .Equal(Positions.TakeLast(count), $"TakeLast({count})");
        }
    }

    [Fact]
    public void Slices_of_an_empty_sequence_are_empty()
    {
        SequenceHelper.Skip(0, 2).Length.Should().Be(0);
        SequenceHelper.SkipLast(0, 2).Length.Should().Be(0);
        SequenceHelper.Take(0, 2).Length.Should().Be(0);
        SequenceHelper.TakeLast(0, 2).Length.Should().Be(0);
        SequenceHelper.Take(0, 1..^1).Length.Should().Be(0);
        SequenceHelper.Take(0, ..).Length.Should().Be(0);
    }

    [Fact]
    public void Take_by_range_matches_LINQ_for_every_range()
    {
        var bounds = new List<Index>();
        for (var value = 0; value <= Total + 2; value++)
        {
            bounds.Add(new Index(value));
            bounds.Add(new Index(value, fromEnd: true));
        }

        bounds.Add(new Index(int.MaxValue));
        bounds.Add(new Index(int.MaxValue, fromEnd: true));

        foreach (var start in bounds)
        {
            foreach (var end in bounds)
            {
                var range = new Range(start, end);

                Expand(SequenceHelper.Take(Total, range)).Should().Equal(Positions.Take(range), $"Take({range})");
            }
        }
    }

    [Fact]
    public void GetOffset_resolves_positions_from_the_start_and_from_the_end()
    {
        SequenceHelper.GetOffset(Total, new Index(0)).Should().Be(0);
        SequenceHelper.GetOffset(Total, new Index(4)).Should().Be(4);
        SequenceHelper.GetOffset(Total, ^1).Should().Be(4);
        SequenceHelper.GetOffset(Total, ^5).Should().Be(0);
    }

    [Fact]
    public void GetOffset_outside_the_sequence_throws()
    {
        FluentActions.Invoking(() => SequenceHelper.GetOffset(Total, new Index(5)))
            .Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        FluentActions.Invoking(() => SequenceHelper.GetOffset(Total, ^0))
            .Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => SequenceHelper.GetOffset(Total, ^6))
            .Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => SequenceHelper.GetOffset(Total, new Index(int.MaxValue, fromEnd: true)))
            .Should().Throw<ArgumentOutOfRangeException>();
        FluentActions.Invoking(() => SequenceHelper.GetOffset(0, new Index(0)))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    private static DailyEnumerator ThreeDays()
    {
        return new DailyEnumerator(new DateOnly(2026, 1, 1), 3, 1);
    }

    private static readonly DateOnly[] ThreeDates =
    [
        new(2026, 1, 1),
        new(2026, 1, 2),
        new(2026, 1, 3)
    ];

    [Fact]
    public void CopyTo_writes_all_dates_and_returns_their_number()
    {
        var destination = new DateOnly[5];

        SequenceHelper.CopyTo(ThreeDays(), 3, destination).Should().Be(3);

        destination.Take(3).Should().Equal(ThreeDates);
        destination.Skip(3).Should().OnlyContain(date => date == default);
    }

    [Fact]
    public void CopyTo_never_writes_more_than_the_count()
    {
        var destination = new DateOnly[5];

        SequenceHelper.CopyTo(ThreeDays(), 2, destination).Should().Be(2);

        destination.Take(2).Should().Equal(ThreeDates.Take(2));
        destination.Skip(2).Should().OnlyContain(date => date == default);
    }

    [Fact]
    public void CopyTo_into_a_short_destination_throws_and_writes_nothing()
    {
        var destination = new DateOnly[2];

        FluentActions.Invoking(() => SequenceHelper.CopyTo(ThreeDays(), 3, destination))
            .Should().Throw<ArgumentException>().WithParameterName("destination");

        destination.Should().OnlyContain(date => date == default);
    }

    [Fact]
    public void ToArray_returns_an_array_of_exactly_the_count()
    {
        SequenceHelper.ToArray(ThreeDays(), 3).Should().Equal(ThreeDates);
    }

    [Fact]
    public void ToArray_of_an_empty_sequence_does_not_allocate_a_new_array()
    {
        SequenceHelper.ToArray(DailyEnumerator.Empty, 0).Should().BeSameAs(Array.Empty<DateOnly>());
    }

    [Fact]
    public void ToList_returns_a_list_sized_to_the_count()
    {
        var list = SequenceHelper.ToList(ThreeDays(), 3);

        list.Should().Equal(ThreeDates);
        list.Capacity.Should().Be(3);
    }

    [Fact]
    public void ToList_of_an_empty_sequence_is_empty()
    {
        SequenceHelper.ToList(DailyEnumerator.Empty, 0).Should().BeEmpty();
    }

    [Fact]
    public void ThrowNoElements_throws_InvalidOperationException()
    {
        FluentActions.Invoking(SequenceHelper.ThrowNoElements).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ThrowIndexOutOfRange_throws_ArgumentOutOfRangeException_for_the_index_parameter()
    {
        FluentActions.Invoking(SequenceHelper.ThrowIndexOutOfRange)
            .Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
    }
}
