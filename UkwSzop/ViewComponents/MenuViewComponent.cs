using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UkwSzop.DAL;
using UkwSzop.Infrastructures;

namespace UkwSzop.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        FilmsContext db;
        ICartManager cartManager;

        public MenuViewComponent(FilmsContext db, ICartManager cartManager)
        {
            this.db = db;
            this.cartManager = cartManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.CartQuantity = cartManager.GetCartQuantity(HttpContext.Session);
            var categories = await db.Categories.ToListAsync();

            return View("_Menu", categories);
        }
    }
}
