namespace LibraryManagementSystem.Strategies
{
    public class StudentFeeStrategy : ILateFeeStrategy
    {
        public decimal CalculateFee(int daysLate)
        {
            return daysLate * 2.00m;
        }
    }
}