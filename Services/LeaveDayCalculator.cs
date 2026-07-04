namespace IK.Web.Services;

public sealed class LeaveDayCalculator
{
    public decimal CalculateRequestedDays(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new InvalidOperationException("Leave end date cannot be earlier than the start date.");
        }

        return endDate.DayNumber - startDate.DayNumber + 1;
    }
}
