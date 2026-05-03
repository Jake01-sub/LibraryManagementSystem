namespace LibraryManagementSystem.Strategies
{
    public class FacultyFeeStrategy : ILateFeeStrategy
    {
        public decimal CalculateFee(int daysLate)
        {
            return daysLate * 0.50m;
        }
    }
}