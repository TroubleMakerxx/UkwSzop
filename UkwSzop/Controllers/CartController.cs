using Microsoft.AspNetCore.Mvc;
using UkwSzop.DAL;
using UkwSzop.Infrastructures;

namespace UkwSzop.Controllers
{
    public class CartController : Controller
    {
        FilmsContext db;
        ICartManager cartManager;

        public CartController(FilmsContext db, ICartManager cartManager)
        {
            this.db = db;
            this.cartManager = cartManager;
        }

        public IActionResult Index()
        {
            var cart = cartManager.GetItems(HttpContext.Session);
            ViewBag.TotalPrice = cartManager.GetCartValue(HttpContext.Session);

            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            cartManager.AddToCart(HttpContext.Session, db, id);

            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            cartManager.RemoveFromCart(HttpContext.Session, id);

            return RedirectToAction("Index");
        }
    }
}
