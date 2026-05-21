using System;
using System.Linq;
using PersonalWallet.Models;
using PersonalWallet.Services;

namespace PersonalWallet.UI
{
    public class CategoryMenu
    {
        private readonly WalletService _wallet;

        public CategoryMenu(WalletService wallet)
        {
            _wallet = wallet;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n1. УПРАВЛІННЯ КАТЕГОРІЯМИ");
                ViewCategories();

                Console.WriteLine("\nДії:");
                Console.WriteLine("1. Додати категорію");
                Console.WriteLine("2. Змінити дані категорії");
                Console.WriteLine("3. Видалити категорію");
                Console.WriteLine("0. Назад");
                Console.Write("Виберіть дію: ");

                switch (Console.ReadLine())
                {
                    case "1": AddCategoryUI(); break;
                    case "2": UpdateCategoryUI(); break;
                    case "3": DeleteCategoryUI(); break;
                    case "0": return;
                }
            }
        }

        private void ViewCategories()
        {
            var cats = _wallet.GetCategories().ToList();
            if (!cats.Any()) Console.WriteLine("Список порожній.");
            for (int i = 0; i < cats.Count; i++)
                Console.WriteLine($"{i + 1}. {cats[i].Name} ({(cats[i].Type == TransactionType.Income ? "Дохід" : "Витрата")})");
        }

        private void AddCategoryUI()
        {
            Console.Write("Назва: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Тип (1 - Витрати, 2 - Доходи): ");
            TransactionType type = (Console.ReadLine() ?? "") == "2" ? TransactionType.Income : TransactionType.Expense;

            _wallet.AddCategory(name, type);
        }

        private void UpdateCategoryUI()
        {
            var cats = _wallet.GetCategories().ToList();
            if (!cats.Any()) return;
            Console.Write("Номер категорії для зміни: ");
            if (int.TryParse(Console.ReadLine(), out int i) && i > 0 && i <= cats.Count)
            {
                Console.Write("Нова назва: ");
                _wallet.UpdateCategory(cats[i - 1].Id, Console.ReadLine() ?? "");
            }
        }

        private void DeleteCategoryUI()
        {
            var cats = _wallet.GetCategories().ToList();
            if (!cats.Any()) return;
            Console.Write("Номер категорії для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int i) && i > 0 && i <= cats.Count)
                _wallet.RemoveCategory(cats[i - 1].Id);
        }
    }
}