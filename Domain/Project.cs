namespace IA.Domain;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } 
    public bool IsActive { get; set; } 
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Description { get; set; }
    
    
    public ICollection<Flow> Flows { get; set; }

    public Project()
    {
        EndDate = null;
    }
}
