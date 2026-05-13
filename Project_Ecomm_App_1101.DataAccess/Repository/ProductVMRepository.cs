using Project_Ecomm_App_1101.DataAccess.Data;
using Project_Ecomm_App_1101.DataAccess.Repository.IRepository;
using Project_Ecomm_App_1101.Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Ecomm_App_1101.DataAccess.Repository
{
    public class ProductVMRepository:Repository<ProductVM>,IProductVMRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductVMRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
