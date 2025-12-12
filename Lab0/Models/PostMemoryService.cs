using System.Linq;

namespace Lab0.Models;

public class PostMemoryService: IPostService
{
    public (PostListViewModel, bool) GetPage(int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var ordered = posts.Values.OrderBy(p => p.Id).ToList();
        var total = ordered.Count;
        var items = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        var vm = new PostListViewModel
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
        return (vm, true);
    }
    
    private Dictionary<int, Post> posts = new()
    {
        { 1, new Post { Id = 1, Content = "ala ma kota", Author = "ewa", CategoryId = 1 } },
        { 2, new Post { Id = 2, Content = "ania ma psa", Author = "eryk", CategoryId = 1 } },
    };
    
    private int i = 2;
    
    
    public List<Post> GetPosts()
    {
        return posts.Values.ToList();
    }

    public void AddPost(Post post)
    {
        posts.Add(++i, post);
    }

    public bool UpdatePost(Post post)
    {
        if (posts.ContainsKey(post.Id))
        {
            posts[post.Id] = post;
            return true;
        }
        return false;
    }

    public bool DeletePostById(int id)
    {
        if (posts.ContainsKey(id))
        {
            posts.Remove(id);
            return true;
        }
        return false;
    }

    public Post? GetPostById(int id)
    {
        if (posts.ContainsKey(id))
        {
            return posts[id];
        }
        return null;
    }
}