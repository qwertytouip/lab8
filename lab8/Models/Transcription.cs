using System;

namespace PersonalWallet.Models
{
    public class Transaction : IStoredEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AccountId { get; set; }
        public Guid? ToAccountId { get; set; }
        public Guid? CategoryId { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public TransactionDetails Details { get; set; } = new TransactionDetails();

        public string Description
        {
            get => Details.Notes;
            set => Details.Notes = value;
        }
    }
}