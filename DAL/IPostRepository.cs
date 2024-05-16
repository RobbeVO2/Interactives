using IA.Domain;

namespace IA.DAL;

public interface IPostRepository
{
    Post CreatePost(Post post);
    IEnumerable<Post> ReadPostsByFlow(int flowId);
}