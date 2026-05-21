using System;
using System.Linq;
using PersonalWallet.Services;

namespace PersonalWallet.UI
{
    public class AccountMenu
    {
        private readonly WalletService _wallet;

        public AccountMenu(WalletService wallet)
        {
            _wallet = wallet;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n2. УПРАВЛІННЯ РАХУНКАМИ");
                ViewAccounts();

                Console.WriteLine("\nДії:");
                Console.WriteLine("1. Додати рахунок");
                Console.WriteLine("2. Змінювати дані рахунку");
                Console.WriteLine("3. Видалити рахунок");
                Console.WriteLine("0. Назад");
                Console.Write("Виберіть дію: ");

                switch (Console.ReadLine())
                {
                    case "1": AddAccountUI(); break;
                    case "2": UpdateAccountUI(); break;
                    case "3": DeleteAccountUI(); break;
                    case "0": return;
                }
            }
        }

        public void ViewAccounts()
        {
            var accs = _wallet.GetAccounts().ToList();
            if (!accs.Any()) Console.WriteLine("Список порожній.");
            for (int i = 0; i < accs.Count; i++)
                Console.WriteLine($"{i + 1}. {accs[i].Name} (Баланс: {accs[i].Balance} грн)");
        }

        private void AddAccountUI()
        {
            Console.Write("Назва рахунку: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Початковий баланс: ");
            decimal.TryParse(Console.ReadLine(), out decimal bal);

            Console.Write("Тип рахунку (1 - Звичайний, 2 - Кредитний): ");
            string type = Console.ReadLine() ?? "1";

            if (type == "2")
            {
                Console.Write("Введіть кредитний ліміт: ");
                decimal.TryParse(Console.ReadLine(), out decimal limit);
                _wallet.AddCreditAccount(name, bal, limit);
                Console.WriteLine("Кредитний рахунок додано!");
            }
            else
            {
                _wallet.AddAccount(name, bal);
                Console.WriteLine("Звичайний рахунок додано!");
            }
        }

        private void UpdateAccountUI()
        {
            var accs = _wallet.GetAccounts().ToList();
            if (!accs.Any()) return;
            Console.Write("Номер для зміни: ");
            if (int.TryParse(Console.ReadLine(), out int i) && i > 0 && i <= accs.Count)
            {
                Console.Write("Нова назва: ");
                _wallet.UpdateAccount(accs[i - 1].Id, Console.ReadLine() ?? "");
            }
        }

        private void DeleteAccountUI()
        {
            var accs = _wallet.GetAccounts().ToList();
            if (!accs.Any()) return;
            Console.Write("Номер для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int i) && i > 0 && i <= accs.Count)
                _wallet.RemoveAccount(accs[i - 1].Id);
        }
    }
}