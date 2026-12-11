namespace Kanri.Application.Common;

/// <summary>Prova do CI (KNR-003): código sem teste para reprovar o gate do diff.</summary>
public static class DueDateCalculator
{
    public static DateOnly Calculate(DateOnly start, int businessDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(businessDays);

        var date = start;
        var remaining = businessDays;

        while (remaining > 0)
        {
            date = date.AddDays(1);

            if (IsBusinessDay(date))
                remaining--;
        }

        return date;
    }

    public static int CountBusinessDays(DateOnly from, DateOnly to)
    {
        if (to < from)
            return -CountBusinessDays(to, from);

        var count = 0;
        for (var date = from.AddDays(1); date <= to; date = date.AddDays(1))
        {
            if (IsBusinessDay(date))
                count++;
        }

        return count;
    }

    public static bool IsBusinessDay(DateOnly date) =>
        date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
}
