using WritersClub.Domain.Core.Dto;

namespace WritersClub.UI.Models;

    public class EditPostViewModel
    {
        public ShowPostDto Post { get; set; }
        public List<CategoryDto> Categories { get; set; }
    }
