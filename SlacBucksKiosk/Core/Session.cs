using System.Collections.Generic;
using System.Linq;

namespace SlacBucksKiosk
{
    public static class Session
    {
        public static List<CartItem> Cart = new List<CartItem>();
        public static string DiningType = "Dine In";
        public static string LastCategory = Categories.HotDrinks;
        public static Order LastOrder;
        public static Account CurrentUser;

        public static int CartCount
        {
            get { return Cart.Sum(c => c.Quantity); }
        }

        public static decimal CartTotal
        {
            get { return Cart.Sum(c => c.LineTotal); }
        }

        public static bool IsSuperAdmin
        {
            get { return CurrentUser != null && CurrentUser.Role == Roles.SuperAdmin; }
        }

        public static bool CanEdit
        {
            get { return CurrentUser != null && (IsSuperAdmin || DataStore.Settings.AdminPermission); }
        }

        public static string UserName
        {
            get { return CurrentUser == null ? "unknown" : CurrentUser.Username; }
        }

        public static void AddToCart(CartItem item)
        {
            CartItem same = Cart.FirstOrDefault(c => c.SameChoiceAs(item));
            if (same != null) same.Quantity = System.Math.Min(20, same.Quantity + item.Quantity);
            else Cart.Add(item);
        }

        public static void ResetOrder()
        {
            Cart.Clear();
            DiningType = "Dine In";
            LastCategory = Categories.HotDrinks;
            LastOrder = null;
        }
    }
}
