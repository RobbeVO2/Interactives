using IA.Domain;

namespace IA.BL;

public interface ISubthemaManager
{
    Subtheme GetSubthema(int id);
    
    IQueryable<Subtheme> GetAllSubthemas();
    
    void AddSubthema(Subtheme subtheme);
    
    void UpdateSubthema(Subtheme subtheme);
    
    void DeleteSubthema(int id);
}