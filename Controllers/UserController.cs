using Microsoft.AspNetCore.Mvc;
using WebDemoAsp.Models;
using System.Collections.Generic;

namespace WebDemoAsp.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            // Tạo danh sách user mẫu
            var users = new List<User>
            {
                new User { Id = 1, Name = "Nguyen Van A", Email = "a@example.com" },
                new User { Id = 2, Name = "Tran Thi B", Email = "b@example.com" },
                new User { Id = 3, Name = "Le Van C", Email = "c@example.com" }
            };

            // Trả về View + dữ liệu
            return View(users);
        }
    }
}
