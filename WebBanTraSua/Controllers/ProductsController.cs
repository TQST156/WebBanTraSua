using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanTraSua.Models;

namespace WebBanTraSua.Controllers
{
    public class ProductsController : Controller
    {
        private MSSVEntities db = new MSSVEntities();

        public ActionResult Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var products = db.Products.ToList();
            return View(products);
        }

        public ActionResult Details(int id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var product = db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) return HttpNotFound();

            return View(product);
        }
    }
}