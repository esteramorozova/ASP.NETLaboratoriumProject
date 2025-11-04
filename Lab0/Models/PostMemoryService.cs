namespace Lab0.Models;

public class PostMemoryService: IPostService
{
    private Dictionary<int, Post> posts = new()
    {
        { 1, new Post { Id = 1, Content = "ala ma kota", Author = "ewa" } },
        { 2, new Post { Id = 2, Content = "ania ma psa", Author = "eryk" } },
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

    public Post? GetContactById(int id)
    {
        if (posts.ContainsKey(id))
        {
            return posts[id];
        }
        return null;
    }
}