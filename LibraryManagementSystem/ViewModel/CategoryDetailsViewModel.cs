using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace LibraryManagementSystem.ViewModel
{
    public class CategoryDetailsViewModel
    {
        public int CategoryId { get; set; }
        
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public List<BookViewModel>Books { get; set; }= new List<BookViewModel>();
    }
}
