using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace Lab0.Models;

public class PostDbService(AppDbContext context, ILogger<PostDbService> logger) : IPostService
{
   
    public (PostListViewModel, bool) GetPage(int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = context.Posts.Include(p => p.Category).OrderBy(p => p.Id);
        var total = query.Count();
        var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        var vm = new PostListViewModel
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
        return (vm, true);
    }
    
    
    public List<Post> GetPosts()
    {
        return context.Posts.Include(p => p.Category).ToList();
    }

    public void AddPost(Post post)
    {
        context.Posts.Add(post);
        context.SaveChanges();
    }

    public bool UpdatePost(Post post)
    {
        try
        {
            context.Posts.Update(post);
            context.SaveChanges();
        }
        catch (DbUpdateConcurrencyException e)
        {
            logger.LogError(e.Message);
            return false;
        }
        
        return true;
    }

    public bool DeletePostById(int id)
    {
        var deleted = context.Posts.Find(id);
        if (deleted == null)
        {
            return false;
        }
        context.Posts.Remove(deleted);
        context.SaveChanges();
        return true;
    }

    public Post? GetPostById(int id)
    {
        return context.Posts.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
    }
}
