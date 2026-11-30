using DateRecurrenceR.Core;

namespace DateRecurrenceR.Docs.Models;

public enum PatternType { Daily, Weekly, Monthly, Yearly }
public enum MonthlySubMode { ByDayOfMonth, ByDayOfWeek }

public class UnionPatternSlot
{
    // Weekly: the selected days. Index 0 is Sunday, as in DayOfWeek.
    private WeekDaysArray _days;

    public UnionPatternSlot()
    {
        _days[(int)DayOfWeek.Monday] = true;
    }

    public PatternType PatternType { get; set; } = PatternType.Daily;

    // Common
    public DateOnly BeginDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddYears(1));
    public int Interval { get; set; } = 1;

    // Weekly
    public WeekDays WeekDays => new(_days);
    public DayOfWeek FirstDayOfWeek { get; set; } = DayOfWeek.Monday;

    public bool IsSelected(DayOfWeek day) => _days[(int)day];

    public void SetSelected(DayOfWeek day, bool selected) => _days[(int)day] = selected;

    // Monthly
    public MonthlySubMode MonthlySubMode { get; set; } = MonthlySubMode.ByDayOfMonth;
    public int DayOfMonth { get; set; } = 1;
    public DayOfWeek DayOfWeek { get; set; } = DayOfWeek.Monday;
    public IndexOfDay IndexOfDay { get; set; } = IndexOfDay.First;

    // Yearly
    public int MonthOfYear { get; set; } = 1;
}
