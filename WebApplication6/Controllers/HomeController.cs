using Microsoft.AspNetCore.Mvc;
using WebApplication6.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication6.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var firstRoom = _db.ChatRooms.FirstOrDefault();
            if (firstRoom == null)
                return RedirectToAction("Index", "ChatRoom");

            return RedirectToAction("Chat", "ChatRoom", new { id = firstRoom.Id });
        }
    }
}
