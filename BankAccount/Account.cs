namespace BankAccount
{
    public class Account
    {
        public string Customer { get; private set; }
        public double Balance { get; private set; }

        public Account(string customer, double balance)
        {
            Customer = customer;
            Balance = balance;
        }

        public void Credit(double amount)
        {
            if (amount < 0)
            {
                throw new System.ArgumentOutOfRangeException("amount");
            }

            Balance += amount;
        }
    }
}