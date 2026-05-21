using System;

namespace PersonalWallet.Models
{
    public class TransactionDetails
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Notes { get; set; }
    }
}