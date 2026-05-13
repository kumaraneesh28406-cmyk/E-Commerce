using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Ecomm_App_1101.Model.ViewModels
{
    public class ShoppingCartVM
    {
        public IEnumerable<ShoppingCart> ListCart { get; set; }
        public OrderHeader OrderHeader { get; set; }

        public OrderDetail OrderDetail { get; set; }
        public IEnumerable<SelectListItem> AddressList { get; set; }
        public List<ShoppingCart>CartItems { get; set; }

    }
}
