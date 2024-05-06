using IA.Domain;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class FlowRepository : IFlowRepository
{
    private readonly IaDbContext _context;
    
    public FlowRepository(IaDbContext context)
    {
        _context = context;
    }
    public void UpdateFlow(int flowId, Flow entity)
    {
        var existingFlow = _context.Flows.Find(flowId);

        if (existingFlow != null)
        {
            existingFlow.Name = entity.Name;
            existingFlow.FlowType = entity.FlowType;
        }
    }

    public IQueryable<Flow> ReadAllFlows()
    {
        return _context.Flows;
    }

    public Flow ReadFlow(int id)
    {
        return _context.Flows.FirstOrDefault(f => f.Id == id);
    }

    public Flow CreateFlow(Flow entity)
    {
        var dbFlow = _context.Flows.Add(entity);
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
        return dbFlow.Entity;
    }    

    public void UpdateFlow(Flow entity)
    {
        var existingFlow = ReadFlow(entity.Id);

        if (existingFlow == null)
        {
            return;
        }

        var entityProperties = typeof(Flow).GetProperties();

        foreach (var prop in entityProperties)
        {
            if (prop.Name == "Id") continue;
            var updatedValue = prop.GetValue(entity);

            prop.SetValue(existingFlow, updatedValue);
        }
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public void DeleteFlow(int id)
    {
        _context.Flows.Remove(ReadFlow(id));
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public Flow ReadFlowWithSubThemesAndQuestions(int id)
    {
        return _context.Flows.Include(f => f.Subthemes).ThenInclude(s => s.Questions).FirstOrDefault(f => f.Id == id);
    }

    public IQueryable<Flow> ReadFlowsOfCompany(string company)
    {
        return _context.Flows
            .Where(f => f.Project.OwnerCompany == company);
    }
}