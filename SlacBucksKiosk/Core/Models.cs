using System;
using System.Collections.Generic;
using System.Linq;

namespace SlacBucksKiosk
{
    public static class Categories
    {
        public const string HotDrinks = "Hot Drinks";
        public const string IcedDrinks = "Iced Drinks";
        public const string CoffeeFrappe = "Coffee-Based Frappuccino";
        public const string CreamFrappe = "Cream-Based Frappuccino";
        public const string Pastries = "Pastries";
        public const string Sandwiches = "Sandwiches";
        public const string Cakes = "Cakes";
        public const string AddOns = "Add ons";

        public static readonly string[] All = { HotDrinks, IcedDrinks, CoffeeFrappe, CreamFrappe, Pastries, Sandwiches, Cakes, AddOns };

        public static bool IsDrink(string category)
        {
            return category == HotDrinks || category == IcedDrinks || category == CoffeeFrappe || category == CreamFrappe;
        }
    }

    public static class InventoryCategories
    {
        public static readonly string[] All = { "Coffee & Tea", "Dairy & Milk", "Syrups & Sauces", "Toppings", "Packaging", "Pastries", "Sandwiches", "Cakes", "Others" };
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string SuperAdmin = "Super Admin";
    }

    public static class OrderStatus
    {
        public const string Pending = "Pending";
        public const string Preparing = "Preparing";
        public const string Ready = "Ready";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
    }

    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal RegularPrice { get; set; }
        public decimal UpsizePrice { get; set; }
        public bool HasSizes { get; set; }
        public bool Available { get; set; }
        public string Recipe { get; set; }
        public string Description { get; set; }

        public MenuItem()
        {
            Name = "";
            Category = "";
            Recipe = "";
            Description = "";
            Available = true;
        }
    }

    public class CartItem
    {
        public MenuItem Item { get; set; }
        public string Size { get; set; }
        public List<MenuItem> AddOns { get; set; }
        public int Quantity { get; set; }

        public CartItem()
        {
            Size = "";
            AddOns = new List<MenuItem>();
            Quantity = 1;
        }

        public decimal BasePrice
        {
            get { return Size == "Upsize" ? Item.UpsizePrice : Item.RegularPrice; }
        }

        public decimal UnitPrice
        {
            get { return BasePrice + AddOns.Sum(a => a.RegularPrice); }
        }

        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }

        public string DisplayName
        {
            get { return Item.HasSizes ? Item.Name + " (" + Size + ")" : Item.Name; }
        }

        public string AddOnText
        {
            get { return AddOns.Count == 0 ? "" : "+ " + string.Join(", ", AddOns.Select(a => a.Name).ToArray()); }
        }

        public bool SameChoiceAs(CartItem other)
        {
            if (other.Item.Id != Item.Id || other.Size != Size) return false;
            List<int> mine = AddOns.Select(a => a.Id).OrderBy(i => i).ToList();
            List<int> theirs = other.AddOns.Select(a => a.Id).OrderBy(i => i).ToList();
            return mine.SequenceEqual(theirs);
        }
    }

    public class OrderLine
    {
        public int MenuItemId { get; set; }
        public string Name { get; set; }
        public string Size { get; set; }
        public List<int> AddOnIds { get; set; }
        public string AddOnNames { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderLine()
        {
            Name = "";
            Size = "";
            AddOnIds = new List<int>();
            AddOnNames = "";
        }

        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }

        public string DisplayName
        {
            get { return string.IsNullOrEmpty(Size) ? Name : Name + " (" + Size + ")"; }
        }
    }

    public class Order
    {
        public int OrderNo { get; set; }
        public DateTime Date { get; set; }
        public string DiningType { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public List<OrderLine> Lines { get; set; }

        public Order()
        {
            DiningType = "";
            PaymentMethod = "";
            PaymentStatus = "";
            Status = OrderStatus.Pending;
            Lines = new List<OrderLine>();
        }

        public decimal Total
        {
            get { return Lines.Sum(l => l.LineTotal); }
        }

        public int ItemCount
        {
            get { return Lines.Sum(l => l.Quantity); }
        }
    }

    public class InventoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Unit { get; set; }
        public decimal Stock { get; set; }
        public decimal ReorderLevel { get; set; }

        public string Status
        {
            get
            {
                if (Stock <= 0) return "Out of Stock";
                if (Stock <= ReorderLevel) return "Low Stock";
                return "In Stock";
            }
        }
    }

    public class Account
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool Active { get; set; }
    }

    public class AuditEntry
    {
        public DateTime Time { get; set; }
        public string Username { get; set; }
        public string Action { get; set; }
    }

    public class AppSettings
    {
        public string ShopName { get; set; }
        public string Tagline { get; set; }
        public int ResetSeconds { get; set; }
        public bool AutoPrint { get; set; }
        public bool KioskEnabled { get; set; }
        public bool AdminPermission { get; set; }

        public AppSettings()
        {
            ShopName = "SLAC BUCKS";
            Tagline = "COFFEE • DESSERTS • GOOD VIBES";
            ResetSeconds = 15;
            AutoPrint = false;
            KioskEnabled = true;
            AdminPermission = true;
        }
    }
}
