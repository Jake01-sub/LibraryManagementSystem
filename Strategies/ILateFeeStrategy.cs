namespace LibraryManagementSystem.Strategies
{
    public interface ILateFeeStrategy
    {
        decimal CalculateFee(int daysLate);
    }
}