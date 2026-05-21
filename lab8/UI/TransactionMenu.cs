using System;
using System.Collections.Generic;
using System.Linq;
using PersonalWallet.Models;
using PersonalWallet.Services;

namespace PersonalWallet.UI
{
    public class TransactionMenu
    {
        private readonly WalletService _wallet;
        private readonly AccountMenu _accountMenu;

        public TransactionMenu(WalletService wallet)
        {
            _wallet = wallet;
            _accountMenu = new AccountMenu(wallet);
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n3. УПРАВЛІННЯ ВИТРАТАМИ ТА ДОХОДАМИ");
                var recent = _wallet.GetAllTransactions().Take(5);
                if (recent.Any())
                {
                    Console.WriteLine("Останні транзакції:");
                    PrintTransactionsList(recent);
                }

                Console.WriteLine("\nДії:");
                Console.WriteLine("1. Додати витрату");
                Console.WriteLine("2. Додати прибуток");
                Console.WriteLine("3. Видалити витрату/прибуток");
                Console.WriteLine("4. Переведення грошей з рахунку на рахунок");
                Console.WriteLine("5. Перевірка витрат/прибутків за певний період");
                Console.WriteLine("6. Отримання статистики");
                Console.WriteLine("0. Назад");
                Console.Write("Виберіть дію: ");

                switch (Console.ReadLine())
                {
                    case "1": AddTransactionUI(TransactionType.Expense); break;
                    case "2": AddTransactionUI(TransactionType.Income); break;
                    case "3": DeleteTransactionUI(); break;
                    case "4": AddTransferUI(); break;
                    case "5": CheckTransactionsByPeriodUI(); break;
                    case "6": ShowStatisticsUI(); break;
                    case "0": return;
                }
            }
        }

        private void AddTransactionUI(TransactionType type)
        {
            var accounts = _wallet.GetAccounts().ToList();
            var categories = _wallet.GetCategories().Where(c => c.Type == type).ToList();

            if (!accounts.Any()) { Console.WriteLine("Спочатку створіть рахунок."); return; }
            if (!categories.Any()) { Console.WriteLine("Спочатку створіть відповідну категорію."); return; }

            Console.WriteLine("\nВиберіть рахунок:");
            _accountMenu.ViewAccounts();
            Console.Write("Номер: ");
            if (!int.TryParse(Console.ReadLine(), out int accIdx) || accIdx <= 0 || accIdx > accounts.Count) return;

            Console.WriteLine("\nВиберіть категорію:");
            for (int i = 0; i < categories.Count; i++) Console.WriteLine($"{i + 1}. {categories[i].Name}");
            Console.Write("Номер: ");
            if (!int.TryParse(Console.ReadLine(), out int catIdx) || catIdx <= 0 || catIdx > categories.Count) return;

            Console.Write("\nВведіть суму: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount)) return;

            Console.Write("Опис: ");
            string desc = Console.ReadLine() ?? "";

            _wallet.AddTransaction(accounts[accIdx - 1].Id, categories[catIdx - 1].Id, amount, type, desc, DateTime.Now);
            Console.WriteLine("Збережено!");
        }

        private void DeleteTransactionUI()
        {
            var transactions = _wallet.GetAllTransactions().ToList();
            if (!transactions.Any()) { Console.WriteLine("Немає транзакцій."); return; }

            PrintTransactionsList(transactions);
            Console.Write("\nВведіть номер транзакції для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= transactions.Count)
            {
                _wallet.RemoveTransaction(transactions[index - 1].Id);
                Console.WriteLine("Видалено!");
            }
        }

        private void AddTransferUI()
        {
            var accounts = _wallet.GetAccounts().ToList();
            if (accounts.Count < 2) { Console.WriteLine("Потрібно мінімум два рахунки."); return; }

            Console.WriteLine("\nЗ якого рахунку знімаємо:");
            _accountMenu.ViewAccounts();
            Console.Write("Номер: ");
            if (!int.TryParse(Console.ReadLine(), out int fromIdx) || fromIdx <= 0 || fromIdx > accounts.Count) return;

            Console.WriteLine("\nНа який рахунок переказуємо:");
            Console.Write("Номер: ");
            if (!int.TryParse(Console.ReadLine(), out int toIdx) || toIdx <= 0 || toIdx > accounts.Count || toIdx == fromIdx) return;

            Console.Write("\nВведіть суму: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount)) return;

            try { _wallet.TransferFunds(accounts[fromIdx - 1].Id, accounts[toIdx - 1].Id, amount, DateTime.Now); Console.WriteLine("Переказано!"); }
            catch (Exception ex) { Console.WriteLine($"Помилка: {ex.Message}"); }
        }

        private void CheckTransactionsByPeriodUI()
        {
            GetDatesFromUser(out DateTime start, out DateTime end);
            var results = _wallet.GetTransactionsByPeriod(start, end);
            Console.WriteLine($"\nОПЕРАЦІЇ З {start:dd.MM.yyyy} ПО {end:dd.MM.yyyy}");
            PrintTransactionsList(results);
            Console.ReadLine();
        }

        private void ShowStatisticsUI()
        {
            GetDatesFromUser(out DateTime start, out DateTime end);
            _wallet.PrintStatistics(start, end);
            Console.ReadLine();
        }

        private void GetDatesFromUser(out DateTime start, out DateTime end)
        {
            Console.Write("\nВведіть початкову дату (ДД.ММ.РРРР) або Enter для початку місяця: ");
            string sInput = Console.ReadLine() ?? "";
            start = string.IsNullOrWhiteSpace(sInput) || !DateTime.TryParse(sInput, out DateTime s)
                ? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1) : s;

            Console.Write("Введіть кінцеву дату (ДД.ММ.РРРР) або Enter для сьогодні: ");
            string eInput = Console.ReadLine() ?? "";
            end = string.IsNullOrWhiteSpace(eInput) || !DateTime.TryParse(eInput, out DateTime e)
                ? DateTime.Now.Date.AddDays(1).AddTicks(-1) : e.Date.AddDays(1).AddTicks(-1);
        }

        public void PrintTransactionsList(IEnumerable<Transaction> transactions)
        {
            var list = transactions.ToList();
            if (!list.Any()) { Console.WriteLine("Нічого не знайдено."); return; }

            for (int i = 0; i < list.Count; i++)
            {
                var t = list[i];
                var accName = _wallet.GetAccounts().FirstOrDefault(a => a.Id == t.AccountId)?.Name;
                var catName = _wallet.GetCategories().FirstOrDefault(c => c.Id == t.CategoryId)?.Name ?? "Переказ";
                string sign = t.Type == TransactionType.Income ? "+" : "-";

                Console.WriteLine($"{i + 1}. [{t.Date:dd.MM.yyyy}] {accName} | {catName} | {sign}{t.Amount} грн | {t.Description}");
            }
        }
    }
}