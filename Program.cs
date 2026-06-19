using System;
using NumberGame.UI;
using NumberGame.Core;
using NumberGame.Extensions;

namespace NumberGame
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                UIManager.PrintLogo();
                Console.WriteLine("1. Play Game".PadCenter(60));
                Console.WriteLine("2. View History".PadCenter(60));
                Console.WriteLine("3. Exit".PadCenter(60));
                Console.Write("\nSelect an option: ");
                string choice = Console.ReadLine() ?? "";

                if (choice == "1") GameEngine.PlayGame();
                else if (choice == "2") HistoryMenu.ViewHistory();
                else if (choice == "3") break;
            }
        }
    }
}