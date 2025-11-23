using Microsoft.EntityFrameworkCore;
namespace Lab0.Models;

public class PostDbService(AppDbContext context, ILogger<PostDbService> logger) : IPostService
{
    public List<Post> GetPosts()
    {
        return context.Posts.ToList();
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
        var post = context.Posts.Find(id);
        return post;
    }
}
