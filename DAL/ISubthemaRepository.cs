using IA.Domain;

namespace IA.DAL;

public interface ISubthemaRepository
{
    public IQueryable<Subtheme> ReadAllSubthemas();

    public Subtheme ReadSubthema(int id);

    public Subtheme CreateSubthema(Subtheme entity);

    public void UpdateSubthema(Subtheme entity);

    public void DeleteSubthema(int id);
}