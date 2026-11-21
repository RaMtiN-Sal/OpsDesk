using System.ComponentModel.DataAnnotations;

namespace OpsDesk.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public required string name { get; set; }
    }
}
