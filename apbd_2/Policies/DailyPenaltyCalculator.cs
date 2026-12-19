namespace apbd_2.Policies;

public class DailyPenaltyCalculator : IPenaltyCalculator
{
    private const decimal RatePerDay = 10m;

    public decimal Calculate(DateTime dueAt, DateTime returnedAt)
    {
        throw new NotImplementedException();
    }
}
