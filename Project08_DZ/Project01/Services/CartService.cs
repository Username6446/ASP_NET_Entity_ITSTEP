using Project01.Extensions;
using Project01.ViewModels;

namespace Project01.Services
{
    public static class CartService
    {
        private static readonly string key = "dcFaYORaMDOAfX5d1E5bGPaze8JMIHQD";

        public static List<CartItemVM> GetItems(ISession session)
        {
            return session.Get<List<CartItemVM>>(key) ?? [];
        }

        public static void AddToCart(ISession session, int productId)
        {
            if (!IsInCart(session, productId))
            {
                var items = GetItems(session);
                var newItem = new CartItemVM
                {
                    ProductId = productId,
                    Count = 1
                };
                items.Add(newItem);
                session.Set(key, items);
            }
        }

        public static void RemoveFromCart(ISession session, int productId)
        {
            var items = GetItems(session);
            items = items.Where(i => i.ProductId != productId).ToList();
            session.Set(key, items);
        }

        public static void Increase(ISession session, int productId, int maxCount)
        {
            var items = GetItems(session);
            var item = items.FirstOrDefault(i => i.ProductId == productId);

            if (item != null && item.Count < maxCount)
            {
                item.Count++;
                session.Set(key, items);
            }
        }

        public static void Decrease(ISession session, int productId)
        {
            var items = GetItems(session);
            var item = items.FirstOrDefault(i => i.ProductId == productId);

            if (item == null)
            {
                return;
            }

            item.Count--;

            if (item.Count <= 0)
            {
                items.Remove(item);
            }

            session.Set(key, items);
        }

        public static bool IsInCart(ISession session, int productId)
        {
            return GetItems(session).Any(i => i.ProductId == productId);
        }

        public static int Count(ISession session)
        {
            return GetItems(session).Sum(i => i.Count);
        }
    }
}
