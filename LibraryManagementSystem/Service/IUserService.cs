using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;

namespace LibraryManagementSystem.Service
{
    public interface IUserService
    {
        Task<(IEnumerable<User> Users, int TotalCount)> GetAllUsersAsync(string searchterm, int pagenumber, int pagesize);

        Task<User?> GetUserByIdAsync(int id);

        Task <User> CreateUserAsync(UserViewModel model);

        Task<bool> UpdateUserAsync(int id, UserViewModel model);

        Task<bool> DeleteUserAsync(int id);

        Task<UserViewModel?> GetUserByEmailOrMobileasync(string emailormobile); 

        Task<UserDetailsViewModel?> GetUserDetailsWithBorrowHistoryAsync(int userId);


    }
}
