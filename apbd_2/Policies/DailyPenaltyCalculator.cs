namespace apbd_2.Policies;

public class DailyPenaltyCalculator : IPenaltyCalculator
{
    private const decimal RatePerDay = 10m;

    public decimal Calculate(DateTime dueAt, DateTime returnedAt)
    {
        if (returnedAt > dueAt)
        {
            var delay = returnedAt - dueAt;
            return delay.Days * RatePerDay;
        }

        return 0;
    }
}
