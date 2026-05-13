using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Ecomm_App_1101.Model.ViewModels
{
    public class OrdersVM
    {
        public IEnumerable<OrderHeader> OrderHeadersList { get; set; }
        public OrderDetail OrderDetail { get; set; }
        public OrderHeader OrderHeader { get; set; }
        public Product Product { get; set; }
        public IEnumerable<OrderDetail> OrderDetailsList { get; set; }
    }
}
