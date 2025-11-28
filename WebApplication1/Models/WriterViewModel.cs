using WritersClub.Domain.Core.Dto;


namespace WritersClub.UI.Models;

public class WriterViewModel
{
    public List<ShowPostDto>? Posts { get; set; }
    public List<CategoryDto>? Categories { get; set; }

}
