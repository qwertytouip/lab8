using System;
using System.Linq;
using PersonalWallet.Services;

namespace PersonalWallet.UI
{
    public class SearchMenu
    {
        private readonly WalletService _wallet;
        private readonly TransactionMenu _transactionMenu;

        public SearchMenu(WalletService wallet)
        {
            _wallet = wallet;
            _transactionMenu = new TransactionMenu(wallet);
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n4. ПОШУК");
                Console.WriteLine("1. Пошук витрат/прибутків за категорією");
                Console.WriteLine("2. Пошук за сумою або датою");
                Console.WriteLine("0. Назад");
                Console.Write("Виберіть дію: ");

                switch (Console.ReadLine())
                {
                    case "1": SearchByCategoryUI(); break;
                    case "2": SearchByAmountOrDateUI(); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
            }
        }

        private void SearchByCategoryUI()
        {
            Console.WriteLine("\nВиберіть категорію для пошуку:");
            var cats = _wallet.GetCategories().ToList();
            if (!cats.Any()) { Console.WriteLine("Список порожній."); return; }

            for (int i = 0; i < cats.Count; i++)
                Console.WriteLine($"{i + 1}. {cats[i].Name}");

            Console.Write("Номер категорії: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= cats.Count)
            {
                var results = _wallet.SearchByCategory(cats[index - 1].Id);
                Console.WriteLine($"\nРезультати пошуку для '{cats[index - 1].Name}':");
                _transactionMenu.PrintTransactionsList(results);
            }
        }

        private void SearchByAmountOrDateUI()
        {
            Console.Write("\nВведіть суму (або натисніть Enter): ");
            decimal? amount = null;
            if (decimal.TryParse(Console.ReadLine(), out decimal parsedAmount)) amount = parsedAmount;

            Console.Write("Введіть дату (ДД.ММ.РРРР) (або натисніть Enter): ");
            DateTime? date = null;
            if (DateTime.TryParse(Console.ReadLine(), out DateTime parsedDate)) date = parsedDate;

            if (amount == null && date == null)
            {
                Console.WriteLine("Ви не ввели жодного критерію.");
                return;
            }

            var results = _wallet.SearchByAmountOrDate(amount, date);
            Console.WriteLine("\nРезультати пошуку:");
            _transactionMenu.PrintTransactionsList(results);
        }
    }
}