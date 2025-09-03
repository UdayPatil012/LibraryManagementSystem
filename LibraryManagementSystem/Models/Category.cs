using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Eventing.Reader;

namespace LibraryManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(500,MinimumLength =2)]
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Book>? Books { get; set; }
    }
}
