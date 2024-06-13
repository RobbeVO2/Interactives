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

        if (existingFlow == null) return;
        existingFlow.Name = entity.Name;
        existingFlow.FlowType = entity.FlowType;
    }

    public IEnumerable<Flow> ReadAllFlows()
    {
        return _context.Flows;
    }

    public Flow ReadFlow(int id)
    {
        return _context.Flows.SingleOrDefault(f => f.Id == id);
    }

    public Flow CreateFlow(Flow entity)
    {
        var dbFlow = _context.Flows.Add(entity);
        return dbFlow.Entity;
    }
    

    public void DeleteFlow(int id)
    {
        _context.Flows.Remove(ReadFlow(id));
    }

    public Flow ReadFlowWithSubThemesAndQuestions(int id)
    {
        return _context.Flows.Include(f => f.Subthemes).ThenInclude(s => s.Questions).SingleOrDefault(f => f.Id == id);
    }

    public IEnumerable<Flow> ReadFlowsOfCompany(string company)
    {
        return _context.Flows
            .Where(f => f.Project.OwnerCompany.Name == company);
    }

    public void LinkImageToFlow(string fileName, int flowId)
    {
        var flow = ReadFlow(flowId);
        flow.ImageName = fileName;
    }
    

    public Flow ReadFlowWithProject(int id)
    {
        return _context.Flows.Include(f => f.Project).SingleOrDefault(f => f.Id == id);
    }

    public void SwitchContactCollection(int flowId)
    {
        var flow = ReadFlow(flowId);
        if (flow.ContactCollection)
        {
            flow.ContactCollection = false;
        }
        else
        {
            flow.ContactCollection = true;
        }
    }

    public IEnumerable<Flow> ReadFlowsByProjectId(int projectId)
    {
        return _context.Flows.Where(f => f.Project.Id == projectId);
    }

    public IEnumerable<Flow> ReadFlowsBySubthemeId(int subthemeId)
    {
        return _context.Flows.Where(f => f.Subthemes.Any(s => s.Id == subthemeId));
    }
}