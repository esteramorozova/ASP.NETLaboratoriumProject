using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class PostController(IPostService service) : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(service.GetPosts());
    }

    [HttpGet] //wywietlenie formularza dodania obiektu
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost] //odbior danych obiektu i zapisanie do bazy
    public IActionResult Create(Post model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        service.AddPost(model);
        return RedirectToAction("Index"); // przejdz do listy obiektow
    }

    public IActionResult Details(int id)
    {
        var post = service.GetPostById(id);
        if (post is not null)
        {
            return View(post);
        }
        else
        {
            return NotFound();
        }
    }
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var post = service.GetPostById(id);
        if (post is not null)
        {
            return View(post);
        }
        else
        {
            return NotFound();
        }

    }
    [HttpPost]    
    public IActionResult Edit(Post model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        //  aktualizacja obiektu 
        service.UpdatePost(model);
        return RedirectToAction("Index");        // przejdz do listy obiektow
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var post = service.GetPostById(id);
        if (post is not null)
        {
            return View(post);
        }
        else
        {
            return NotFound();
        }
    }

    [HttpPost]
    public IActionResult DeleteConfirm(int id)
    {
        service.DeletePostById(id);
        return RedirectToAction("Index");
    }
    
    
}
