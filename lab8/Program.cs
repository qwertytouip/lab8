using System;
using PersonalWallet.Services;
using PersonalWallet.UI;

namespace PersonalWallet
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var wallet = new WalletService();
            var categoryMenu = new CategoryMenu(wallet);
            var accountMenu = new AccountMenu(wallet);
            var transactionMenu = new TransactionMenu(wallet);
            var searchMenu = new SearchMenu(wallet);

            while (true)
            {
                Console.WriteLine("\nГАМАНЕЦЬ");
                Console.WriteLine("1. Управління категоріями витрат та доходів");
                Console.WriteLine("2. Управління рахунками");
                Console.WriteLine("3. Управління витратами та доходами");
                Console.WriteLine("4. Пошук");
                Console.WriteLine("0. Вихід");
                Console.Write("Виберіть опцію: ");

                switch (Console.ReadLine())
                {
                    case "1": categoryMenu.Show(); break;
                    case "2": accountMenu.Show(); break;
                    case "3": transactionMenu.Show(); break;
                    case "4": searchMenu.Show(); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
            }
        }
    }
}