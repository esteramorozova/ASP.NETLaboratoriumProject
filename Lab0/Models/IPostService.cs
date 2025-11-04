namespace Lab0.Models;

public interface IPostService
{
    List<Post> GetPosts();
    void AddPost(Post post);
    bool UpdatePost(Post post);
    bool DeletePostById(int id);
    Post? GetContactById(int id);
}