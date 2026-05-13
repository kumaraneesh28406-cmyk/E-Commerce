using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Project_Ecomm_App_1101.DataAccess.Data;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Utility;
using System.Text.Encodings.Web;
using System.Text;
using Project_Ecomm_App_1101.DataAccess.Repository;
using Project_Ecomm_App_1101.Model.ViewModels;
using Project_Ecomm_App_1101.Model;
using Stripe;

namespace Project_Ecomm_App_1101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AllOrders : Controller
    {
      private readonly IUnitOfWork _unitOfWork;
      private readonly UserManager<IdentityUser> _userManager;
      private readonly ApplicationDbContext _context;
      private readonly IEmailSender _emailSender;
        private readonly string stripeSecretKey = "SecretKey";
        public AllOrders(IUnitOfWork unitOfWork,UserManager<IdentityUser> userManager,ApplicationDbContext context,IEmailSender emailSender)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _context = context;
            _emailSender = emailSender;
        }
        [BindProperty]
        public OrdersVM OrdersVM { get; set; }
        public IActionResult Index(int id)
        {
            return View(_unitOfWork.OrderHeader.GetAll());
        }
     
        public IActionResult OrderDetails(int id)
        {
            //OrdersVM ordersVM = new OrdersVM()
            //{
            //    OrderHeader = new OrderHeader(),
            //    orderLists = _unitOfWork.OrderDetail.GetAll(p => p.OrderHeaderId == id, includeProperties: "Product,OrderHeader")
            //};
            //ordersVM.OrderHeader.OrderTotal = 0;
            //foreach (var list in ordersVM.orderLists)
            //{
            //    list.Product = _unitOfWork.Product.FirstOrDefault(p => p.Id == list.ProductId);
            //}
            //return View(ordersVM);
            var details = _unitOfWork.OrderDetail.GetAll(o => o.OrderHeaderId == id, includeProperties: "Product,OrderHeader");
            return View(details);
        }
        public IActionResult PendingDetails(int id)
        {
            var pending = _unitOfWork.OrderDetail.GetAll(includeProperties:"OrderHeader").Where(p => p.OrderHeader.OrderStatus == SD.OrderStatusPending);
            return View(pending);
        }
        public IActionResult ApprovedDetails(int id)
        {
            var Approved = _unitOfWork.OrderDetail.GetAll(includeProperties: "OrderHeader").Where(a => a.OrderHeader.OrderStatus == SD.OrderStatusApproved);
            return View(Approved); 
        }
        public IActionResult CancelledDetails() 
        {
            var cancelled=_unitOfWork.OrderDetail.GetAll().Where(oc => oc.OrderHeader.OrderStatus == SD.OrderStatusCancelled);
            return View(cancelled);
        }
        public async Task<IActionResult> CancelOrder(int id) 
        {
            OrderDetail orderDetail = _unitOfWork.OrderDetail.Get(id);
            if (orderDetail != null)
            {
               orderDetail.OrderHeader.OrderStatus= SD.OrderStatusCancelled;
                _unitOfWork.OrderDetail.Update(orderDetail);
                return RedirectToAction("Index", "RefundOrder");
            }
            else
            {
                return NotFound();
            }
            //var Cancelled = _unitOfWork.OrderHeader.Get(id);
            //Cancelled.OrderStatus = SD.OrderStatusCancelled;
            //var user = _unitOfWork.ApplicationUser.FirstOrDefault(i => i.Id == Cancelled.ApplicationUserId);
            ////email code
            //var userId = await _userManager.GetUserIdAsync(user);
            //var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            //code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            //var callbackUrl = Url.Page(
            //    "/Account/ConfirmEmail",
            //    pageHandler: null,
            //    values: new { userId = userId, code = code },
            //    protocol: Request.Scheme);
            //await _emailSender.SendEmailAsync(
            //    user.Email,
            //    "Confirm your email",
            //    $"Please confirm your account by <a href='{Cancelled.Id}'>clicking here</a>.");
            //_unitOfWork.OrderHeader.Update(Cancelled);
            //_unitOfWork.Save();
            //return View("Index");
        }
        public IActionResult DateOrders(DateTime startDate,DateTime endDate,string name)
        {
            if (name == "AllOrders")
            {
                var dated = _unitOfWork.OrderHeader.GetAll().Where(d => d.OrderDate >= startDate && d.OrderDate <= endDate);
                return View(dated);
            }
            else
            {
                return View(_unitOfWork.OrderHeader.GetAll().Where(d => d.OrderDate >= startDate && d.OrderDate <= endDate && d.OrderStatus=="Approved"));
            }
        }
        public IActionResult RefundDetails()
        {
            var refund = _unitOfWork.OrderDetail.GetAll().Where(or => or.OrderHeader.OrderStatus == SD.OrderStatusRefunded); 
            return View(refund);
        }
        public async Task<IActionResult>RefundOrder(string paymentIntentId)
        {
            StripeConfiguration.ApiKey = stripeSecretKey;

            try
            {
                var refundOptions = new RefundCreateOptions
                {
                    PaymentIntent = paymentIntentId,
                };

                var refundService = new RefundService();
                var refund = await refundService.CreateAsync(refundOptions);

                // Check the status of the refund
                if (refund.Status == "succeeded")
                {
                    // Refund was successful _unitOfWork.OrderDetail.Update(refund);
                    _unitOfWork.Save();
                    //return RedirectToAction(nameof(RefundDetails));
                    return Ok("Refund successful");
                }
                else
                {
                    // Refund failed
                    return BadRequest("Refund failed");
                }
            }
            catch (StripeException ex)
            {
                // Handle Stripe-specific exceptions
                return BadRequest($"Stripe error: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                return BadRequest($"Error: {ex.Message}");
            }
        }
        //var refund = _unitOfWork.OrderDetail.Get(id);
        //refund.OrderHeader.OrderStatus = SD.OrderStatusRefunded;
        //var user = _unitOfWork.ApplicationUser.FirstOrDefault(i => i.Id == refund.OrderHeader.ApplicationUserId);
        //email code
        //var userId = await _userManager.GetUserIdAsync(user);
        //var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        //code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        //var callbackUrl = Url.Page(
        //    "/Account/ConfirmEmail",
        //    pageHandler: null,
        //    values: new { userId = userId, code = code },
        //    protocol: Request.Scheme);
        //await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
        //    $"Please confirm your account by <a href='{refund.Id}'>clicking here</a>.");
       
        }
    }
    //#region APIs
    //[HttpGet]
    //public IActionResult GetAll()
    //{
    //    return Json(new { data = _unitOfWork.OrderDetail.GetAll(includeProperties: "OrderHeader,Product") });
    //}
    //#endregion

