using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.ViewModel
{
    public class UserListViewModel
    {
        public IEnumerable<User> Users { get; set; }= new List<User>();

        public string? SearchTerm { get; set; }

        public int PageNumber { get; set; } 
        public int TotalPages { get; set; }
    }
}
