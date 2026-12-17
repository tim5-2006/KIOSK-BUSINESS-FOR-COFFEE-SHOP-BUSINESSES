using System;
using System.Collections.Generic;
using System.Linq;

namespace SlacBucksKiosk
{
    public static class SeedData
    {
        public static List<Account> Accounts()
        {
            return new List<Account>
            {
                new Account { Username = "superadmin", FullName = "Shop Owner", PasswordHash = DataStore.Hash("super123"), Role = Roles.SuperAdmin, Active = true },
                new Account { Username = "admin", FullName = "Store Manager", PasswordHash = DataStore.Hash("admin123"), Role = Roles.Admin, Active = true }
            };
        }

        public static List<MenuItem> Menu()
        {
            List<MenuItem> list = new List<MenuItem>();

            Drink(list, Categories.HotDrinks, "Espresso", 90, 120);
            Drink(list, Categories.HotDrinks, "Espresso Macchiato", 95, 125);
            Drink(list, Categories.HotDrinks, "Espresso con Panna", 95, 125);
            Drink(list, Categories.HotDrinks, "Signature Hot Chocolate", 90, 120);
            Drink(list, Categories.HotDrinks, "White Hot Chocolate", 90, 120);
            Drink(list, Categories.HotDrinks, "Hot Melted Mochi Mallow Oatmilk Latte", 95, 125);
            Drink(list, Categories.HotDrinks, "Hot Brewed Coffee", 79, 99);
            Drink(list, Categories.HotDrinks, "Caffe Misto", 79, 99);
            Drink(list, Categories.HotDrinks, "Flat White", 79, 99);

            Drink(list, Categories.IcedDrinks, "Iced Caffe Mocha", 95, 125);
            Drink(list, Categories.IcedDrinks, "Iced Americano", 79, 99);
            Drink(list, Categories.IcedDrinks, "Iced White Chocolate Mocha", 89, 109);
            Drink(list, Categories.IcedDrinks, "Iced Caffe Latte", 89, 109);
            Drink(list, Categories.IcedDrinks, "Cold Foam Iced Espresso", 79, 99);
            Drink(list, Categories.IcedDrinks, "Iced Melted Mochi Mallow Oatmilk Latte", 89, 109);
            Drink(list, Categories.IcedDrinks, "Iced Peppermint Mocha", 89, 109);
            Drink(list, Categories.IcedDrinks, "Iced Toffee Nut Crunch Latte", 89, 109);
            Drink(list, Categories.IcedDrinks, "Iced Caramel Macchiato", 89, 109);
            Drink(list, Categories.IcedDrinks, "Iced Cappuccino", 79, 99);

            Drink(list, Categories.CoffeeFrappe, "Espresso Frappuccino", 79, 99);
            Drink(list, Categories.CoffeeFrappe, "White Mocha Frappuccino", 79, 99);
            Drink(list, Categories.CoffeeFrappe, "Dark Caramel Coffee Frappuccino", 79, 99);
            Drink(list, Categories.CoffeeFrappe, "Triple Mocha Frappuccino", 89, 109);
            Drink(list, Categories.CoffeeFrappe, "Coffee Jelly Frappuccino", 89, 109);
            Drink(list, Categories.CoffeeFrappe, "Caramel Frappuccino", 79, 99);
            Drink(list, Categories.CoffeeFrappe, "Coffee Frappuccino", 79, 99);
            Drink(list, Categories.CoffeeFrappe, "Mocha Frappuccino", 79, 99);
            Drink(list, Categories.CoffeeFrappe, "Java Chip Frappuccino", 89, 109);
            Drink(list, Categories.CoffeeFrappe, "Dark Mocha Frappuccino", 89, 109);

            Drink(list, Categories.CreamFrappe, "Chai Tea Cream Frappuccino", 89, 109);
            Drink(list, Categories.CreamFrappe, "White Chocolate Cream Frappuccino", 89, 109);
            Drink(list, Categories.CreamFrappe, "Caramel Cream Frappuccino", 89, 109);
            Drink(list, Categories.CreamFrappe, "Strawberries & Cream Frappuccino", 89, 109);
            Drink(list, Categories.CreamFrappe, "Pure Matcha Cream Frappuccino", 89, 109);
            Drink(list, Categories.CreamFrappe, "Vanilla Cream Frappuccino", 89, 109);
            Drink(list, Categories.CreamFrappe, "Chocolate Chip Cream Frappuccino", 89, 109);

            Food(list, Categories.Pastries, "Onion Blossom Bagel", 95, "Toasted bagel topped with savory onion blossoms.");
            Food(list, Categories.Pastries, "Cinnamon Danish", 110, "Flaky danish swirled with cinnamon sugar and icing.");
            Food(list, Categories.Pastries, "Sausage and Bacon Flatbread", 165, "Warm flatbread with sausage, bacon and cheese.");
            Food(list, Categories.Pastries, "Sticky Cinnamon Bun", 120, "Soft bun with a sticky cinnamon glaze.");
            Food(list, Categories.Pastries, "Triple Cheese Ensaymada", 95, "Buttery ensaymada topped with three kinds of cheese.");
            Food(list, Categories.Pastries, "French Butter Croissant", 105, "Golden, flaky croissant made with butter.");
            Food(list, Categories.Pastries, "Four Cheese Flatbread", 155, "Crispy flatbread with a four-cheese blend.");
            Food(list, Categories.Pastries, "Chocolate Dipped Doughnut", 85, "Soft doughnut dipped in chocolate glaze.");
            Food(list, Categories.Pastries, "Belgian Waffle", 115, "Crisp Belgian waffle, best with coffee.");
            Food(list, Categories.Pastries, "Chocolate Pistachio Dream Bar", 135, "Chocolate bar layered with pistachio cream.");

            Food(list, Categories.Sandwiches, "Turkey Ham, Chicken Cranberry Melt", 215, "Turkey ham and chicken with cranberry, pressed warm.");
            Food(list, Categories.Sandwiches, "Chicken & Pork Adobo Pocket", 165, "Flaky pocket filled with classic adobo.");
            Food(list, Categories.Sandwiches, "Grilled Cheese on Sourdough Bread", 185, "Melted cheese grilled on sourdough.");
            Food(list, Categories.Sandwiches, "Mortadella and Pistachio Pesto on Flatbread", 235, "Mortadella with pistachio pesto on flatbread.");
            Food(list, Categories.Sandwiches, "SPAM Classic, Egg & Cheese on Potato Bread", 195, "SPAM, egg and cheese on soft potato bread.");
            Food(list, Categories.Sandwiches, "Roasted Ham, Egg, & Cheese on Croissant Bun", 205, "Roasted ham, egg and cheese on a croissant bun.");
            Food(list, Categories.Sandwiches, "Salmon Dill on Brioche Bread", 245, "Salmon and dill spread on brioche.");

            Food(list, Categories.Cakes, "Triple Chocolate Mousse Cake made with Belgian Chocolate", 185, "Three layers of Belgian chocolate mousse.");
            Food(list, Categories.Cakes, "New York Cheesecake", 165, "Rich and creamy classic cheesecake.");
            Food(list, Categories.Cakes, "Blueberry Licious Cheesecake", 175, "Cheesecake topped with blueberry compote.");
            Food(list, Categories.Cakes, "Classic Chocolate Cake", 155, "Moist chocolate cake with fudge frosting.");

            AddOn(list, "Vanilla Syrup", 25, "Vanilla Syrup:15");
            AddOn(list, "Caramel Syrup", 25, "Caramel Syrup:15");
            AddOn(list, "Hazelnut Syrup", 25, "Hazelnut Syrup:15");
            AddOn(list, "Cinnamon", 15, "Cinnamon Powder:2");
            AddOn(list, "Whole Milk", 20, "Fresh Milk:60");
            AddOn(list, "Low-fat Milk", 20, "Low-fat Milk:60");
            AddOn(list, "Oat Milk", 35, "Oat Milk:60");
            AddOn(list, "Soy Milk", 30, "Soy Milk:60");
            AddOn(list, "Almond Milk", 35, "Almond Milk:60");
            AddOn(list, "Coconut Milk", 30, "Coconut Milk:60");
            AddOn(list, "Espresso Shot", 40, "Espresso Beans:9");
            AddOn(list, "Whipped Cream", 25, "Whipped Cream:20");

            return list;
        }

        private static void Drink(List<MenuItem> list, string category, string name, decimal regular, decimal upsize)
        {
            list.Add(new MenuItem
            {
                Id = list.Count + 1,
                Name = name,
                Category = category,
                RegularPrice = regular,
                UpsizePrice = upsize,
                HasSizes = true,
                Available = true,
                Recipe = DrinkRecipe(category, name),
                Description = DrinkDescription(category)
            });
        }

        private static void Food(List<MenuItem> list, string category, string name, decimal price, string description)
        {
            list.Add(new MenuItem
            {
                Id = list.Count + 1,
                Name = name,
                Category = category,
                RegularPrice = price,
                UpsizePrice = price,
                HasSizes = false,
                Available = true,
                Recipe = name + ":1",
                Description = description
            });
        }

        private static void AddOn(List<MenuItem> list, string name, decimal price, string recipe)
        {
            list.Add(new MenuItem
            {
                Id = list.Count + 1,
                Name = name,
                Category = Categories.AddOns,
                RegularPrice = price,
                UpsizePrice = price,
                HasSizes = false,
                Available = true,
                Recipe = recipe,
                Description = "Extra " + name.ToLower() + " for your drink."
            });
        }

        private static string DrinkDescription(string category)
        {
            switch (category)
            {
                case Categories.HotDrinks: return "Made fresh and served hot. Choose Regular or Upsize and add extras if you like.";
                case Categories.IcedDrinks: return "Served over ice for a cool, refreshing cup.";
                case Categories.CoffeeFrappe: return "Blended coffee, milk and ice, topped with whipped cream.";
                default: return "Coffee-free blended cream drink, topped with whipped cream.";
            }
        }

        private static string DrinkRecipe(string category, string name)
        {
            string n = name.ToLower();
            bool hot = category == Categories.HotDrinks;
            bool frappe = category == Categories.CoffeeFrappe || category == Categories.CreamFrappe;
            List<string> parts = new List<string>();

            if (n.Contains("brewed")) parts.Add("Brewed Coffee Grounds:20");
            else if (category == Categories.CreamFrappe) parts.Add("Cream Base:180");
            else if (category == Categories.CoffeeFrappe) { parts.Add("Espresso Beans:14"); parts.Add("Frappuccino Base:150"); }
            else if (!(hot && n.Contains("hot chocolate"))) parts.Add("Espresso Beans:18");

            bool noMilk = n.Contains("americano") || n.Contains("brewed") || n == "espresso";
            if (n.Contains("oatmilk")) parts.Add("Oat Milk:180");
            else if (!noMilk) parts.Add("Fresh Milk:" + (frappe ? "120" : "150"));

            if (n.Contains("white")) parts.Add("White Chocolate Sauce:30");
            else if (n.Contains("mocha") || n.Contains("hot chocolate")) parts.Add("Chocolate Sauce:30");
            if (n.Contains("caramel")) parts.Add("Caramel Syrup:20");
            if (n.Contains("peppermint")) parts.Add("Peppermint Syrup:15");
            if (n.Contains("toffee")) parts.Add("Toffee Nut Syrup:20");
            if (n.Contains("chip")) parts.Add("Java Chips:25");
            if (n.Contains("jelly")) parts.Add("Coffee Jelly:60");
            if (n.Contains("matcha")) parts.Add("Matcha Powder:12");
            if (n.Contains("chai")) parts.Add("Chai Concentrate:60");
            if (n.Contains("strawberr")) parts.Add("Strawberry Puree:40");
            if (n.Contains("vanilla")) parts.Add("Vanilla Syrup:20");
            if (n.Contains("mochi")) parts.Add("Mochi Mallow:20");
            if (frappe || n.Contains("panna") || n.Contains("signature")) parts.Add("Whipped Cream:20");
            if (!hot) parts.Add("Ice:150");
            parts.Add(hot ? "CUP_HOT:1" : "CUP_COLD:1");

            return string.Join(";", parts.ToArray());
        }

        public static List<InventoryItem> Inventory(List<MenuItem> menu)
        {
            List<InventoryItem> list = new List<InventoryItem>();
            Stock(list, "Espresso Beans", "Coffee & Tea", "g", 6000, 1200);
            Stock(list, "Brewed Coffee Grounds", "Coffee & Tea", "g", 3000, 600);
            Stock(list, "Chai Concentrate", "Coffee & Tea", "ml", 2000, 400);
            Stock(list, "Matcha Powder", "Coffee & Tea", "g", 140, 150);
            Stock(list, "Frappuccino Base", "Coffee & Tea", "ml", 6000, 1200);
            Stock(list, "Cream Base", "Coffee & Tea", "ml", 5000, 1000);
            Stock(list, "Fresh Milk", "Dairy & Milk", "ml", 24000, 5000);
            Stock(list, "Low-fat Milk", "Dairy & Milk", "ml", 4000, 800);
            Stock(list, "Oat Milk", "Dairy & Milk", "ml", 5000, 1000);
            Stock(list, "Soy Milk", "Dairy & Milk", "ml", 3000, 600);
            Stock(list, "Almond Milk", "Dairy & Milk", "ml", 500, 600);
            Stock(list, "Coconut Milk", "Dairy & Milk", "ml", 3000, 600);
            Stock(list, "Whipped Cream", "Dairy & Milk", "g", 4000, 800);
            Stock(list, "Chocolate Sauce", "Syrups & Sauces", "ml", 3000, 600);
            Stock(list, "White Chocolate Sauce", "Syrups & Sauces", "ml", 2000, 400);
            Stock(list, "Vanilla Syrup", "Syrups & Sauces", "ml", 2000, 400);
            Stock(list, "Caramel Syrup", "Syrups & Sauces", "ml", 2500, 500);
            Stock(list, "Hazelnut Syrup", "Syrups & Sauces", "ml", 1500, 300);
            Stock(list, "Peppermint Syrup", "Syrups & Sauces", "ml", 1000, 200);
            Stock(list, "Toffee Nut Syrup", "Syrups & Sauces", "ml", 1000, 200);
            Stock(list, "Strawberry Puree", "Syrups & Sauces", "ml", 1500, 300);
            Stock(list, "Cinnamon Powder", "Toppings", "g", 500, 100);
            Stock(list, "Java Chips", "Toppings", "g", 1500, 300);
            Stock(list, "Coffee Jelly", "Toppings", "g", 2000, 400);
            Stock(list, "Mochi Mallow", "Toppings", "g", 800, 150);
            Stock(list, "Ice", "Others", "g", 60000, 10000);
            Stock(list, "Hot Cup 12oz", "Packaging", "pcs", 300, 60);
            Stock(list, "Hot Cup 16oz", "Packaging", "pcs", 250, 50);
            Stock(list, "Cold Cup 16oz", "Packaging", "pcs", 400, 80);
            Stock(list, "Cold Cup 22oz", "Packaging", "pcs", 300, 60);
            Stock(list, "Paper Bag", "Packaging", "pcs", 300, 50);

            foreach (MenuItem item in menu.Where(m => m.Category == Categories.Pastries || m.Category == Categories.Sandwiches || m.Category == Categories.Cakes))
            {
                Stock(list, item.Name, item.Category, "pcs", 20, 5);
            }
            return list;
        }

        private static void Stock(List<InventoryItem> list, string name, string category, string unit, decimal stock, decimal reorder)
        {
            list.Add(new InventoryItem { Id = list.Count + 1, Name = name, Category = category, Unit = unit, Stock = stock, ReorderLevel = reorder });
        }

        public static List<Order> SampleOrders(List<MenuItem> menu)
        {
            Random rnd = new Random(2026);
            List<MenuItem> sellable = menu.Where(m => m.Category != Categories.AddOns).ToList();
            List<Order> orders = new List<Order>();
            int number = 1001;
            const int days = 330;

            for (int daysAgo = days; daysAgo >= 0; daysAgo--)
            {
                DateTime day = DateTime.Today.AddDays(-daysAgo);
                int count = 6 + (int)(10.0 * (days - daysAgo) / days) + rnd.Next(0, 5);
                List<DateTime> times = new List<DateTime>();
                for (int i = 0; i < count; i++)
                {
                    DateTime time = day.AddHours(7 + rnd.Next(0, 13)).AddMinutes(rnd.Next(0, 60));
                    if (daysAgo == 0 && time > DateTime.Now) time = DateTime.Now.AddMinutes(-rnd.Next(5, 240));
                    times.Add(time);
                }
                times.Sort();

                for (int i = 0; i < times.Count; i++)
                {
                    Order order = new Order
                    {
                        OrderNo = number++,
                        Date = times[i],
                        DiningType = rnd.Next(2) == 0 ? "Dine In" : "Take Out",
                        PaymentMethod = rnd.Next(3) == 0 ? "Card" : "Cash",
                        PaymentStatus = "Paid",
                        Status = OrderStatus.Completed
                    };
                    if (daysAgo == 0 && i >= times.Count - 3)
                    {
                        order.Status = OrderStatus.Pending;
                        order.PaymentStatus = order.PaymentMethod == "Cash" ? "Pay at Counter" : "Paid";
                    }
                    int lineCount = rnd.Next(1, 4);
                    for (int l = 0; l < lineCount; l++)
                    {
                        MenuItem item = sellable[rnd.Next(sellable.Count)];
                        string size = item.HasSizes ? (rnd.Next(3) == 0 ? "Upsize" : "Regular") : "";
                        order.Lines.Add(new OrderLine
                        {
                            MenuItemId = item.Id,
                            Name = item.Name,
                            Size = size,
                            Quantity = rnd.Next(4) == 0 ? 2 : 1,
                            UnitPrice = size == "Upsize" ? item.UpsizePrice : item.RegularPrice
                        });
                    }
                    orders.Add(order);
                }
            }
            return orders;
        }
    }
}
