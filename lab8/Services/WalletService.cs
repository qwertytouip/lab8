using System;
using System.Collections.Generic;
using System.Linq;
using PersonalWallet.Models;

namespace PersonalWallet.Services
{
    public class WalletService
    {
        private readonly List<Category> _categories = new List<Category>();
        private readonly List<Account> _accounts = new List<Account>();
        private readonly List<Transaction> _transactions = new List<Transaction>();

        public void AddCategory(string name, TransactionType type) => _categories.Add(new Category { Name = name, Type = type });

        public void RemoveCategory(Guid id) => _categories.RemoveAll(c => c.Id == id);

        public void UpdateCategory(Guid id, string newName)
        {
            var cat = _categories.FirstOrDefault(c => c.Id == id);
            if (cat != null) cat.Name = newName;
        }

        public IEnumerable<Category> GetCategories() => _categories;

        public void AddAccount(string name, decimal initialBalance = 0) => _accounts.Add(new Account { Name = name, Balance = initialBalance });

        public void AddCreditAccount(string name, decimal initialBalance, decimal creditLimit) =>
            _accounts.Add(new CreditAccount { Name = name, Balance = initialBalance, CreditLimit = creditLimit });

        public void RemoveAccount(Guid id) => _accounts.RemoveAll(a => a.Id == id);

        public void UpdateAccount(Guid id, string newName)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == id);
            if (acc != null) acc.Name = newName;
        }

        public IEnumerable<Account> GetAccounts() => _accounts;

        public void AddTransaction(Guid accountId, Guid categoryId, decimal amount, TransactionType type, string description, DateTime date)
        {
            var account = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (account == null) throw new ArgumentException("Рахунок не знайдено");

            if (type == TransactionType.Income)
            {
                account.Balance += amount;
            }
            else if (type == TransactionType.Expense)
            {
                account.Withdraw(amount);
            }

            _transactions.Add(new Transaction
            {
                AccountId = accountId,
                CategoryId = categoryId,
                Amount = amount,
                Type = type,
                Description = description,
                Date = date
            });
        }

        public void TransferFunds(Guid fromAccountId, Guid toAccountId, decimal amount, DateTime date)
        {
            var fromAcc = _accounts.FirstOrDefault(a => a.Id == fromAccountId);
            var toAcc = _accounts.FirstOrDefault(a => a.Id == toAccountId);

            if (fromAcc == null || toAcc == null) throw new ArgumentException("Рахунок не знайдено");

            fromAcc.Withdraw(amount);
            toAcc.Balance += amount;

            _transactions.Add(new Transaction
            {
                AccountId = fromAccountId,
                ToAccountId = toAccountId,
                Amount = amount,
                Type = TransactionType.Transfer,
                Description = $"Переказ: {fromAcc.Name} -> {toAcc.Name}",
                Date = date
            });
        }

        public void RemoveTransaction(Guid transactionId)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == transactionId);
            if (transaction == null) return;

            var account = _accounts.FirstOrDefault(a => a.Id == transaction.AccountId);
            if (account != null)
            {
                if (transaction.Type == TransactionType.Income) account.Balance -= transaction.Amount;
                else if (transaction.Type == TransactionType.Expense) account.Balance += transaction.Amount;
                else if (transaction.Type == TransactionType.Transfer && transaction.ToAccountId.HasValue)
                {
                    account.Balance += transaction.Amount;
                    var toAccount = _accounts.FirstOrDefault(a => a.Id == transaction.ToAccountId.Value);
                    if (toAccount != null) toAccount.Balance -= transaction.Amount;
                }
            }
            _transactions.Remove(transaction);
        }

        public IEnumerable<Transaction> GetAllTransactions() => _transactions.OrderByDescending(t => t.Date);

        public IEnumerable<Transaction> GetTransactionsByPeriod(DateTime start, DateTime end) =>
            _transactions.Where(t => t.Date >= start && t.Date <= end).OrderByDescending(t => t.Date);

        public IEnumerable<Transaction> SearchByCategory(Guid categoryId) =>
            _transactions.Where(t => t.CategoryId == categoryId).OrderByDescending(t => t.Date);

        public IEnumerable<Transaction> SearchByAmountOrDate(decimal? amount = null, DateTime? date = null)
        {
            var query = _transactions.AsQueryable();
            if (amount.HasValue) query = query.Where(t => t.Amount == amount.Value);
            if (date.HasValue) query = query.Where(t => t.Date.Date == date.Value.Date);
            return query.OrderByDescending(t => t.Date).ToList();
        }

        public void PrintStatistics(DateTime start, DateTime end)
        {
            var periodTransactions = GetTransactionsByPeriod(start, end).ToList();

            Console.WriteLine($"\nСТАТИСТИКА З {start:d} ПО {end:d}");
            Console.WriteLine($"Загальний дохід: {periodTransactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount)} грн");
            Console.WriteLine($"Загальні витрати: {periodTransactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount)} грн");

            Console.WriteLine("\nВИТРАТИ ПО КАТЕГОРІЯХ");
            var expensesByCategory = periodTransactions
                .Where(t => t.Type == TransactionType.Expense)
                .GroupBy(t => t.CategoryId);

            foreach (var group in expensesByCategory)
            {
                var catName = _categories.FirstOrDefault(c => c.Id == group.Key)?.Name ?? "Невідомо/Видалено";
                Console.WriteLine($"{catName}: {group.Sum(t => t.Amount)} грн");
            }

            Console.WriteLine("\nПІДСУМОК ПО ДНЯХ");
            var byDays = periodTransactions
                .GroupBy(t => t.Date.Date)
                .OrderBy(g => g.Key);

            foreach (var group in byDays)
            {
                var dayIncome = group.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
                var dayExpense = group.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
                Console.WriteLine($"[{group.Key:d}]: Доходи: +{dayIncome} | Витрати: -{dayExpense}");
            }
        }
    }
}