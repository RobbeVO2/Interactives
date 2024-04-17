using IA.Domain.Question;

namespace IA.Domain;

public class Flow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public FlowType FlowType { get; set; }
    public IEnumerable<Subtheme> Subthemes { get; set;}
    public IEnumerable<Session> Sessions { get; set; }
    public Project Project { get; set; }
    public IEnumerable<UserInfo> UserInfo { get; set; }
}
