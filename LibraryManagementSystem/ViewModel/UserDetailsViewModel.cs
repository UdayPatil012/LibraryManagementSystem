namespace LibraryManagementSystem.ViewModel
{
    public class UserDetailsViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } 

        public DateTime? DateOfBirth { get; set; }

        public string? Address { get; set; }
        public bool IsActive { get; set; } 
        
        public bool Isactive { get; set; } 
        public int BorrowedBooksCount { get; set; }

        public int ReturnedBooksCount { get; set; }

        public  List<BorrowRecordInfo> BorrowRecords  { get; set; } = new List<BorrowRecordInfo>();
    }
}
