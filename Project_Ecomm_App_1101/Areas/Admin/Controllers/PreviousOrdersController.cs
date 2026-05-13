using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project_Ecomm_App_1101.DataAccess.Data;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Utility;
using System.Net.Mail;
using System.Net;
using Twilio;
using Twilio.Types;
using Twilio.Rest.Api.V2010.Account;
using Project_Ecomm_App_1101.Model;
using System.Security.Claims;
using Project_Ecomm_App_1101.Model.ViewModels;
using System.Security.Policy;
using Stripe;
using System.Collections.Generic;

namespace Project_Ecomm_App_1101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PreviousOrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;
        public PreviousOrdersController(IUnitOfWork unitOfWork,UserManager<IdentityUser>userManager,ApplicationDbContext context,IEmailSender emailSender)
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
            //var claimsIdentity = (ClaimsIdentity)User.Identity;
            //var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            //if (claims == null)
            //{
            //    OrdersVM = new OrdersVM()
            //    {
            //        OrderHeadersList = new List<OrderHeader>(),
            //        OrderDetailsList = new List<OrderDetail>()
            //    };
            //    return View(OrdersVM);
            //};
            //OrdersVM = new OrdersVM()
            //{
            //    OrderDetailsList = _unitOfWork.OrderDetail.GetAll(o => o.OrderHeader.ApplicationUserId == claims.Value && o.OrderHeader.OrderStatus == SD.OrderStatusApproved, includeProperties: "Product").OrderByDescending(oh => oh.Count),
            //    OrderHeadersList = _unitOfWork.OrderHeader.GetAll(oh => oh.ApplicationUserId == claims.Value, includeProperties: "ApplicationUser")
            //};
            //foreach (var item in OrdersVM.OrderDetailsList)
            //{
            //    item.Product = _unitOfWork.Product.FirstOrDefault(p => p.Id == item.ProductId, includeProperties: "Category,CoverType");
            //    item.Price = SD.GetPriceBasedOnQuantity(item.Count, item.Product.Price, item.Product.Price50, item.Product.Price100);
            //    OrdersVM.OrderHeader.OrderTotal += (item.Price * item.Count);

            //}
            //return View(OrdersVM);
            var Approved = _unitOfWork.OrderDetail.GetAll(o => o.Id == id).Where(a => a.OrderHeader.OrderStatus == SD.OrderStatusApproved).ToList();
            if (Approved != null)
            {
                Approved = Approved.Where(a => a.OrderHeader.OrderStatus == SD.OrderStatusApproved).ToList();
            }
            var productList = _unitOfWork.OrderDetail.GetAll(o => o.OrderHeader.OrderStatus == SD.OrderStatusApproved, includeProperties: "Product,OrderHeader").OrderByDescending(o => o.Count);
            return View(productList);
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            var approvedOrder = _unitOfWork.OrderHeader.GetAll();
            if (approvedOrder != null)
            {
                approvedOrder = approvedOrder.Where(o => o.OrderStatus == SD.OrderStatusApproved).ToList();
            }
            return Json(new {data = approvedOrder});
        }
        public IActionResult CancelOrder(int id)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if(claims!=null)          
                try
                {
                    string smtpServer = "smtp-mail.outlook.com";
                    int smtpPort = 587;
                    string smtpUsername = "sharmaishaan1935@outlook.com";
                    string smtpPassword = "Ishaan1935#";

                    // Create the email message
                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress(smtpUsername);
                    mail.To.Add("ishaan1935@gmail.com");
                    mail.Subject = "order cancelled";
                    mail.Body = "Your order has been successfully cancelled and your payment will be refunded shortly" +
                        "For more information visit our site ";
                    SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort);
                    smtpClient.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                    smtpClient.EnableSsl = true;
                    //Send the Email
                    smtpClient.Send(mail);
                    ViewBag.Message = "Email sent successfully!";
                }
             
           
                 catch (Exception ex)
             {
                    ViewBag.Error = "An error occurred:" + ex.Message;
             }



           
            //orders.OrderStatus = SD.OrderStatusCancelled;
            //orders.PaymentStatus = SD.PaymentStatusRefunded;
            //var accountSid = "ACb73813c8d91e9a43de0a1fb98f4b7cb8";
            //var authToken = "149c1eccbf8d6f4d2c45008f2660ece4";
            //TwilioClient.Init(accountSid, authToken);

            //var messageOptions = new CreateMessageOptions(new PhoneNumber("+918847066933"));
            //messageOptions.From = new PhoneNumber("+12762861663");
            //messageOptions.Body = "Your order has been successfully cancelled.For more information Contact us...";

            //var message=MessageResource.Create(messageOptions);
            //Console.WriteLine(message.Body);
            #endregion
            //Refund Payment
            var orders = _unitOfWork.OrderHeader.Get(id);
            if (orders == null)
                return NotFound();
            var refundOptions = new RefundCreateOptions
            {
                Charge=orders.TrackingNumber,
                Amount=Convert.ToInt32(orders.OrderTotal)
            };
            var refundService=new RefundService();
            Refund refund = refundService.Create(refundOptions);
            if (refund.Status.ToLower() == "succeeded")
            {
                orders.OrderStatus= SD.OrderStatusRefunded;
                orders.PaymentStatus= SD.PaymentStatusRefunded;
            }
            _unitOfWork.Save();

            return View();
        }
        
        public IActionResult OrderDetailsA()
        {
            var details = _unitOfWork.OrderHeader.GetAll(includeProperties: "ApplicationUser");
            return View(details);
        }
        public IActionResult PersonalizedPicks() 
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null)
            {
                OrdersVM = new OrdersVM()
                {
                    OrderHeadersList = new List<OrderHeader>(),
                    OrderDetailsList = new List<OrderDetail>()
                };
                return View(OrdersVM);
            };
            OrdersVM = new OrdersVM()
            {
                OrderDetailsList = _unitOfWork.OrderDetail.GetAll(o => o.OrderHeader.ApplicationUserId == claims.Value && o.OrderHeader.OrderStatus == SD.OrderStatusApproved, includeProperties: "Product").OrderByDescending(oh=>oh.Count).ToList(),
                OrderHeadersList = _unitOfWork.OrderHeader.GetAll(oh => oh.ApplicationUserId == claims.Value, includeProperties: "ApplicationUser")
            };
            foreach (var item in OrdersVM.OrderDetailsList)
            {
                item.Product = _unitOfWork.Product.FirstOrDefault(p => p.Id == item.ProductId, includeProperties: "Category,CoverType");


            }
            return View(OrdersVM);
        }
        //public IActionResult OrderRefunded(int id)
        //{
        //    return View(id);
        //}
    }
}
