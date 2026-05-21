using System;

namespace PersonalWallet.Models
{
    public interface IStoredEntity
    {
        Guid Id { get; set; }
    }
}