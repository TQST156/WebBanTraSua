using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanTraSua.Models;

namespace WebBanTraSua.Controllers
{
    public class CartController : Controller
    {
        private MSSVEntities db = new MSSVEntities();


        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        public ActionResult Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var cart = GetCart();
            ViewBag.TotalAmount = cart.Sum(item => item.SubTotal);
            return View(cart);
        }


        public ActionResult AddToCart(int id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var product = db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product != null)
            {
                var cart = GetCart();
                var existingItem = cart.FirstOrDefault(c => c.ProductId == id);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        Price = product.Price,
                        Quantity = 1
                    });
                }
            }
            return RedirectToAction("Index", "Products");
        }


        public ActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    cart.Remove(item);
                }
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Checkout()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index");

            var order = new Orders
            {
                UserId = (int)Session["UserId"],
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(c => c.SubTotal)
            };
            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var item in cart)
            {
                var detail = new OrderDetails
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };
                db.OrderDetails.Add(detail);
            }
            db.SaveChanges();


            Session["Cart"] = null;

            return RedirectToAction("Invoice", new { orderId = order.OrderId });
        }

        public ActionResult Invoice(int? orderId)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            int currentUserId = (int)Session["UserId"];
            Orders order;

            if (orderId.HasValue)
            {
                order = db.Orders.FirstOrDefault(o => o.OrderId == orderId.Value);
            }
            else
            {

                order = db.Orders
                          .Where(o => o.UserId == currentUserId)
                          .OrderByDescending(o => o.OrderDate)
                          .FirstOrDefault();
            }


            if (order == null) return RedirectToAction("Index", "Products");

            return View(order);
        }
    }
}