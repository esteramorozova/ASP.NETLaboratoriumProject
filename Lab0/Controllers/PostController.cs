using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class PostController : Controller
{
    private static Dictionary<int, Post> posts = new()
    {
        { 1, new Post { Id = 1, Content = "ala ma kota", Author = "ewa" } },
        { 2, new Post { Id = 2, Content = "ania ma psa", Author = "eryk" } },
    };


private static int i = 2;
    // GET
    public IActionResult Index()
    {
        return View(posts.Values.ToList());
    }

    [HttpGet] //wywietlenie formularza dodania obiektu
    public IActionResult Edit(int id)
    {
        if (posts.ContainsKey(id))
        {
            return View(posts[id]);
        }
        else
        {
            return NotFound();
        }

    }

    [HttpPost]    //odbior danych obiektu i zapisanie do bazy
    public IActionResult Edit(Post model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        //  aktualizacja obiektu 
        posts[model.Id] = model;
        return RedirectToAction("Index");        // przejdz do listy obiektow
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        if (posts.ContainsKey(id))
        {
            return View(posts[id]);
        }
        else
        {
            return NotFound();
        }
    }

    [HttpPost]
    public IActionResult DeleteConfirm(int id)
    {
        posts.Remove(id);
        return RedirectToAction("Index");
    }
    

}
    