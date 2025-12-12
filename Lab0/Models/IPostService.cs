namespace Lab0.Models;

public interface IPostService
{
    (PostListViewModel PagedPosts, bool Success) GetPage(int page, int pageSize);
    
    List<Post> GetPosts();
    void AddPost(Post post);
    bool UpdatePost(Post post);
    bool DeletePostById(int id);
    Post? GetPostById(int id);
}