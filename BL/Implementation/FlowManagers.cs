using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class FlowManager : IFlowManager
{
    private readonly IFlowRepository _flowRepository;

    public FlowManager(IFlowRepository flowRepository)
    {
        _flowRepository = flowRepository;
    }

    public Flow GetFlow(int? id)
    {
        if (id == null) return null;
        var flowId = (int)id;
        return _flowRepository.ReadFlow(flowId);

    }

    public IEnumerable<Flow> GetAllFlows()
    {
        return _flowRepository.ReadAllFlows();
    }
    

    public Flow AddFlow(string name, FlowType type, Project project)
    {
        var flow = new Flow
        {
            Name = name, FlowType = type, Project = project
        };
        return _flowRepository.CreateFlow(flow);
    }
    

    public void UpdateFlow(int flowId, string name, FlowType flowType)
    {
        var flow = new Flow { Name = name, FlowType = flowType };
        _flowRepository.UpdateFlow(flowId, flow);
    }


    public void RemoveFlow(int id)
    {
        _flowRepository.DeleteFlow(id);
    }

    public Flow GetFlowWithProject(int id)
    {
        return _flowRepository.ReadFlowWithProject(id);
    }

    public Flow GetFlowWithSubThemesAndQuestions(int id)
    {
        return _flowRepository.ReadFlowWithSubThemesAndQuestions(id);
    }

    public IEnumerable<Flow> GetFlowsOfCompany(string company)
    {
        return _flowRepository.ReadFlowsOfCompany(company);
    }

    public void LinkImageToFlow(string fileName, int flowId)
    {
        _flowRepository.LinkImageToFlow(fileName, flowId);
    }

    public void SwitchContactCollection(int flowId)
    {
        _flowRepository.SwitchContactCollection(flowId);
    }

    public IEnumerable<Flow> GetFlowsByProjectId(int projectId)
    {
        return _flowRepository.ReadFlowsByProjectId(projectId);
    }

    public IEnumerable<Flow> GetFlowsBySubthemeId(int subthemeId)
    {
        return _flowRepository.ReadFlowsBySubthemeId(subthemeId).AsEnumerable();
    }
}