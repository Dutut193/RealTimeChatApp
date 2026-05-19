using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Models;

public class UserController : Controller
{
    private readonly ApplicationDbContext _db;

    public UserController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: /User
    public IActionResult Index()
    {
        var users = _db.Users.ToList();
        return View(users);
    }

    // GET: /User/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /User/Create
    [HttpPost]
    public IActionResult Create(User user)
    {
        if (ModelState.IsValid)
        {
            _db.Users.Add(user);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(user);
    }

    // GET: /User/Edit/5
    public IActionResult Edit(int id)
    {
        var user = _db.Users.Find(id);
        if (user == null) return NotFound();

        return View(user);
    }

    // POST: /User/Edit
    [HttpPost]
    public IActionResult Edit(User user)
    {
        if (ModelState.IsValid)
        {
            _db.Update(user);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(user);
    }

    // GET: /User/Delete/5
    public IActionResult Delete(int id)
    {
        var user = _db.Users.Find(id);
        if (user == null) return NotFound();

        return View(user);
    }

    // POST: /User/Delete
    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var user = _db.Users.Find(id);
        if (user == null) return NotFound();

        _db.Users.Remove(user);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }
}
