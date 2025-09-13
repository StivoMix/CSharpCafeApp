using System;
using System.Collections.Generic;

namespace Cafe
{
    public class MenuItem
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

        public MenuItem(string name, double price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
        }
    }

    class App
    {
        static double customerCash = 200;
        static double revenue = 0;
        static Dictionary<string, int> salesCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        static Dictionary<string, MenuItem> menu = new Dictionary<string, MenuItem>(StringComparer.OrdinalIgnoreCase)
        {
            {"Latte", new MenuItem("Latte", 30, 5) },
            {"Cappuccino", new MenuItem("Cappuccino", 18, 5) },
            {"Reversed Cappuccino", new MenuItem("Reversed Cappuccino", 17, 5) },
            {"Choccy milk", new MenuItem("Choccy milk", 11, 7)},
            {"Espresso", new MenuItem("Espresso", 15, 12)},
            {"Prigat juice", new MenuItem("Prigat juice", 100, 1000)},
            {"Super duper strong coffee", new MenuItem("Super duper strong coffee", 22, 2)}
            // tpemplate 4 new item {"", new MenuItem("", , ) },
        };
        static void Main()
        {
            int orderNum = 1;
            while (true)
            {
                Everything(orderNum);
                Console.WriteLine("\nWould you like to place another order?");
                string restartLoop = Console.ReadLine();
                if (restartLoop.Equals("yes", StringComparison.OrdinalIgnoreCase))
                {
                    orderNum++;
                }
                else if (restartLoop.Equals("no", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"---- Daily Sales Report ----\nOrders: {orderNum}\nRevenue: {revenue}\nBest-selling item: {GetBestSellingItem()}");
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine("Invalid input, try again.");
                }
            }
        }

        public static string GetBestSellingItem()
        {
            if (salesCount.Count == 0)
                return "No sales yet";
            var best = salesCount.OrderByDescending(kvp => kvp.Value).First();
            return $"{best.Key} ({best.Value} sold)";
        }

        public static void Everything(int orderNum)
        {
            List<string> productsOnOrder = new List<string>();

            Console.WriteLine("--- Menu ---");
            foreach (KeyValuePair<string, MenuItem> kvp in menu)
            {
                Console.WriteLine($"{kvp.Value.Name}: {kvp.Value.Price} Shekels");
            }
            Console.WriteLine("Don't miss out, buy products with a total of 50 Shekels and get a 10% discount!\n");
            while (true)
            {
                Console.WriteLine("What'd you like to add? (enter 'Done' to proceed to order or 'Exit' to cancel order)");
                string addProduct = Console.ReadLine();
                if (addProduct.Equals("Done", StringComparison.OrdinalIgnoreCase))
                {
                    if (productsOnOrder.Count == 0)
                    {
                        Console.WriteLine("Can't proceed to ordering with 0 products on order.");
                    }
                    else
                    {
                        break;
                    }
                }
                else if (addProduct.Equals("Exit", StringComparison.OrdinalIgnoreCase))
                    Environment.Exit(0);
                else if  (menu.ContainsKey(addProduct))
                {
                    Console.WriteLine("How many of the product would you like to order?");
                    int amountofProductInInventory = productsOnOrder.Count(p => p.Equals(addProduct, StringComparison.OrdinalIgnoreCase));
                    int amountOfProduct = Convert.ToInt32(Console.ReadLine());
                    if (amountOfProduct + amountofProductInInventory > menu[addProduct].Stock)
                    {
                        Console.WriteLine($"Error: Amount of the ordered product ({amountOfProduct + amountofProductInInventory}) is higher than its stock ({menu[addProduct].Stock}), Try again.");
                    }
                    else if (amountOfProduct <= 0)
                    {
                        Console.WriteLine($"Error: Amount of ordered product can't be below 0, Try again.");
                    }
                    else
                    {
                        for (int i = 1; i <= amountOfProduct; i++)
                        {
                            productsOnOrder.Add(addProduct);
                        }
                        string displayName = menu.Keys.First(k => k.Equals(addProduct, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine($"Added {amountOfProduct} {displayName} on order.");
                    }
                }
                else
                {
                    Console.WriteLine("Product not found in menu, Please try again.");
                }
            }
            var itemCounts = productsOnOrder.GroupBy(item => item).Select(group => new
            {
                Item = menu.Keys.First(k => k.Equals(group.Key, StringComparison.OrdinalIgnoreCase)),
                Count = group.Count()
            });
            double totalPrice = 0;
            foreach (var item in productsOnOrder)
            {
                totalPrice += menu[item].Price;
            }
            double previousPrice = totalPrice;
            if (totalPrice >= 50)
            {
                totalPrice *= 0.9;
            }
            double discount = previousPrice - totalPrice;
            string orderId = $"Order #{orderNum}";
            Console.WriteLine($"Receipt of {orderId}\n----------------------------");
            foreach (var item in itemCounts)
            {
                Console.WriteLine($"{item.Item} x{item.Count} @ {menu[item.Item].Price} Shekels -> {menu[item.Item].Price * item.Count} Shekels");
            }
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Total: {previousPrice:F2} Shekels");
            Console.WriteLine($"Discount: {discount:F2} Shekels");
            Console.WriteLine($"Final: {totalPrice:F2} Shekels");
            while (true)
            {
                Console.WriteLine($"Proceed to payment? (Proceed/Cancel)");
                string pay4Order = Console.ReadLine();
                if (pay4Order.Equals("Proceed", StringComparison.OrdinalIgnoreCase))
                {
                    while (true)
                    {
                        Console.WriteLine($"Insert {totalPrice} USD. You have {App.customerCash} USD available (or 'Cancel' to cancel order).");
                        string insertedMoni = Console.ReadLine();
                        if (insertedMoni.Equals("Cancel", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"Succesfully cancelled order.");
                            break;
                        }
                        double insertedAmount;
                        if (!double.TryParse(insertedMoni, out insertedAmount))
                        {
                            Console.WriteLine("Invalid amount, please enter a valid number.");
                            continue;
                        }
                        if (insertedAmount > App.customerCash || insertedAmount <= 0)
                        {
                            Console.WriteLine($"Inserted amount {insertedAmount} is invalid because it is bigger than total cash {customerCash} or smaller than 0. Try again.");
                            continue;
                        }
                        else if (insertedAmount <= App.customerCash)
                        {
                            if (insertedAmount >= totalPrice)
                            {
                                App.customerCash -= totalPrice;
                                foreach (var item in itemCounts)
                                {
                                    menu[item.Item].Stock -= item.Count;
                                    if (salesCount.ContainsKey(item.Item))
                                        salesCount[item.Item] += item.Count;
                                    else
                                        salesCount[item.Item] = item.Count;
                                }
                                double change = insertedAmount - totalPrice;
                                revenue += totalPrice;
                                Console.WriteLine($"Succefully purchased your order, thanks for buying our products!");
                                Console.WriteLine($"Inserted: {insertedAmount}\nChange: {change}");
                            }
                            else
                            {
                                Console.WriteLine($"Purchase failed because not enough cash has been inserted, try again.");
                                continue;
                            }
                        }
                        break;
                    }
                }
                else if (pay4Order.Equals("Cancel", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Succesfully cancelled order.");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input, try again.");
                    continue;
                }
                break;
            }
        }
    }
}