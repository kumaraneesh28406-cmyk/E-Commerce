using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Model;
using Project_Ecomm_App_1101.Model.ViewModels;
using Project_Ecomm_App_1101.Utility;
using System.Diagnostics;
using System.Security.Claims;

namespace Project_Ecomm_App_1101.Areas.Customer.Controllers
{
    [Area("Customer")]

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public HomeController(ILogger<HomeController> logger,IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        [BindProperty]
        public ProductVM ProductVM { get; set; }
        //public IActionResult Index()
        //{
        //    var claimIdentity = (ClaimsIdentity)User.Identity;
        //    var claim=claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
        //    if (claim != null)
        //    {
        //        var count = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claim.Value).ToList().Count;
        //        HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
        //    }
        //    //ProductVM = new ProductVM()
        //    //{
        //    //    ProductList = _unitOfWork.ProductVM.GetAll().Select(pl => new SelectListItem()
        //    //    {
        //    //        Text = pl.Product.Title,
        //    //        Value = pl.Product.Id.ToString()
        //    //    })

        //    //};
        //    var productList = _unitOfWork.Product.GetAll(includeProperties: "Category,CoverType").OrderByDescending(item => item.Author);
        //    return View(productList);
        //}


        public IActionResult Index(int? categoryId)
        {
            var claimIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claim != null)
            {
                var count = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claim.Value).ToList().Count;
                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }

            var categoryList = _unitOfWork.Category.GetAll()
                                  .Select(c => new SelectListItem
                                  {
                                      Text = c.Name,
                                      Value = c.Id.ToString()
                                  }).ToList();

            var products = _unitOfWork.Product.GetAll(includeProperties: "Category,CoverType");

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                products = products.Where(p => p.CategoryId == categoryId);
            }

            ViewBag.CategoryList = categoryList;
            ViewBag.SelectedCategoryId = categoryId;

            return View(products.OrderByDescending(p => p.Author));
        }


        [HttpGet]
        public IActionResult Search(string query, int? categoryId)
        {
            var products = _unitOfWork.Product.GetAll(includeProperties: "Category,CoverType");

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                products = products.Where(p =>
                    p.Title.ToLower().Contains(query) ||
                    (!string.IsNullOrEmpty(p.Author) && p.Author.ToLower().Contains(query)));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                products = products.Where(p => p.CategoryId == categoryId);
            }

            return PartialView("_ProductCardPartial", products.OrderByDescending(p => p.Author));
        }


        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitOfWork.Product.GetAll(includeProperties: "Category,CoverType") });
        }
        #endregion

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Details(int id)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claim != null)
            {
                var count = _unitOfWork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claim.Value).ToList().Count;
                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }
            var productInDb = _unitOfWork.Product.FirstOrDefault(p => p.Id == id, includeProperties: "Category,CoverType");
            if (productInDb == null) return NotFound();
            var shoppingCart = new ShoppingCart()
            {
                Product = productInDb,
                ProductId = productInDb.Id
            };
            return View(shoppingCart);
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        [Authorize]
        public IActionResult Details(ShoppingCart shoppingCart)
        {
            shoppingCart.Id = 0;
            if (ModelState.IsValid)
            {
                var claimIdentity = (ClaimsIdentity)User.Identity;
                var claim = claimIdentity.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null) return NotFound();
                shoppingCart.ApplicationUserId = claim.Value;
                var shoppingCartFromDb = _unitOfWork.ShoppingCart.FirstOrDefault
                    (sc => sc.ApplicationUserId == claim.Value && sc.ProductId == shoppingCart.ProductId);
                if (shoppingCartFromDb == null)
                    _unitOfWork.ShoppingCart.Add(shoppingCart);
                else
                    shoppingCartFromDb.Count += shoppingCart.Count;
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var productInDb = _unitOfWork.Product.FirstOrDefault(p => p.Id == shoppingCart.ProductId, includeProperties: "Category,CoverType");
                if (productInDb == null) return NotFound();
                var shoppingCartEdit = new ShoppingCart()
                {
                    Product = productInDb,
                    ProductId = productInDb.Id
                };
                return View(shoppingCartEdit);
            }
        }
    }
}