namespace LibraryManagementSystem.ViewModel
{
    public class BorrowViewModel
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; } 
        public string BookAuthor { get; set; } 
        public string BookISBN { get; set; } 

        public string BookPublisher { get; set; }

        public DateTime? BookPublishDate { get; set; }
        public int? BookPages { get; set; }
        public int? Quantity { get; set; }

        public DateTime DueDate { get; set; }
        public string? BookLanguage{ get; set; }

        public string? BookDescription { get; set; }
        
    }
}
