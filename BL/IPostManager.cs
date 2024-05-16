using IA.Domain;

namespace IA.BL;

public interface IPostManager
{
    Post AddPost(string text, DateTime? creationDate = null);
    IEnumerable<Post> GetPostsByFlow(int flowId);
}