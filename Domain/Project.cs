namespace IA.Domain;

public class Project
{
    public int ProjectId { get; set; }
    public string Name { get; set; } 
    public bool IsActive { get; set; } 
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Description { get; set; }
    
    
    public ICollection<Subthema> Subthemas { get; set; } 
    public ICollection<Flow> Flows { get; set; } 
   
}
