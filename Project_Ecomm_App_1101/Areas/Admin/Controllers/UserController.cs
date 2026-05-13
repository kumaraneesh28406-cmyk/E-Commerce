using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Project_Ecomm_App_1101.DataAccess.Data;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Model;
using Project_Ecomm_App_1101.Utility;

namespace Project_Ecomm_App_1101.Areas.Admin.Controllers
{
    [Area("Admin")]
    
    public class UserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;
        public UserController(IUnitOfWork unitOfWork,ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [AllowAnonymous] 
        [HttpGet]
        public IActionResult GetAll() 
        {
            var userList = _context.ApplicationUsers.ToList(); //AspNetUsers
            var roles = _context.Roles.ToList(); //AspNetRoles
            var userRoles = _context.UserRoles.ToList(); //AspNetUserRoles

            foreach (var user in userList)
            {
                var roleId = userRoles.FirstOrDefault(r => r.UserId == user.Id).RoleId;
                user.Role = roles.FirstOrDefault(r => r.Id == roleId).Name;
                if(user.CompanyId !=null)
                {
                    user.Company = new Company() 
                    {
                        Name=_unitOfWork.Company.Get(Convert.ToInt32(user.CompanyId)).Name
                    };       
                }
                if (user.Company == null)
                {
                    user.Company = new Company()
                    {
                        Name = ""
                    };
                }
            }
            //Remove Admin user from display table
            var adminUser = userList.FirstOrDefault(u => u.Role == SD.Role_Admin);
            userList.Remove(adminUser);

            return Json(new { data = userList });
        }
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        [HttpPost]
        public IActionResult LockUnlock([FromBody]string id)
        {
            bool isLocked = false;
            var userInDb=_context.ApplicationUsers.FirstOrDefault(u => u.Id == id);
            if (userInDb == null)
                return Json(new { success = false, message = "Something wrong in Lock Unlock" });
            if (userInDb != null && userInDb.LockoutEnd > DateTime.Now) 
            {
                userInDb.LockoutEnd = DateTime.Now;
                isLocked = false;
            }
            else
            {
                userInDb.LockoutEnd = DateTime.Now.AddYears(100);
                isLocked = true;
            }
            _context.SaveChanges();
            return Json(new { success = true,message=isLocked==true?"User Successfully Locked": "User Successfully UnLocked" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            ApplicationUser applicationUser = new ApplicationUser();
            if(id == null) return View(applicationUser);
            applicationUser=_unitOfWork.ApplicationUser.Get(id.GetValueOrDefault());
            if(applicationUser == null) return NotFound();
            return View(applicationUser);
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Upsert(ApplicationUser applicationUser)
        {
            if (applicationUser == null) return NotFound();
            if(!ModelState.IsValid) return View(applicationUser);
            _unitOfWork.ApplicationUser.Update(applicationUser);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }
    }
}
