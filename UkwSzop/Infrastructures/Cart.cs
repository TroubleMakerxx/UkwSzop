using UkwSzop.DAL;

namespace UkwSzop.Infrastructures
{
    public class Cart : ICartManager
    {
        public const string SessionKey = "CartSessionKey";

        public List<CartItem> GetItems(ISession session)
        {
            var cart = SessionHelper.GetObjectFromJson<List<CartItem>>(session, SessionKey);

            if (cart == null)
            {
                cart = new List<CartItem>();
            }

            return cart;
        }

        public void AddToCart(ISession session, FilmsContext db, int filmId)
        {
            var cart = GetItems(session);
            var existingFilm = cart.Find(i => i.Film.Id == filmId);

            if (existingFilm != null)
            {
                existingFilm.Quantity++;
                existingFilm.Value += existingFilm.Film.Price;
            }
            else
            {
                var filmFromDb = db.Films.Where(f => f.Id == filmId).FirstOrDefault();

                if (filmFromDb != null)
                {
                    var cartItem = new CartItem
                    {
                        Film = filmFromDb,
                        Quantity = 1,
                        Value = filmFromDb.Price
                    };

                    cart.Add(cartItem);
                }
            }

            SessionHelper.SetObjectAsJson(session, SessionKey, cart);
        }

        public int RemoveFromCart(ISession session, int id)
        {
            var cart = GetItems(session);
            var removedFilm = cart.Find(i => i.Film.Id == id);
            int quantity = 0;

            if (removedFilm == null)
            {
                return quantity;
            }

            if (removedFilm.Quantity > 1)
            {
                removedFilm.Quantity--;
                removedFilm.Value -= removedFilm.Film.Price;
                quantity = removedFilm.Quantity;
            }
            else
            {
                cart.Remove(removedFilm);
            }

            SessionHelper.SetObjectAsJson(session, SessionKey, cart);

            return quantity;
        }

        public decimal GetCartValue(ISession session)
        {
            var cart = GetItems(session);
            return cart.Sum(i => i.Value);
        }

        public int GetCartQuantity(ISession session)
        {
            var cart = GetItems(session);
            return cart.Sum(i => i.Quantity);
        }
    }
}
