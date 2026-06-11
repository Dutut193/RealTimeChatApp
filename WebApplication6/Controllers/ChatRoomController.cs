using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class ChatRoomController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ChatRoomController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /ChatRoom
        public IActionResult Index()
        {
            var rooms = _db.ChatRooms.ToList();
            return View(rooms);
        }

        // GET: /ChatRoom/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /ChatRoom/Create
        [HttpPost]
        public IActionResult Create(ChatRoom room)
        {
            if (!ModelState.IsValid)
                return View(room);

            _db.ChatRooms.Add(room);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /ChatRoom/Chat/5
        public IActionResult Chat(int id)
        {
            var room = _db.ChatRooms
                .Include(r => r.Messages)
                .ThenInclude(m => m.User)
                .FirstOrDefault(r => r.Id == id);

            if (room == null)
                return NotFound();

            ViewBag.Rooms = _db.ChatRooms.ToList(); 
            return View(room);
        }


        // GET: /ChatRoom/Edit/5
        public IActionResult Edit(int id)
        {
            var room = _db.ChatRooms.Find(id);
            if (room == null) return NotFound();

            return View(room);
        }

        // POST: /ChatRoom/Edit
        [HttpPost]
        public IActionResult Edit(ChatRoom room)
        {
            if (ModelState.IsValid)
            {
                _db.Update(room);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(room);
        }

        // GET: /ChatRoom/Delete/5
        public IActionResult Delete(int id)
        {
            var room = _db.ChatRooms.Find(id);
            if (room == null) return NotFound();

            return View(room);
        }

        // POST: /ChatRoom/Delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var room = _db.ChatRooms.Find(id);
            if (room == null) return NotFound();

            _db.ChatRooms.Remove(room);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
