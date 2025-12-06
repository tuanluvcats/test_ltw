using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Buoi11_B1.Models;
namespace LTW_Buoi11_B1.Controllers
{
    public class HomeController : Controller
    {
        QuanLyBanHangEntities1 data = new QuanLyBanHangEntities1();
        public ActionResult Index(string status)
        {
            var ds = data.tbl_HoaDon.Include("tbl_KhachHang").Include("tbl_ChiTiet.tbl_SanPham").ToList();

            if (status == "chuagiao")
                ds = ds.Where(x => x.TinhTrang == "Chưa giao" || x.TinhTrang == null).ToList();
            else if (status == "danggiao")
                ds = ds.Where(x => x.TinhTrang == "Đang giao").ToList();
            else if (status == "dagiao")
                ds = ds.Where(x => x.TinhTrang == "Đã giao").ToList();

            return View(ds);
        }

        [HttpPost]
        public ActionResult UpdateDelivery(string[] selectedIds)
        {
            if (selectedIds != null)
            {
                foreach (var ma in selectedIds)
                {
                    var don = data.tbl_HoaDon.Find(ma);
                    if (don != null)
                    {
                        var dschitiet= data.tbl_ChiTiet.Where(m=>m.MaHD==ma).ToList();
                        foreach(var d in dschitiet)
                        {
                            d.NgayThanhToan=DateTime.Now;
                        }
                        don.TinhTrang = "Đang giao";
                    }
                }

                data.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}