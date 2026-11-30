# DateRecurrenceR 2.0.0

These release notes tell you what is new in this version, what changed after version 1.3.0, and how to upgrade.

## Install the package

To install this version, run this command in the folder of your project:

```shell
dotnet add package DateRecurrenceR --version 2.0.0
```

## Supported frameworks

| Framework | 1.3.0 | 2.0.0 |
|-----------|-------|-------|
| .NET 6    | Yes   | No    |
| .NET 7    | Yes   | No    |
| .NET 8    | Yes   | Yes   |
| .NET 9    | Yes   | Yes   |
| .NET 10   | Yes   | Yes   |
| .NET 11   | No    | Yes   |

The assembly is marked as compatible with Native AOT.

## New features

### Recurrence objects

A recurrence object contains a full series of dates. It has a pattern and a date range.

The library has one recurrence struct for each pattern kind. Each struct implements the `IRecurrence` interface.

| Recurrence struct               | Pattern struct               | Example of a series                      |
|---------------------------------|------------------------------|------------------------------------------|
| `DailyRecurrence`               | `DailyPattern`               | Each second day                          |
| `WeeklyByWeekDaysRecurrence`    | `WeeklyByWeekDaysPattern`    | Monday and Friday of each second week    |
| `MonthlyByDayOfMonthRecurrence` | `MonthlyByDayOfMonthPattern` | Day 15 of each month                     |
| `MonthlyByDayOfWeekRecurrence`  | `MonthlyByDayOfWeekPattern`  | The second Tuesday of each month         |
| `YearlyByDayOfMonthRecurrence`  | `YearlyByDayOfMonthPattern`  | March 10 of each year                    |
| `YearlyByDayOfWeekRecurrence`   | `YearlyByDayOfWeekPattern`   | The second Tuesday of March of each year |
| `YearlyByDayOfYearRecurrence`   | `YearlyByDayOfYearPattern`   | Day 100 of each year                     |

To create a recurrence, call the `New` method of the struct with a `DateRange` and a pattern.
A `DateRange` contains a start date. It can also contain an end date or a count of occurrences.

```csharp
using DateRecurrenceR.Core;
using DateRecurrenceR.Recurrences;

var pattern = new WeeklyByWeekDaysPattern(
    new Interval(2),
    new WeekDays(DayOfWeek.Monday, DayOfWeek.Friday),
    firstDayOfWeek: DayOfWeek.Monday);

var recurrence = WeeklyByWeekDaysRecurrence.New(
    new DateRange(new DateOnly(2026, 1, 1), count: 10),
    pattern);

recurrence.StartDate;                           // 2026-01-02
recurrence.StopDate;                            // 2026-03-09
recurrence.Count;                               // 10
recurrence.Contains(new DateOnly(2026, 1, 30)); // true
recurrence.ElementAt(^1);                       // 2026-03-09

var page = recurrence.Skip(2).Take(3);          // 2026-01-16, 2026-01-26, 2026-01-30
```

The `IRecurrence` interface has these members:

| Group               | Members                                                             |
|---------------------|---------------------------------------------------------------------|
| Limits and size     | `StartDate`, `StopDate`, `Count`, `Any()`                           |
| One occurrence      | `First()`, `Last()`, `TryGetFirst()`, `TryGetLast()`, `ElementAt()` |
| Search by date      | `Contains()`, `IndexOf()`                                           |
| Smaller recurrences | `GetSubRange()`, `Take()`, `TakeLast()`, `Skip()`, `SkipLast()`     |
| All occurrences     | `GetEnumerator()`, `CopyTo()`, `ToArray()`, `ToList()`              |

The library calculates each result from the pattern.
Only the members in the "All occurrences" group enumerate the dates.

On a recurrence struct, the members in the "Smaller recurrences" group return a recurrence of the same type.
Thus you can use these members one after the other.

### Compact string format

Each pattern has a short string form that does not depend on the culture.
You can keep this string in a database column, a URL, or a message.

| String                     | Meaning                                                              |
|----------------------------|----------------------------------------------------------------------|
| `D2`                       | Each second day                                                      |
| `W2D15S1`                  | Monday and Friday of each second week. The week starts on Monday.    |
| `20260101D2C10`            | Each second day from 2026-01-01, 10 occurrences                      |
| `20260101W2D15S1U20261231` | Monday and Friday of each second week from 2026-01-01 to 2026-12-31  |

A pattern string contains only the pattern.
A full recurrence string also contains the start date and an optional limit.

| Member                                                     | Function                                         |
|------------------------------------------------------------|--------------------------------------------------|
| `ToString()` of a pattern                                  | Gives the pattern string.                        |
| `ToString(DateRange)` of a pattern                         | Gives the full recurrence string.                |
| `Parse()` and `TryParse()` of a pattern                    | Make a pattern from a pattern string.            |
| `Recurrence.FromString()` and `Recurrence.TryFromString()` | Make an `IRecurrence` from a string.             |

The `README.md` file gives the full format.

### Struct enumerators

These methods now return struct enumerators:

- `Recurrence.Daily`
- `Recurrence.Weekly`
- `Recurrence.Monthly`
- `Recurrence.Yearly`

If you keep the enumerator in a `var` variable, enumeration does not allocate memory.
The "Breaking changes" section gives the effect on your code.

### Other additions

- `WeekDays` implements `IEquatable<WeekDays>` and has the `==` and `!=` operators.
- `WeekDays` has these new members: `ToFlag()`, `CountOfSelected`, `GetCountOfSelected()` and `TryGet()`.
- `WeekDaysArray` has these new members: `Length` and `GetCountOfSelected()`.

## Breaking changes

### Removed frameworks

The package does not contain builds for .NET 6 and .NET 7.
Your project must target .NET 8 or later.

### `Recurrence` is a static class

In version 1.3.0, `Recurrence` was a struct. Now it is a static class.
Code that creates an instance of `Recurrence` does not compile.

### New return types

| Method               | 1.3.0                   | 2.0.0                   |
|----------------------|-------------------------|-------------------------|
| `Recurrence.Daily`   | `IEnumerator<DateOnly>` | `DailyEnumerator`       |
| `Recurrence.Weekly`  | `IEnumerator<DateOnly>` | `WeeklyEnumerator`      |
| `Recurrence.Monthly` | `IEnumerator<DateOnly>` | `MonthlyEnumerator`     |
| `Recurrence.Yearly`  | `IEnumerator<DateOnly>` | `YearlyEnumerator`      |
| `Recurrence.Union`   | `IEnumerator<DateOnly>` | `IEnumerator<DateOnly>` |

The new enumerator types are structs in the `DateRecurrenceR.Collections` namespace.
Each type implements `IEnumerator<DateOnly>`. The parameters of the methods did not change.

This change has three effects:

- You must compile your code again. An assembly that you compiled with version 1.3.0 cannot find the methods.
- A `var` variable now contains a struct. If you pass the variable to a method, the method gets a copy.
- A conditional expression with two different enumerator types does not compile if a `var` variable gets the result.

In this example, the `Advance` method calls `MoveNext()` two times on its parameter:

```csharp
var enumerator = Recurrence.Daily(new DateOnly(2026, 1, 1), 5, new Interval(1));

Advance(enumerator);
enumerator.MoveNext();

// 1.3.0: enumerator.Current is 2026-01-03
// 2.0.0: enumerator.Current is 2026-01-01
```

### Default values of the value types

This change applies to `Interval`, `DayOfMonth`, `DayOfYear` and `MonthOfYear`.
In version 1.3.0, the default value of these types was 0, which is not a valid value.
Now the default value is 1, which is equal to `MinValue`.

### Different results

Some inputs give different dates because of the bug fixes. The "Bug fixes" section shows these inputs.

## Bug fixes

The table shows the behavior of the `Recurrence` methods in the two versions.

| Input | 1.3.0 | 2.0.0 |
|-------|-------|-------|
| Weekly, monthly or yearly, and `fromDate` is before `beginDate` | The first date was sometimes before `beginDate`. In other cases, the series started one interval too late. | The series starts at the first occurrence on or after `beginDate`. |
| Monthly or yearly by day of the week, with `fromDate` | The first date was sometimes before `fromDate`. | The first date is on or after `fromDate`. |
| Yearly by day of the month, and `fromDate` is the date of an occurrence after February in a leap year | The series did not include that occurrence. | The series includes that occurrence. |
| Weekly with no selected days | The enumerator gave the same date at each step. With an end date, the enumerator did not stop. | The enumerator is empty. |
| Weekly with a very large interval, for example 400,000,000 | An `ArgumentOutOfRangeException` occurred. | The enumerator gives the dates that are in the calendar. |
| Daily with an interval of `int.MaxValue`, and `fromDate` is after `beginDate` | An `ArgumentOutOfRangeException` occurred. | The enumerator is empty. |

## Upgrade from version 1.3.0

This procedure changes a project from version 1.3.0 to version 2.0.0.

1. Make sure that your project targets .NET 8 or later.
2. Run `dotnet add package DateRecurrenceR --version 2.0.0`.
3. Build your project.
4. If the compiler reports error CS0712 or CS0723, remove the code that creates an instance of `Recurrence`.
5. If the compiler reports error CS0173, declare the result of the conditional expression as `IEnumerator<DateOnly>`.
6. If you pass a `var` enumerator to a method, declare the variable as `IEnumerator<DateOnly>`.
   The enumerator then behaves as in version 1.3.0.
7. In the "Bug fixes" table, find the inputs that your code uses.
8. For each of these inputs, make sure that your code is correct with the new result.
9. Run your tests. When all tests pass, the upgrade is complete.

**Full Changelog**: https://github.com/Cadabra/DateRecurrenceR/compare/1.3.0...2.0.0
