using Lab0.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab0.Controllers;

public class PostController(IPostService service, ICategoryService categoryService) : Controller
{
    // GET
    /*public IActionResult Index()
    {
        return View(service.GetPosts());
    }
    */
    
    // Controllers/PostController.cs (fragment)
    public IActionResult Index(int page = 1, int pageSize = 10)
    {
        var (vm, ok) = service.GetPage(page, pageSize);
        if (!ok) return NotFound(); // lub inna obsługa błędu
        return View(vm);
    }

    [HttpGet] //wywietlenie formularza dodania obiektu
    public IActionResult Create()
    {
        LoadCategories();
        return View();
    }

    [HttpPost] //odbior danych obiektu i zapisanie do bazy
    public IActionResult Create(Post model)
    {
        if (!ModelState.IsValid)
        {
            LoadCategories(model.CategoryId);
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
            LoadCategories(post.CategoryId);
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
            LoadCategories(model.CategoryId);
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
            LoadCategories(post.CategoryId);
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
    
    private void LoadCategories(int? selected = null)
    {
        var categories = categoryService.GetAll();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selected);
    }
    
    
}
