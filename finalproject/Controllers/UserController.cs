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
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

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
        public async Task <IActionResult> Login(User user)
        {
            var a = _sql.Users.SingleOrDefault(x => x.UserNickname == user.UserNickname);
            if (a!= null && BCrypt.Net.BCrypt.Verify(user.UserPassword,a.UserPassword))
            {
                var claims = new List<Claim> {
                    new Claim(ClaimTypes.Name , a.UserNickname),
                    new Claim(ClaimTypes.Sid , a.UserId.ToString()),
                    new Claim(ClaimTypes.Role , a.UserRole)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var princ = new ClaimsPrincipal(identity);
                var props = new AuthenticationProperties();
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, princ, props);
                return RedirectToAction("Index", "Home");
            }


            else
            {
                ModelState.AddModelError("","Istifadeci adi ve ya parol sehvdir");
                return View();
            }
        }

        public async Task <IActionResult> Logout() 
        { 
           await HttpContext.SignOutAsync();
            return RedirectToAction("Index","Home");
        
        }

        public IActionResult Registr()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registr(User user)
        {
            user.UserPassword = BCrypt.Net.BCrypt.HashPassword(user.UserPassword);      
            user.UserRole = "Istifadeci";
            _sql.Users.Add(user);
            _sql.SaveChanges();
            return RedirectToAction("Login", "User");
        }

        [Authorize]
        public IActionResult Sebet()
        {
            return View(_sql.Sebets.Include(x => x.SebetProduct).Where(x => x.SebetUserId == Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value)).ToList());
        }

        [Authorize]
        [HttpPost]
        public IActionResult Sebeteat(Sebet sebet , int id)
        {           
            sebet.SebetProductId = id;
            sebet.SebetUserId = Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value);
            _sql.Sebets.Add(sebet);
            _sql.SaveChanges();
            return RedirectToAction("Sebet", "User");
        }
        [Authorize]
        public IActionResult Sebetsil(int id) 
        {
            _sql.Sebets.Remove(_sql.Sebets.SingleOrDefault(x=> x.SebetId == id));
            _sql.SaveChanges();
            return RedirectToAction("Sebet" , "User"); 
        }
        [Authorize]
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
        [Authorize]
        public IActionResult Cargo()
        {
            return View(_sql.Cargos.Include(x=> x.CargoLevel).Where(x=> x.CargoUserId == Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value)).ToList());

        }
        [Authorize(Roles = "Admin")]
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
        [Authorize(Roles = "Admin")]
        public IActionResult CargoDel(int id)
        {
            _sql.Baglamas.RemoveRange(_sql.Baglamas.Where(x => x.BaglamaCargoId == id));
            _sql.Cargos.Remove(_sql.Cargos.SingleOrDefault(x => x.CargoId == id));
            _sql.SaveChanges();
            return RedirectToAction("AllCargo" , "User");
        }

        [Authorize]
        public IActionResult PassChange() 
        {
            return View();
        }
        [Authorize]
        [HttpPost]
        public IActionResult PassChange(User user, string NewPassword, int id )
        {
            id= Convert.ToInt32(User.FindFirst(ClaimTypes.Sid).Value);
            var old = _sql.Users.SingleOrDefault(x=>x.UserId == id);
            if (old!= null && BCrypt.Net.BCrypt.Verify(user.UserPassword, old.UserPassword))
            {
                old.UserPassword =BCrypt.Net.BCrypt.HashPassword(NewPassword);
                _sql.SaveChanges();
                return RedirectToAction("Login", "User");
            }

            else 
            {
                ModelState.AddModelError("", "Kohne parol sehvdir");
                return View();
            }

        }
    }
}