using System;

namespace PersonalWallet.Models
{
    public class CreditAccount : Account
    {
        public decimal CreditLimit { get; set; }

        public override void Withdraw(decimal amount)
        {
            if (Balance + CreditLimit < amount)
            {
                throw new InvalidOperationException("Перевищено кредитний ліміт!");
            }
            Balance -= amount;
        }
    }
}