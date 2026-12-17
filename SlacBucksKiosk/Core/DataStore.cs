using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public static class DataStore
    {
        public static List<MenuItem> Menu = new List<MenuItem>();
        public static List<InventoryItem> Inventory = new List<InventoryItem>();
        public static List<Order> Orders = new List<Order>();
        public static List<Account> Accounts = new List<Account>();
        public static List<AuditEntry> Audit = new List<AuditEntry>();
        public static AppSettings Settings = new AppSettings();

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        public static string DataFolder
        {
            get { return Path.Combine(Application.StartupPath, "Data"); }
        }

        public static string ImageFolder
        {
            get { return Path.Combine(DataFolder, "Images"); }
        }

        public static string BackupFolder
        {
            get { return Path.Combine(Application.StartupPath, "Backups"); }
        }

        private static string FilePath(string name)
        {
            return Path.Combine(DataFolder, name);
        }

        public static void Load()
        {
            Directory.CreateDirectory(DataFolder);
            Directory.CreateDirectory(ImageFolder);

            LoadSettings();

            if (File.Exists(FilePath("accounts.txt"))) LoadAccounts();
            else { Accounts = SeedData.Accounts(); SaveAccounts(); }

            if (File.Exists(FilePath("menu.txt"))) LoadMenu();
            else { Menu = SeedData.Menu(); SaveMenu(); }

            if (File.Exists(FilePath("inventory.txt"))) LoadInventory();
            else { Inventory = SeedData.Inventory(Menu); SaveInventory(); }

            if (File.Exists(FilePath("orders.txt"))) LoadOrders();
            else { Orders = SeedData.SampleOrders(Menu); SaveOrders(); }

            if (File.Exists(FilePath("audit.txt"))) LoadAudit();
            else Log("system", "Data files created");
        }

        private static string Clean(string value)
        {
            return (value ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        }

        private static string Dec(decimal value)
        {
            return value.ToString(Inv);
        }

        private static decimal ParseDec(string value)
        {
            decimal result;
            decimal.TryParse(value, NumberStyles.Any, Inv, out result);
            return result;
        }

        private static IEnumerable<string[]> ReadRows(string file)
        {
            string path = FilePath(file);
            if (!File.Exists(path)) return new List<string[]>();
            return File.ReadAllLines(path, Encoding.UTF8)
                .Where(l => l.Trim().Length > 0)
                .Select(l => l.Split('|'))
                .ToList();
        }

        private static void WriteRows(string file, IEnumerable<string> lines)
        {
            File.WriteAllLines(FilePath(file), lines.ToArray(), Encoding.UTF8);
        }

        public static void LoadSettings()
        {
            Settings = new AppSettings();
            string path = FilePath("settings.txt");
            if (!File.Exists(path))
            {
                SaveSettings();
                return;
            }
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim();
                string value = line.Substring(eq + 1).Trim();
                switch (key)
                {
                    case "ShopName": Settings.ShopName = value; break;
                    case "Tagline": Settings.Tagline = value; break;
                    case "ResetSeconds":
                        int seconds;
                        if (int.TryParse(value, out seconds)) Settings.ResetSeconds = seconds;
                        break;
                    case "AutoPrint": Settings.AutoPrint = value == "1"; break;
                    case "KioskEnabled": Settings.KioskEnabled = value == "1"; break;
                    case "AdminPermission": Settings.AdminPermission = value == "1"; break;
                }
            }
        }

        public static void SaveSettings()
        {
            List<string> lines = new List<string>();
            lines.Add("ShopName=" + Settings.ShopName);
            lines.Add("Tagline=" + Settings.Tagline);
            lines.Add("ResetSeconds=" + Settings.ResetSeconds);
            lines.Add("AutoPrint=" + (Settings.AutoPrint ? "1" : "0"));
            lines.Add("KioskEnabled=" + (Settings.KioskEnabled ? "1" : "0"));
            lines.Add("AdminPermission=" + (Settings.AdminPermission ? "1" : "0"));
            WriteRows("settings.txt", lines);
        }

        public static void LoadAccounts()
        {
            Accounts = new List<Account>();
            foreach (string[] p in ReadRows("accounts.txt"))
            {
                if (p.Length < 5) continue;
                Accounts.Add(new Account { Username = p[0], FullName = p[1], PasswordHash = p[2], Role = p[3], Active = p[4] == "1" });
            }
        }

        public static void SaveAccounts()
        {
            WriteRows("accounts.txt", Accounts.Select(a => string.Join("|", new[]
            {
                Clean(a.Username), Clean(a.FullName), a.PasswordHash, a.Role, a.Active ? "1" : "0"
            })));
        }

        public static void LoadMenu()
        {
            Menu = new List<MenuItem>();
            foreach (string[] p in ReadRows("menu.txt"))
            {
                if (p.Length < 9) continue;
                Menu.Add(new MenuItem
                {
                    Id = int.Parse(p[0], Inv),
                    Name = p[1],
                    Category = p[2],
                    RegularPrice = ParseDec(p[3]),
                    UpsizePrice = ParseDec(p[4]),
                    HasSizes = p[5] == "1",
                    Available = p[6] == "1",
                    Recipe = p[7],
                    Description = p[8]
                });
            }
        }

        public static void SaveMenu()
        {
            WriteRows("menu.txt", Menu.Select(m => string.Join("|", new[]
            {
                m.Id.ToString(Inv), Clean(m.Name), m.Category, Dec(m.RegularPrice), Dec(m.UpsizePrice),
                m.HasSizes ? "1" : "0", m.Available ? "1" : "0", Clean(m.Recipe), Clean(m.Description)
            })));
        }

        public static void LoadInventory()
        {
            Inventory = new List<InventoryItem>();
            foreach (string[] p in ReadRows("inventory.txt"))
            {
                if (p.Length < 6) continue;
                Inventory.Add(new InventoryItem
                {
                    Id = int.Parse(p[0], Inv),
                    Name = p[1],
                    Category = p[2],
                    Unit = p[3],
                    Stock = ParseDec(p[4]),
                    ReorderLevel = ParseDec(p[5])
                });
            }
        }

        public static void SaveInventory()
        {
            WriteRows("inventory.txt", Inventory.Select(i => string.Join("|", new[]
            {
                i.Id.ToString(Inv), Clean(i.Name), Clean(i.Category), Clean(i.Unit), Dec(i.Stock), Dec(i.ReorderLevel)
            })));
        }

        public static void LoadOrders()
        {
            Orders = new List<Order>();
            Dictionary<int, Order> byNumber = new Dictionary<int, Order>();
            foreach (string[] p in ReadRows("orders.txt"))
            {
                if (p[0] == "O" && p.Length >= 7)
                {
                    Order o = new Order
                    {
                        OrderNo = int.Parse(p[1], Inv),
                        Date = DateTime.ParseExact(p[2], DateFormat, Inv),
                        DiningType = p[3],
                        PaymentMethod = p[4],
                        PaymentStatus = p[5],
                        Status = p[6]
                    };
                    Orders.Add(o);
                    byNumber[o.OrderNo] = o;
                }
                else if (p[0] == "L" && p.Length >= 9)
                {
                    Order owner;
                    if (!byNumber.TryGetValue(int.Parse(p[1], Inv), out owner)) continue;
                    OrderLine line = new OrderLine
                    {
                        MenuItemId = int.Parse(p[2], Inv),
                        Name = p[3],
                        Size = p[4],
                        AddOnNames = p[6],
                        Quantity = int.Parse(p[7], Inv),
                        UnitPrice = ParseDec(p[8])
                    };
                    foreach (string id in p[5].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        line.AddOnIds.Add(int.Parse(id, Inv));
                    }
                    owner.Lines.Add(line);
                }
            }
        }

        public static void SaveOrders()
        {
            List<string> lines = new List<string>();
            foreach (Order o in Orders)
            {
                lines.Add(string.Join("|", new[]
                {
                    "O", o.OrderNo.ToString(Inv), o.Date.ToString(DateFormat, Inv), o.DiningType, o.PaymentMethod, o.PaymentStatus, o.Status
                }));
                foreach (OrderLine l in o.Lines)
                {
                    lines.Add(string.Join("|", new[]
                    {
                        "L", o.OrderNo.ToString(Inv), l.MenuItemId.ToString(Inv), Clean(l.Name), l.Size,
                        string.Join(",", l.AddOnIds.Select(i => i.ToString(Inv)).ToArray()), Clean(l.AddOnNames),
                        l.Quantity.ToString(Inv), Dec(l.UnitPrice)
                    }));
                }
            }
            WriteRows("orders.txt", lines);
        }

        public static void LoadAudit()
        {
            Audit = new List<AuditEntry>();
            foreach (string[] p in ReadRows("audit.txt"))
            {
                if (p.Length < 3) continue;
                DateTime time;
                if (!DateTime.TryParseExact(p[0], DateFormat, Inv, DateTimeStyles.None, out time)) continue;
                Audit.Add(new AuditEntry { Time = time, Username = p[1], Action = p[2] });
            }
        }

        public static void Log(string username, string action)
        {
            AuditEntry entry = new AuditEntry { Time = DateTime.Now, Username = username, Action = action };
            Audit.Add(entry);
            string line = string.Join("|", new[] { entry.Time.ToString(DateFormat, Inv), Clean(username), Clean(action) });
            File.AppendAllText(FilePath("audit.txt"), line + Environment.NewLine, Encoding.UTF8);
        }

        public static string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes("slacbucks:" + password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static Account FindAccount(string username)
        {
            return Accounts.FirstOrDefault(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase));
        }

        public static Account Authenticate(string username, string password)
        {
            Account account = FindAccount(username);
            if (account == null || !account.Active) return null;
            return account.PasswordHash == Hash(password) ? account : null;
        }

        public static MenuItem FindMenuItem(int id)
        {
            return Menu.FirstOrDefault(m => m.Id == id);
        }

        public static InventoryItem FindInventory(string name)
        {
            return Inventory.FirstOrDefault(i => string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public static int NextMenuId()
        {
            return Menu.Count == 0 ? 1 : Menu.Max(m => m.Id) + 1;
        }

        public static int NextInventoryId()
        {
            return Inventory.Count == 0 ? 1 : Inventory.Max(i => i.Id) + 1;
        }

        public static string RecipeError(string recipe)
        {
            if (string.IsNullOrEmpty(recipe)) return null;
            foreach (string part in recipe.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] pair = part.Split(':');
                decimal amount;
                if (pair.Length != 2 || pair[0].Trim().Length == 0 || !decimal.TryParse(pair[1].Trim(), NumberStyles.Any, Inv, out amount))
                {
                    return "\"" + part.Trim() + "\" should look like Ingredient:Amount";
                }
            }
            return null;
        }

        public static Dictionary<string, decimal> RecipeFor(MenuItem item, string size)
        {
            Dictionary<string, decimal> result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            if (item == null || string.IsNullOrEmpty(item.Recipe)) return result;
            bool upsize = size == "Upsize";
            foreach (string part in item.Recipe.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] pair = part.Split(':');
                if (pair.Length != 2) continue;
                string name = pair[0].Trim();
                decimal amount;
                if (!decimal.TryParse(pair[1].Trim(), NumberStyles.Any, Inv, out amount)) continue;
                if (name == "CUP_HOT") name = upsize ? "Hot Cup 16oz" : "Hot Cup 12oz";
                else if (name == "CUP_COLD") name = upsize ? "Cold Cup 22oz" : "Cold Cup 16oz";
                else if (upsize) amount = Math.Round(amount * 1.3m, 2);
                decimal existing;
                result.TryGetValue(name, out existing);
                result[name] = existing + amount;
            }
            return result;
        }

        public static List<OrderLine> ToLines(IEnumerable<CartItem> cart)
        {
            return cart.Select(c => new OrderLine
            {
                MenuItemId = c.Item.Id,
                Name = c.Item.Name,
                Size = c.Item.HasSizes ? c.Size : "",
                AddOnIds = c.AddOns.Select(a => a.Id).ToList(),
                AddOnNames = string.Join(", ", c.AddOns.Select(a => a.Name).ToArray()),
                Quantity = c.Quantity,
                UnitPrice = c.UnitPrice
            }).ToList();
        }

        public static Dictionary<string, decimal> Requirements(IEnumerable<OrderLine> lines)
        {
            Dictionary<string, decimal> total = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (OrderLine line in lines)
            {
                List<Dictionary<string, decimal>> parts = new List<Dictionary<string, decimal>>();
                parts.Add(RecipeFor(FindMenuItem(line.MenuItemId), line.Size));
                foreach (int addOnId in line.AddOnIds) parts.Add(RecipeFor(FindMenuItem(addOnId), ""));
                foreach (Dictionary<string, decimal> recipe in parts)
                {
                    foreach (KeyValuePair<string, decimal> pair in recipe)
                    {
                        decimal existing;
                        total.TryGetValue(pair.Key, out existing);
                        total[pair.Key] = existing + pair.Value * line.Quantity;
                    }
                }
            }
            return total;
        }

        public static string CheckStock(IEnumerable<CartItem> cart)
        {
            List<string> problems = new List<string>();
            foreach (KeyValuePair<string, decimal> need in Requirements(ToLines(cart)))
            {
                InventoryItem stock = FindInventory(need.Key);
                if (stock != null && stock.Stock < need.Value)
                {
                    problems.Add("• " + stock.Name + " (needed " + need.Value.ToString("0.##") + " " + stock.Unit + ", only " + stock.Stock.ToString("0.##") + " left)");
                }
            }
            return problems.Count == 0 ? null : string.Join(Environment.NewLine, problems.ToArray());
        }

        public static bool CanMake(MenuItem item)
        {
            if (!item.Available) return false;
            foreach (KeyValuePair<string, decimal> need in RecipeFor(item, item.HasSizes ? "Regular" : ""))
            {
                InventoryItem stock = FindInventory(need.Key);
                if (stock != null && stock.Stock < need.Value) return false;
            }
            return true;
        }

        private static void ApplyInventory(Dictionary<string, decimal> amounts, int direction)
        {
            foreach (KeyValuePair<string, decimal> pair in amounts)
            {
                InventoryItem stock = FindInventory(pair.Key);
                if (stock == null) continue;
                stock.Stock = Math.Max(0, stock.Stock + pair.Value * direction);
            }
        }

        private static Dictionary<string, decimal> OrderUsage(Order order)
        {
            Dictionary<string, decimal> usage = Requirements(order.Lines);
            if (order.DiningType == "Take Out")
            {
                decimal bags;
                usage.TryGetValue("Paper Bag", out bags);
                usage["Paper Bag"] = bags + 1;
            }
            return usage;
        }

        public static Order PlaceOrder(List<CartItem> cart, string diningType, string paymentMethod)
        {
            Order order = new Order
            {
                OrderNo = Orders.Count == 0 ? 1001 : Orders.Max(o => o.OrderNo) + 1,
                Date = DateTime.Now,
                DiningType = diningType,
                PaymentMethod = paymentMethod,
                PaymentStatus = paymentMethod == "Cash" ? "Pay at Counter" : "Paid",
                Status = OrderStatus.Pending,
                Lines = ToLines(cart)
            };
            ApplyInventory(OrderUsage(order), -1);
            Orders.Add(order);
            SaveOrders();
            SaveInventory();
            Log("kiosk", "Order #" + order.OrderNo + " placed (" + order.DiningType + ", " + order.PaymentMethod + ", " + Theme.Money(order.Total) + ")");
            return order;
        }

        public static void UpdateOrderStatus(Order order, string status, string username)
        {
            if (order.Status == OrderStatus.Cancelled) return;
            if (status == OrderStatus.Cancelled)
            {
                ApplyInventory(OrderUsage(order), 1);
                SaveInventory();
            }
            if (status == OrderStatus.Completed) order.PaymentStatus = "Paid";
            order.Status = status;
            SaveOrders();
            Log(username, "Order #" + order.OrderNo + " marked as " + status);
        }

        public static decimal Income(DateTime from, DateTime to)
        {
            return Orders.Where(o => o.Status != OrderStatus.Cancelled && o.Date >= from && o.Date < to).Sum(o => o.Total);
        }

        public static int LowStockCount()
        {
            return Inventory.Count(i => i.Stock <= i.ReorderLevel);
        }

        public static string Backup()
        {
            string name = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", Inv);
            string target = Path.Combine(BackupFolder, name);
            Directory.CreateDirectory(target);
            foreach (string file in Directory.GetFiles(DataFolder, "*.txt"))
            {
                File.Copy(file, Path.Combine(target, Path.GetFileName(file)), true);
            }
            return name;
        }

        public static List<string> ListBackups()
        {
            if (!Directory.Exists(BackupFolder)) return new List<string>();
            return Directory.GetDirectories(BackupFolder)
                .Select(d => Path.GetFileName(d))
                .OrderByDescending(n => n)
                .ToList();
        }

        public static void Restore(string backupName)
        {
            string source = Path.Combine(BackupFolder, backupName);
            foreach (string file in Directory.GetFiles(source, "*.txt"))
            {
                File.Copy(file, Path.Combine(DataFolder, Path.GetFileName(file)), true);
            }
            LoadSettings();
            LoadAccounts();
            LoadMenu();
            LoadInventory();
            LoadOrders();
            LoadAudit();
            Icons.ClearCache();
        }
    }
}
