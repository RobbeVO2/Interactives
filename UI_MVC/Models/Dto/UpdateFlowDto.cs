using IA.Domain.Question;

namespace UI_MVC.Models.Dto;

public class UpdateFlowDto
{
    public string Name { get; set; }
    
    public FlowType FlowType { get; set; }
}