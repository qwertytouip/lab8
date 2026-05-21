using System;

namespace PersonalWallet.Models
{
    public class Account : IStoredEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public decimal Balance { get; set; }

        public virtual void Withdraw(decimal amount)
        {
            if (Balance < amount)
            {
                throw new InvalidOperationException("Недостатньо коштів на рахунку.");
            }
            Balance -= amount;
        }
    }
}