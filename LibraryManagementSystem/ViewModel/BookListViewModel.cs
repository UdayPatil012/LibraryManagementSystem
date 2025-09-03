using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagementSystem.ViewModel
{
    public class BookListViewModel
    {
        public IEnumerable<BookViewModel> Books { get; set; } = new List<BookViewModel>();
        public string? SearchTerm { get; set; }

        public int selectedCategoryId { get; set; }

        public IEnumerable<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
    }
}
