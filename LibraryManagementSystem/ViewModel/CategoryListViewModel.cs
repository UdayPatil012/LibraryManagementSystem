namespace LibraryManagementSystem.ViewModel
{
    public class CategoryListViewModel
    {
        public IEnumerable<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
        public string? SearchTerm { get; set; }
        public int PageNumber { get; set; } 
        public int TotalPages { get; set; }
    }
}
