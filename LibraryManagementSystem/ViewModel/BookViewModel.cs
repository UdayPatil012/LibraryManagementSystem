using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.ViewModel
{
    public class BookViewModel
    {
        public int BookId { get; set; }
        [Required, StringLength(100)]

        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        [Required]
        [RegularExpression(@"^(97(8|9))?\d{9}(\d|X)$", ErrorMessage = "Invalid ISBN format")]

        public string ISBN { get; set; } = null!;

        [Required,DataType(DataType.Date)]

        public DateTime PublishedDate { get; set; }

        [Required, StringLength(100)]

        public string Publisher { get; set; } = null!;

        [Range(1,10000)]
        public int NumberOfPages { get; set; }

        [StringLength(50)]
        public string? Language { get; set; }

        [StringLength(1000)]

        public string? Description { get; set; }

        [DisplayName("Stock Quantity")]
        [Required]

        public int Quantity { get; set; }

        public bool IsActive { get; set; }

        [Required]

        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public IEnumerable<SelectListItem> CategorySelectList { get; set; } 
    }
}
