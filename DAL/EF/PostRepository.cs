using IA.Domain;

namespace IA.DAL.EF;

public class PostRepository : IPostRepository
{
    private readonly IaDbContext _ctx;

    public PostRepository(IaDbContext ctx)
    {
        _ctx = ctx;
    }

    public Post CreatePost(Post post)
    {
        return _ctx.Posts.Add(post).Entity;
    }

    public IEnumerable<Post> ReadPostsByFlow(int flowId)
    {
        return _ctx.Posts.Where(p => p.Flow.Id == flowId);
    }
}