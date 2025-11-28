using System.ComponentModel.DataAnnotations;

namespace WritersClub.UI.Models
{
    public class CreateCategoryViewModel
    {
        [Required]
        public string Title { get; set; }

        public int OwnerId { get; set; }
    }


}
