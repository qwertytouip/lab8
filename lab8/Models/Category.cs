using System;

namespace PersonalWallet.Models
{
    public class Category : IStoredEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public TransactionType Type { get; set; }
    }
}