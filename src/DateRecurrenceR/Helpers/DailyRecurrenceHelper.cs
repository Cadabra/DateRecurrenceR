namespace DateRecurrenceR.Helpers;

internal static class DailyRecurrenceHelper
{
    public static bool TryGetStartDate(DateOnly beginDate, DateOnly fromDate, int interval, out DateOnly startDate)
    {
        if (beginDate >= fromDate)
        {
            startDate = beginDate;
            return true;
        }

        var intervalCount = (fromDate.DayNumber - beginDate.DayNumber) / interval;
        var dateDayNumber = beginDate.DayNumber + intervalCount * interval;
        if (dateDayNumber < fromDate.DayNumber)
        {
            if (interval > DateOnly.MaxValue.DayNumber - dateDayNumber)
            {
                startDate = default;
                return false;
            }

            dateDayNumber += interval;
        }

        startDate = DateOnly.FromDayNumber(dateDayNumber);
        return true;
    }

    public static int GetCount(DateOnly startDate, DateOnly endDate, int interval)
    {
        if (endDate < startDate) return 0;

        var intervalCount = (endDate.DayNumber - startDate.DayNumber) / interval;

        return intervalCount + 1;
    }
}
