using IA.Domain.Question;

namespace IA.Domain;

public class Flow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public FlowType FlowType { get; set; }
    public List<Subtheme> Subthemes { get; set;}
    public List<Session> Sessions { get; set; }
    public Project Project { get; set; }
    public IEnumerable<UserInfo> UserInfo { get; set; }
}
