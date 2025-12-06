using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Buoi11_B2.Models;
namespace LTW_Buoi11_B2.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        InteriorDecorationDBEntities data = new InteriorDecorationDBEntities();
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult LoginOnSubmit(FormCollection collection)
        {
            var email = collection["Email"];
            var matkhau = collection["MatKhau"];

            KhachHang kh = data.KhachHangs.FirstOrDefault(x => x.MatKhau == matkhau && x.Email == email);

            if (kh == null)
            {
                ViewBag.Error = "Thông tin mật khẩu hoặc email không đúng!";
                return View("Login");
            }
            else
            {
                Session["UserName"] = kh.HoTen;
                Session["User"] = kh;
                return RedirectToAction("Index", "Home");
            }
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}