using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class PostManager : IPostManager
{
    private readonly IPostRepository _repo;

    public PostManager(IPostRepository repo)
    {
        _repo = repo;
    }

    public Post AddPost(string text, DateTime? creationDate = null)
    {
        if (creationDate == null)
        {
            creationDate = DateTime.Now;
        }
        var suggestion = new Post { Content = text, CreatedOn = (DateTime) creationDate};
        return _repo.CreatePost(suggestion);
    }

    public IEnumerable<Post> GetPostsByFlow(int flowId)
    {
        return _repo.ReadPostsByFlow(flowId);
    }
}