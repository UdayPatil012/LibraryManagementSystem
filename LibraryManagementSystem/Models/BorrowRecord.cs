using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class BorrowRecord
    {
        public int BorrowRecordId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public int UserId { get; set; }

        public BorrowStatus Status { get; set; } = BorrowStatus.Borrowed;

        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        [Range (0,1000)]
        [Column(TypeName ="decimal(8,2)")]

        public decimal FineAmount { get; set; } = 0m;

        public Book Book { get; set; } = null!;

        public User User { get; set; } = null!;
    }
}
