using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    [Index(nameof(Email), Name="UX_Email_UNIQUE", IsUnique = true)]
    [Index(nameof(Phone), Name="UX_Phone_UNIQUE", IsUnique = true)]
    public class User
    {
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string Phone { get; set; } = null!;

        public DateTime ? DateOfBirth { get; set; }

        [StringLength(250)]

        public string ? Address { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection <BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
