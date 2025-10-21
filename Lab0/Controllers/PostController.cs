using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class PostController : Controller
{
    static private Dictionary<int, Post> posts = new();

    private static int i = 0;
    // GET
    public IActionResult Index()
    {
        return View(posts.Values.ToList());
    }

    [HttpGet]    //wywietlenie formularza dodania obiektu
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]    //odbior danych obiektu i zapisanie do bazy
    public IActionResult Create(Post model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        //  zapisanie obiektu 
        model.Id = ++i;
        posts.Add(model.Id, model);
        return RedirectToAction("Index");        // przejdz do listy obiektow
    }
}