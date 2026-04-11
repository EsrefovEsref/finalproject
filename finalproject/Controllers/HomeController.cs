using finalproject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace finalproject.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinalContext _sql;
        public HomeController(FinalContext sql)
        {
            _sql = sql;
        }

        public IActionResult Index()
        {
            return View(_sql.Products.Take(3).ToList());
        }

        public IActionResult Shop(int min, int max)
        {

            var a = _sql.Products.Where(x=> 1==1);
            if (min != 0)
            {
                a = a.Where(x => x.ProductPrice > min);
            }

            if (max != 0)
            {
                a= a.Where(x=> x.ProductPrice < max);
            }

            return View(a.ToList());
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Product product)
        {
            product.ProductUserId = 1;
            _sql.Products.Add(product);
            _sql.SaveChanges();
            return RedirectToAction("Shop", "Home");
        }

        public IActionResult Delete(int id)
        {
            _sql.Products.Remove(_sql.Products.SingleOrDefault(x=> x.ProductId == id));
            _sql.SaveChanges();
            return RedirectToAction("Shop","Home");
        }

        public IActionResult Edit(int id) 
        { 
            return View(_sql.Products.SingleOrDefault(x=> x.ProductId == id));
        }

        [HttpPost]
        public IActionResult Edit(Product product , int id) 
        { 
            var a = _sql.Products.SingleOrDefault(x=> x.ProductId == id);

            a.ProductName = product.ProductName;
            a.ProductPhoto = product.ProductPhoto;
            a.ProductPrice = product.ProductPrice;
            a.ProductText = product.ProductText;

            _sql.SaveChanges();
            return RedirectToAction("Shop", "Home");
        }

        public IActionResult Readmore(int id) 
        {

            _sql.SaveChanges();
            return View(_sql.Products.SingleOrDefault(x => x.ProductId == id));

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
