using System;
using System.Collections.Generic;

namespace VideoGameInventoryApp
{
    class Program
    {
        static List<VideoGame> inventory = new List<VideoGame>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("Video Game Inventory Application");
                Console.WriteLine("1. Add Game");
                Console.WriteLine("2. View Inventory");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddGame();
                        break;
                    case "2":
                        ViewInventory();
                        break;
                    case "3":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Press Enter to continue.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void AddGame()
        {
            Console.Clear();
            VideoGame game = new VideoGame();

            Console.Write("Description: ");
            game.Description = Console.ReadLine();

            Console.Write("Quantity: ");
            string qtyInput = Console.ReadLine();
            if (!int.TryParse(qtyInput, out int qty))
            {
                Console.WriteLine("Error: Quantity must be a number.");
                Console.WriteLine("Press Enter to return to menu.");
                Console.ReadLine();
                return;
            }
            game.Quantity = qty;

            Console.Write("Cost: ");
            string costInput = Console.ReadLine();
            if (!decimal.TryParse(costInput, out decimal cost))
            {
                Console.WriteLine("Error: Cost must be a valid decimal.");
                Console.WriteLine("Press Enter to return to menu.");
                Console.ReadLine();
                return;
            }
            game.Cost = cost;

            Console.Write("Platform: ");
            game.Platform = Console.ReadLine();

            Console.Write("Genre: ");
            game.Genre = Console.ReadLine();

            Console.Write("Release Year: ");
            string yearInput = Console.ReadLine();
            if (!int.TryParse(yearInput, out int year))
            {
                year = 2026; // default
            }
            game.ReleaseYear = year;

            inventory.Add(game);
            Console.WriteLine("Game added successfully! Press Enter to return to menu.");
            Console.ReadLine();
        }

        static void ViewInventory()
        {
            Console.Clear();
            Console.WriteLine("Inventory List");
            Console.WriteLine("Description | Quantity | Cost | Platform | Genre | ReleaseYear");
            foreach (var game in inventory)
            {
                Console.WriteLine($"{game.Description} | {game.Quantity} | {game.Cost} | {game.Platform} | {game.Genre} | {game.ReleaseYear}");
            }
            Console.WriteLine("Press Enter to return to menu.");
            Console.ReadLine();
        }
    }
}
