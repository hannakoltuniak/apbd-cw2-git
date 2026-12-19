namespace apbd_2.Policies;

public interface IPenaltyCalculator
{
    decimal Calculate(DateTime dueAt, DateTime returnedAt);
}
