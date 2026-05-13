using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project_Ecomm_App_1101.DataAccess.Data;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Model;
using Project_Ecomm_App_1101.Utility;
using System.Security.Claims;

namespace Project_Ecomm_App_1101.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class DuplicateOrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public DuplicateOrdersController(IUnitOfWork unitOfWork,UserManager<IdentityUser>userManager, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_unitOfWork.OrderHeader.GetAll());

        }

        public IActionResult Duplicate(int id)
        {
            IEnumerable<OrderDetail> orders = _unitOfWork.OrderDetail.GetAll(o => o.OrderHeader.Id == id, includeProperties: "OrderHeader,Product");
            ShoppingCart shoppingCart = new ShoppingCart();
            shoppingCart.Id = 0;
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims=claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null) return NotFound();
            shoppingCart.ApplicationUserId = claims.Value;
            foreach (var item in orders)
            {
                shoppingCart.ProductId= item.ProductId;
                var shoppingCartFromDb=_unitOfWork.ShoppingCart.FirstOrDefault(sc=>sc.ApplicationUserId==claims.Value && sc.ProductId==item.ProductId);
                if(shoppingCartFromDb == null) 
                {
                    _unitOfWork.ShoppingCart.Add(shoppingCart);
                    _unitOfWork.Save();
                    shoppingCart=new ShoppingCart();
                    shoppingCart.ApplicationUserId=claims.Value;
                }
                else
                {
                    shoppingCartFromDb.Count += shoppingCart.Count;
                    _unitOfWork.Save();
                }
                if (claims != null)
                {
                    var count = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;
                    HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
                }
            }
            return RedirectToAction("Index");
        }
    }
}
