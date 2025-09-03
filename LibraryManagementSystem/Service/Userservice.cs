using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace LibraryManagementSystem.Service
{
    public class Userservice : IUserService
    {
        private readonly LibraryDbContext context;

        public Userservice(LibraryDbContext context)
        {
            this.context = context;
        }
        async Task<(IEnumerable<User> Users, int TotalCount)> IUserService.GetAllUsersAsync(string searchterm, int pagenumber, int pagesize)
        {
            var query = context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchterm))
            {
                query = query.Where(u => u.FullName.Contains(searchterm) || u.Email.Contains(searchterm));
            }

            var totalcount = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.FullName)
                .Skip((pagenumber - 1) * pagesize)
                .Take(pagesize)
                .AsNoTracking()
                .ToListAsync();

            return (users, totalcount);
        }

        async Task<User?> IUserService.GetUserByIdAsync(int id)
        {
            return await context.Users.FindAsync(id);
        }

        async Task<User> IUserService.CreateUserAsync(UserViewModel model)
        {
            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                IsActive = model.IsActive
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        async Task<bool> IUserService.UpdateUserAsync(int id, UserViewModel model)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null) return false;

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Phone = model.Phone;
            user.DateOfBirth = model.DateOfBirth;
            user.IsActive = model.IsActive;

            await context.SaveChangesAsync();
            return true;


        }

        async Task<bool> IUserService.DeleteUserAsync(int id)
        {
            var user = await context.Users.FindAsync(id);

            if (user == null) return false;

            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return true;
        }

        async Task<UserViewModel?> IUserService.GetUserByEmailOrMobileasync(string emailormobile)
        {
            if (string.IsNullOrWhiteSpace(emailormobile))
            {
                return null;
            }
            var normalizedinput = emailormobile.Trim();

            var userentity = await context.Users
                .Where(u => u.Email == normalizedinput || u.Phone == normalizedinput)
                .FirstOrDefaultAsync();

            if (userentity == null)
                return null;

            var userviewmodel = new UserViewModel
            {
                UserId = userentity.UserId,
                FullName = userentity.FullName,
                Email = userentity.Email,
                Phone = userentity.Phone
            };

            return userviewmodel;
        }



        async Task<UserDetailsViewModel?> IUserService.GetUserDetailsWithBorrowHistoryAsync(int userId)
        {
            var user = await context.Users
                .Include(u => u.BorrowRecords)
                .ThenInclude(br => br.Book)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return null;

            var borrowrecords = user.BorrowRecords
                .Select(br => new BorrowRecordInfo
                {
                    BorrowRecordId = br.BorrowRecordId,
                    BorrowerName = user.FullName,
                    BorrowDate = br.BorrowDate,
                    ReturnDate = br.ReturnDate,
                    Status = br.Status.ToString(),
                    FineAmount = br.FineAmount,
                    BookTitle = br.Book?.Title ?? "N/A",
                    BookAuthor = br.Book?.Author ?? "N/A",
                }).ToList();

            var borrowcount = user.BorrowRecords?.Count() ?? 0;
            var returncount = user.BorrowRecords?.Count(br => br.Status == BorrowStatus.Returned) ?? 0;

            return new UserDetailsViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                BorrowedBooksCount = borrowcount,
                ReturnedBooksCount = returncount,
                BorrowRecords = borrowrecords
            };
        }


    }
}
