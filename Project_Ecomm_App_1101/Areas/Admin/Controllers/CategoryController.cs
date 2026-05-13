using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project_Ecomm_App_1101.DataAccess.Data;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Model;
using Project_Ecomm_App_1101.Utility;

namespace Project_Ecomm_App_1101.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.Role_Admin + "," + SD.Role_Employee)]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
            var categoryList = _unitOfWork.Category.GetAll();
            return Json(new { data=categoryList });
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var categoryInDb = _unitOfWork.Category.Get(id);
            if (categoryInDb == null)
                return Json(new { success = false, message = "Something went wrong while deleting data!!" });
            _unitOfWork.Category.Remove(categoryInDb);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Data deleted successfully!" });
        }
        #endregion

        public IActionResult Upsert(int? id)
        {
            Category category= new Category();
            if(id==null) return View(category);
            //Edit
            category=_unitOfWork.Category.Get(id.GetValueOrDefault());//nullable id ko int me badlta ha 
            if(category==null) return NotFound();
            return View(category);
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Upsert(Category category)
        {
            if(category==null) return NotFound();
            if (!ModelState.IsValid) return View(category);  
            if(category.Id==0)
                _unitOfWork.Category.Add(category);
            else
                _unitOfWork.Category.Update(category);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }
    }
}
