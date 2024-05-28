namespace UI_MVC.Models.Dto;
// ReSharper disable All
public class UpdateProjectDto
{
    public string Name { get; set; }

    public DateOnly? EndDate { get; set; }
    public string Description { get; set; }
}