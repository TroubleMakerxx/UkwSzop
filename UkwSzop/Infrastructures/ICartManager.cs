using UkwSzop.DAL;

namespace UkwSzop.Infrastructures
{
    public interface ICartManager
    {
        List<CartItem> GetItems(ISession session);
        void AddToCart(ISession session, FilmsContext db, int filmId);
        int RemoveFromCart(ISession session, int id);
        decimal GetCartValue(ISession session);
        int GetCartQuantity(ISession session);
    }
}
