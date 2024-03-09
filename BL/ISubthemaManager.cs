using IA.Domain;

namespace IA.BL;

public interface ISubthemaManager
{
    Subthema GetSubthema(int id);
    
    IQueryable<Subthema> GetAllSubthemas();
    
    void AddSubthema(Subthema subthema);
    
    void UpdateSubthema(Subthema subthema);
    
    void DeleteSubthema(int id);
}