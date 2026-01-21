using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaServiceApp
{
    class Order
    {
        public int OrderId;
        public string PizzaName;
        public double Price;
        public double Distance;
        public bool IsVipClient;

        public Order(int id, string name, double price, double dist, bool vip)
        {
            OrderId = id;
            PizzaName = name;
            Price = price;
            Distance = dist;
            IsVipClient = vip;
        }
    }

    class Program
    {
        static List<Order> orders = new List<Order>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "Papa Coder Admin Panel v4.0";

            SeedData();

            ShowMainMenu();
        }

        static void SeedData()
        {
            orders.Add(new Order(nextId++, "Пепероні", 250, 5.5, true));
            orders.Add(new Order(nextId++, "Маргарита", 180, 3.0, false));
            orders.Add(new Order(nextId++, "Карбонара", 285, 7.2, true));
            orders.Add(new Order(nextId++, "Гавайська", 200, 2.1, false));
            orders.Add(new Order(nextId++, "Чотири сири", 300, 4.5, true));
        }

        static void ShowMainMenu()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== УПРАВЛІННЯ ЗАМОВЛЕННЯМИ (List<T>) ===");
                Console.ResetColor();
                Console.WriteLine("1. Вивести всі замовлення");
                Console.WriteLine("2. Додати нове замовлення");
                Console.WriteLine("3. Пошук замовлення");
                Console.WriteLine("4. Видалення замовлення");
                Console.WriteLine("5. Сортування");
                Console.WriteLine("6. Статистика");
                Console.WriteLine("0. Вихід");
                Console.Write("\nВаш вибір: ");

                try
                {
                    int choice = int.Parse(Console.ReadLine());
                    switch (choice)
                    {
                        case 1: PrintTable(); break;
                        case 2: AddOrder(); break;
                        case 3: SearchOrder(); break;
                        case 4: DeleteOrder(); break;
                        case 5: SortMenu(); break;
                        case 6: ShowStatistics(); break;
                        case 0: isRunning = false; break;
                        default: Console.WriteLine("Невірний вибір."); break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Будь ласка, введіть число!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }

                if (isRunning)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }
        }

        static void PrintTable()
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            Console.WriteLine("\n{0,-5} {1,-15} {2,-10} {3,-10} {4,-10}", "ID", "Назва", "Ціна", "Км", "Клієнт");
            Console.WriteLine(new string('-', 55));

            foreach (var order in orders)
            {
                Console.WriteLine("{0,-5} {1,-15} {2,-10} {3,-10} {4,-10}",
                    order.OrderId, order.PizzaName, order.Price, order.Distance, order.IsVipClient ? "VIP" : "Std");
            }
        }

        static void AddOrder()
        {
            Console.WriteLine("\n--- ДОДАВАННЯ ---");
            Console.Write("Назва піци: ");
            string name = Console.ReadLine();
            Console.Write("Ціна: ");
            double price = double.Parse(Console.ReadLine());
            Console.Write("Відстань: ");
            double dist = double.Parse(Console.ReadLine());

            orders.Add(new Order(nextId++, name, price, dist, false));
            Console.WriteLine("Замовлення успішно додано!");
        }

        static void SearchOrder()
        {
            Console.Write("\nВведіть назву для пошуку: ");
            string query = Console.ReadLine().ToLower();
            bool found = false;

            Console.WriteLine("\nРезультати пошуку:");
            foreach (var order in orders)
            {
                if (order.PizzaName.ToLower().Contains(query))
                {
                    Console.WriteLine($"ID: {order.OrderId} | {order.PizzaName} | {order.Price} грн");
                    found = true;
                }
            }

            if (!found) Console.WriteLine("Нічого не знайдено.");
        }

        static void DeleteOrder()
        {
            PrintTable();
            Console.Write("\nВведіть ID замовлення для видалення: ");
            int idToDelete = int.Parse(Console.ReadLine());
            int indexFound = -1;

            for (int i = 0; i < orders.Count; i++)
            {
                if (orders[i].OrderId == idToDelete)
                {
                    indexFound = i;
                    break;
                }
            }

            if (indexFound != -1)
            {
                orders.RemoveAt(indexFound);
                Console.WriteLine("Замовлення видалено!");
            }
            else
            {
                Console.WriteLine("ID не знайдено.");
            }
        }

        static void SortMenu()
        {
            Console.WriteLine("\n1. Вбудоване сортування (List.Sort)");
            Console.WriteLine("2. Власний алгоритм (Bubble Sort)");
            Console.Write("Вибір: ");
            int sortChoice = int.Parse(Console.ReadLine());

            if (sortChoice == 1)
            {
                orders.Sort((x, y) => x.Price.CompareTo(y.Price));
                Console.WriteLine("Відсортовано вбудованим методом!");
            }
            else if (sortChoice == 2)
            {
                for (int i = 0; i < orders.Count - 1; i++)
                {
                    for (int j = 0; j < orders.Count - i - 1; j++)
                    {
                        if (orders[j].Price > orders[j + 1].Price)
                        {
                            Order temp = orders[j];
                            orders[j] = orders[j + 1];
                            orders[j + 1] = temp;
                        }
                    }
                }
                Console.WriteLine("Відсортовано бульбашковим методом!");
            }
            PrintTable();
        }

        static void ShowStatistics()
        {
            if (orders.Count == 0) return;

            double sum = 0;
            double maxPrice = double.MinValue;
            double minPrice = double.MaxValue;

            foreach (var order in orders)
            {
                sum += order.Price;
                if (order.Price > maxPrice) maxPrice = order.Price;
                if (order.Price < minPrice) minPrice = order.Price;
            }

            double avg = sum / orders.Count;

            Console.WriteLine("\n--- СТАТИСТИКА ---");
            Console.WriteLine($"Кількість замовлень: {orders.Count}");
            Console.WriteLine($"Загальна сума: {sum} грн");
            Console.WriteLine($"Середній чек:  {Math.Round(avg, 2)} грн");
            Console.WriteLine($"Мін. ціна:     {minPrice} грн");
            Console.WriteLine($"Макс. ціна:    {maxPrice} грн");
        }
    }
}