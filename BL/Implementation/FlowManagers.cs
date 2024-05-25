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
        if (id != null)
        {
            var flowId = (int)id;
            return _flowRepository.ReadFlow(flowId);
        }
        return null;

    }

    public  IEnumerable<Flow> GetAllFlows()
    {
        return _flowRepository.ReadAllFlows();
    }
    
    public Flow AddFlow(string name, FlowType type)
    { 
        var flow = new Flow {Name = name, FlowType = type};
       return _flowRepository.CreateFlow(flow);
    }

    public Flow AddFlow(string name, FlowType type, Project project)
    {
        var flow = new Flow
        {
            Name = name, FlowType = type, Project = project
        };
        return _flowRepository.CreateFlow(flow);
    }

    public Flow AddFlowWithSubThemes(string name, FlowType type, IEnumerable<Subtheme> subthemes)
    {
        var flow = new Flow {Name = name, FlowType = type, Subthemes = subthemes};
        return _flowRepository.CreateFlow(flow);
    }

    public void UpdateFlow(Flow flow)
    {
        _flowRepository.UpdateFlow(flow);
    }
    public void UpdateFlow(int flowId, string name, FlowType flowType)
    {
        var flow = new Flow {Name = name, FlowType = flowType};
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

    public  IEnumerable<Flow> GetFlowsOfCompany(string company)
    {
        return _flowRepository.ReadFlowsOfCompany(company);
    }

    public void LinkImageToFlow(string fileName, int flowId)
    {
        _flowRepository.LinkImageToFlow(fileName, flowId);
    }
}
