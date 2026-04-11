using finalproject.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Data.OleDb;

namespace finalproject.Controllers
{
    public class UserController : Controller
    {
        private readonly FinalContext _sql;
        public UserController(FinalContext sql)
        {
            _sql = sql;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            user.UserPassword = GetMD5(user.UserPassword);
            var a = _sql.Users.SingleOrDefault(x => x.UserNickname == user.UserNickname && x.UserPassword == user.UserPassword);
            if (a!= null)
            {
                var claims = new List<Claim> {
                    new Claim(ClaimTypes.Name , a.UserNickname),
                    new Claim(ClaimTypes.Sid , a.UserId.ToString()),
                    new Claim(ClaimTypes.Role , a.UserRole)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var princ = new ClaimsPrincipal(identity);
                var props = new AuthenticationProperties();
                HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, princ, props).Wait();
                return RedirectToAction("Index", "Home");
            }


            else
            {
                return View();
            }
        }
        public IActionResult Logout() 
        { 
            HttpContext.SignOutAsync().Wait();
            return RedirectToAction("Index","Home");
        
        }

        public IActionResult Registr()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registr(User user)
        {
            user.UserPassword = GetMD5(user.UserPassword);      
            user.UserRole = "Istifadeci";
            _sql.Users.Add(user);
            _sql.SaveChanges();
            return RedirectToAction("Login", "User");
        }

        public IActionResult Sebet()
        {
            return View(_sql.Sebets.Include(x => x.SebetProduct).Where(x => x.SebetUserId == Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value)).ToList());
        }

        [HttpPost]
        public IActionResult Sebeteat(Sebet sebet , int id)
        {           
            sebet.SebetProductId = id;
            sebet.SebetUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value);
            _sql.Sebets.Add(sebet);
            _sql.SaveChanges();
            return RedirectToAction("Sebet", "User");
        }

        public IActionResult Sebetsil(int id) 
        {
            _sql.Sebets.Remove(_sql.Sebets.SingleOrDefault(x=> x.SebetId == id));
            _sql.SaveChanges();
            return RedirectToAction("Sebet" , "User"); 
        }

        [HttpPost]
        public IActionResult Sifariset(List<Baglama> baglama , Cargo cargo)
        {
            cargo.CargoDate= DateTime.Now;
            cargo.CargoLevelId = 1;
            cargo.CargoUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value);
            _sql.Cargos.Add(cargo);
            _sql.SaveChanges();

            foreach (var item in baglama)
            {
                item.BaglamaCargoId = cargo.CargoId;
                item.BaglamaUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value);
                _sql.Sebets.RemoveRange(_sql.Sebets.Where(x => x.SebetUserId == Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value)).ToList());
                _sql.Baglamas.Add(item);
                _sql.SaveChanges();
            }
            return RedirectToAction("Cargo" , "User");
        }
        public IActionResult Cargo()
        {
            return View(_sql.Cargos.Include(x=> x.CargoLevel).Where(x=> x.CargoUserId == Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value)).ToList());

        }

        public IActionResult AllCargo(int id)
        {
            var a = _sql.Cargos.Where(x => 1 == 1);

            if (id == 1)
            {
                a = a.Where(x => x.CargoLevelId == 1);
            }

            if (id == 1)
            {
                a = a.Where(x => x.CargoLevelId == 1);
            }

            if (id == 3)
            {
                a = a.Where(x => x.CargoLevelId == 6);
            }

            if (id == 2)
            {
                a = a.Where(x => x.CargoLevelId > 1 && x.CargoLevelId < 6);
            }

            if (id == 0)
            {
                a = a;
            }
            return View(a.Include(x => x.CargoUser).Include(x => x.CargoLevel).ToList());
        }

        public IActionResult CargoRead(int id) 
        {
            return View(_sql.Baglamas.Include(x=> x.BaglamaProduct).Where(x=> x.BaglamaCargoId == id).ToList());
        }

        public IActionResult CargoDel(int id)
        {
            _sql.Baglamas.RemoveRange(_sql.Baglamas.Where(x => x.BaglamaCargoId == id));
            _sql.Cargos.Remove(_sql.Cargos.SingleOrDefault(x => x.CargoId == id));
            _sql.SaveChanges();
            return RedirectToAction("AllCargo" , "User");
        }


        public IActionResult PassChange() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult PassChange(User user, string NewPassword, int id )
        {
            id= Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value);
            var old = _sql.Users.SingleOrDefault(x=>x.UserId == id);
            //var newparol = GetMD5(user.UserPassword);
            if (old.UserPassword.ToLower() == GetMD5(user.UserPassword).ToLower())
            {
                old.UserPassword = GetMD5(NewPassword);
                _sql.SaveChanges();
                return RedirectToAction("Login", "User");
            }

            else 
            { 
                return View();
            }

        }


        private string GetMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}
