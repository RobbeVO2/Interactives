using System.ComponentModel.DataAnnotations;

namespace IA.Domain;

public class Participant
{
    [Key]
    public Guid Id { get; set; }
    
    public int? FlowId { get; set; }

    public UserInfo UserInfo { get; set; }
}