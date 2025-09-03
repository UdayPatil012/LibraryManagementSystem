using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required, StringLength(100)]

        public string Title { get; set; } = null!;

        public string Author { get; set; }

        [Required]
        public string ISBN { get; set; }= null!;

        [Required]

        public DateTime PublishedDate { get; set; }

        [Required,StringLength(100)]

        public string Publisher { get; set; }= null!;

        [Required]
        public int Quantity { get; set; }   

        public int NumberOfPages { get; set; }

        [StringLength(50)]
        public string? Language { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public ICollection <BorrowRecord> BorrowRecords { get; set; }= new List<BorrowRecord>();
    }
}
