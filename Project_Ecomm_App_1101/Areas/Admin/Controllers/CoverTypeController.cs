using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project_Ecomm_App_1101.DataAccess.Data;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Model;
using Project_Ecomm_App_1101.Utility;

namespace Project_Ecomm_App_1101.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]

    public class CoverTypeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CoverTypeController(IUnitOfWork unitOfWork)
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
           // return Json(new {data=_unitOfWork.CoverType.GetAll() });
            return Json(new { data = _unitOfWork.CallSP_CType.List<CoverType>(SD.SP_GetCoverTypes) });
        }
        [HttpDelete]
       
        public IActionResult Delete(int id)
        {
            var param = new DynamicParameters();
            param.Add("@id", id);
            //var covertypeInDb=_unitOfWork.CoverType.Get(id);
            var covertypeInDb = _unitOfWork.CallSP_CType.OneRecord<CoverType>(SD.SP_GetCoverType, param);
            if (covertypeInDb == null)
                return Json(new { success = false, message = "Something went wrong while deleting data!" });
            //_unitOfWork.CoverType.Remove(covertypeInDb);
            //_unitOfWork.Save();
            _unitOfWork.CallSP_CType.Execute(SD.SP_DeleteCoverType, param);
            return Json(new { success = true, message = "Data Deleted Successfully!!" });
        }
        #endregion
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]

        public IActionResult Upsert(int? id)
        {

            CoverType coverType= new CoverType();
            if(id==null) return View(coverType);
            //Edit
            // coverType= _unitOfWork.CoverType.Get(id.GetValueOrDefault());
            var param = new DynamicParameters();
            param.Add("@id", id.GetValueOrDefault());
            coverType=_unitOfWork.CallSP_CType.OneRecord<CoverType>(SD.SP_GetCoverType, param);
            if (coverType == null) return NotFound();
            return View(coverType);
        }
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Upsert(CoverType coverType)
        {
            if(coverType == null) return NotFound();
            if(!ModelState.IsValid) return View(coverType);
            //var param=new DynamicParameters();
            //param.Add("name",coverType.Name);
            if(coverType.Id==0)
                _unitOfWork.CoverType.Add(coverType);
               //_unitOfWork.CallSP_CType.Execute(StandardDiction.SP_CreateCoverType, param);
            else
            //{
            //    param.Add("id",coverType.Id);
            //    _unitOfWork.CallSP_CType.Execute(StandardDiction.SP_UpdateCoverType, param);
            //}
               _unitOfWork.CoverType.Update(coverType);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }
    }
}
