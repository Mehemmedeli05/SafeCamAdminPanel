using System.ComponentModel.DataAnnotations;

namespace SafeCamAdminPanel.Areas.AdminPanel.ViewModel
{
    public class UpdateVM
    {
        [Required]
        public string name { get; set; }
        [Required]
        public string specality { get; set; }
        public string? imageURL { get; set; }

        public IFormFile? ImageFile { get; set; }
        public int id_ { get; set; }
    }
}
