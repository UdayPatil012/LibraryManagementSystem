using LibraryManagementSystem.Models;
using LibraryManagementSystem.Service;
using LibraryManagementSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService service;
        private const int pagesize = 4;

        public UserController(IUserService service)
        {
            this.service = service;
        }

        //Get Users

        public async Task<IActionResult> Index(string? searchterm, int pagenumber = 1, int pagesize = 1)
        {
            var (user, totaluser) = await service.GetAllUsersAsync(searchterm, pagenumber, pagesize);

            var model = new UserListViewModel
            {
                Users = user,
                SearchTerm = searchterm,
                PageNumber = pagenumber,
                TotalPages = (int)Math.Ceiling(totaluser / (double)pagesize)
            };
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await service.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserDetailsViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,

                BorrowRecords = user.BorrowRecords.Select(b => new BorrowRecordInfo
                {
                    BorrowRecordId = b.BorrowRecordId,
                    BorrowerName = user.FullName,
                    BookTitle = b.Book.Title,
                    BorrowDate = b.BorrowDate,
                    ReturnDate = b.ReturnDate,
                    BookAuthor = b.Book.Author,
                    Remarks = b.Remarks

                }).ToList() ?? new List<BorrowRecordInfo>()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create()
        {
            return View(new UserViewModel());
        }

        public async Task<IActionResult> Create(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await service.CreateUserAsync(model);

            TempData["SuccessMessage"] = $"User '{model.FullName}' Created SuccessFully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var user = await service.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            var model = new UserViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                DateOfBirth = user.DateOfBirth.Value,
                IsActive = user.IsActive
            };
            return View(model);
        }

        public async Task<IActionResult> Edit(int id, UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await service.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            await service.UpdateUserAsync(id, model);
            TempData["SuccessMessage"] = $"User '{model.FullName}' Updated SuccessFully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Delete(int id)
        {
            var user = await service.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            await service.DeleteUserAsync(id);
            TempData["SuccessMessage"] = $"User  {user.FullName}Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteCnfirmed(int id)
        {
            var user = await service.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        public async Task<IActionResult> SearchByEmailOrMobile(string emailormobile)
        {
            if (string.IsNullOrWhiteSpace(emailormobile))
            {
                return Json(null);
            }
            var user = await service.GetUserByEmailOrMobileasync(emailormobile.Trim());
            if (user == null)
            {
                return Json(null);
            }
            return Json(new
            {
                id = user.UserId,
                name = user.FullName,
                email = user.Email,
                phone = user.Phone
            });
        }
    }
}
