using LibraryManagementSystem.Strategies;

namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set; }

        private ILateFeeStrategy _lateFeeStrategy;

        public Member(string name, ILateFeeStrategy lateFeeStrategy)
        {
            Name = name;
            _lateFeeStrategy = lateFeeStrategy;
        }

        public void SetLateFeeStrategy(ILateFeeStrategy newStrategy)
        {
            _lateFeeStrategy = newStrategy;
        }

        public decimal CalculateFee(int days)
        {
            if (_lateFeeStrategy == null)
            {
                return 0m;
            }

            return _lateFeeStrategy.CalculateFee(days);
        }
    }
}