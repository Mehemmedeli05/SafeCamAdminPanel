using System.ComponentModel.DataAnnotations;

namespace SafeCamAdminPanel.Models
{
    public class Team:BaseModel
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Specality { get; set; }
        public string? ImageURL { get; set; }
    }
}
