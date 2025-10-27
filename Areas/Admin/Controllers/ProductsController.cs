using System;
using System.Collections.Generic;
using System.Data.Entity; // <-- DÒNG NÀY ĐÃ ĐƯỢC THÊM VÀO
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _24dh113630_LTW.Models;

namespace _24dh113630_LTW.Areas.Admin.Controllers
{
    public class ProductsController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();
        // GET: Admin/Products
        public ActionResult Index()
        {
            var products = db.Products.Include(p => p.Category);
            return View(products.ToList());
        }
    }
}