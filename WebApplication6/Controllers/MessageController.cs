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

    // GET: /Message
    public IActionResult Index()
    {
        var messages = _db.Messages
            .Include(m => m.User)
            .Include(m => m.ChatRoom)
            .ToList();

        return View(messages);
    }

    // GET: /Message/Create
    public IActionResult Create()
    {
        ViewBag.UserId = new SelectList(_db.Users, "Id", "Username");
        ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name");
        return View();
    }

    // POST: /Message/Create
    [HttpPost]
    public IActionResult Create(Message message)
    {
        if (ModelState.IsValid)
        {
            message.SentAt = DateTime.Now;
            _db.Messages.Add(message);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.UserId = new SelectList(_db.Users, "Id", "Username", message.UserId);
        ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name", message.ChatRoomId);

        return View(message);
    }

    // GET: /Message/Edit/5
    public IActionResult Edit(int id)
    {
        var msg = _db.Messages.Find(id);
        if (msg == null) return NotFound();

        ViewBag.UserId = new SelectList(_db.Users, "Id", "Username", msg.UserId);
        ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name", msg.ChatRoomId);

        return View(msg);
    }

    // POST: /Message/Edit
    [HttpPost]
    public IActionResult Edit(Message message)
    {
        if (ModelState.IsValid)
        {
            _db.Update(message);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.UserId = new SelectList(_db.Users, "Id", "Username", message.UserId);
        ViewBag.ChatRoomId = new SelectList(_db.ChatRooms, "Id", "Name", message.ChatRoomId);

        return View(message);
    }

    // GET: /Message/Delete/5
    public IActionResult Delete(int id)
    {
        var msg = _db.Messages
            .Include(m => m.User)
            .Include(m => m.ChatRoom)
            .FirstOrDefault(m => m.Id == id);

        if (msg == null) return NotFound();

        return View(msg);
    }

    // POST: /Message/Delete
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
