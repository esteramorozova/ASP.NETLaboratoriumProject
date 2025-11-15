using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class PostController : Controller
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    // GET
    public IActionResult Index()
    {
        return View(_postService.GetPosts());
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
        // zapisanie obiektu
        _postService.AddPost(model);
        return RedirectToAction("Index"); // przejdz do listy obiektow
    }

    public IActionResult Details(int id)
    {
        var post = _postService.GetContactById(id);
        if (post != null)
        {
            return View(post);
        }
        else
        {
            return NotFound();
        }
    }
    
    public IActionResult Edit(int id)
    {
        var post = _postService.GetContactById(id);
        if (post != null)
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
        if (!_postService.UpdatePost(model))
        {
            return NotFound();
        }
        return RedirectToAction("Index");        // przejdz do listy obiektow
    }

    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var post = _postService.GetContactById(id);
        if (post != null)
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
        if (!_postService.DeletePostById(id))
        {
            return NotFound();
        }
        return RedirectToAction("Index");
    }
    
}
