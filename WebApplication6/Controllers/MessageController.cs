using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Models;

public class MessageController : Controller
{
    private readonly ApplicationDbContext _db;

    public MessageController(ApplicationDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var messages = _db.Messages
            .Include(m => m.User)
            .Include(m => m.ChatRoom)
            .ToList();

        return View(messages);
    }

    public IActionResult Create()
    {
        ViewBag.UserId = new SelectList(_db.Users, "Id", "UserName");
        ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Message message)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.UserId = new SelectList(_db.Users, "Id", "UserName");
            ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name");
            return View(message);
        }

        message.SentAt = DateTime.Now;
        _db.Messages.Add(message);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var msg = _db.Messages.Find(id);
        if (msg == null) return NotFound();

        ViewBag.UserId = new SelectList(_db.Users, "Id", "UserName", msg.UserId);
        ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name", msg.ChatRoomId);

        return View(msg);
    }

    [HttpPost]
    public IActionResult Edit(Message message)
    {
        if (ModelState.IsValid)
        {
            _db.Update(message);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.UserId = new SelectList(_db.Users, "Id", "UserName", message.UserId);
        ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name", message.ChatRoomId);

        return View(message);
    }

    public IActionResult Delete(int id)
    {
        var msg = _db.Messages
            .Include(m => m.User)
            .Include(m => m.ChatRoom)
            .FirstOrDefault(m => m.Id == id);

        if (msg == null) return NotFound();

        return View(msg);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var msg = _db.Messages.Find(id);
        if (msg == null) return NotFound();

        _db.Messages.Remove(msg);
        _db.SaveChanges();

        return RedirectToAction("Index");
    }
}
