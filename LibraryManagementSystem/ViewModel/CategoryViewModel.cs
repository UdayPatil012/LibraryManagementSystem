using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.ViewModel
{
    public class CategoryViewModel
    {
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
