using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Buoi11_B3.Models;
namespace LTW_Buoi11_B3.Controllers
{
    public class HomeController : Controller
    {
        InteriorDecorationDBEntities data = new InteriorDecorationDBEntities();
        public ActionResult Index()
        {
            return View(data.SanPhams.ToList());
        }

        public ActionResult _ChuDe()
        {

            return PartialView(data.DanhMucs.ToList());
        }
        public ActionResult Details(int id)
        {
            SanPham sp = data.SanPhams.FirstOrDefault(x => x.MaSanPham == id);
            List<SanPham> list = data.SanPhams.Where(x => x.MaDanhMuc == sp.MaDanhMuc && x.MaSanPham != sp.MaSanPham).ToList();
            ViewBag.SanPham = list;
            return View(sp);
        }
    }
}