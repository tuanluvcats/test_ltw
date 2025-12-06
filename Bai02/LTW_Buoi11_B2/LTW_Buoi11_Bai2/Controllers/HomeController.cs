using LTW_Buoi11_B2.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace LTW_Buoi11_B2.Controllers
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

        public ActionResult TimKiemTheoDanhMuc(int id)
        {
            List<SanPham> danhmuc = data.SanPhams.Where(x => x.MaSanPham == id).ToList();
            return View("Index", danhmuc);
        }
        public ActionResult TimKiemTheoTen(string key)
        {
            List<SanPham> sanpham = data.SanPhams.Where(x => x.TenSanPham.ToLower().Contains(key.ToLower())).ToList();
            return View("Index", sanpham);
        }

        [HttpGet]
        public ActionResult TimKiemNangCao()
        {
            ViewBag.ListDanhMuc = new SelectList(data.DanhMucs.ToList(), "MaDanhMuc", "TenDanhMuc");
            return View();
        }
        [HttpPost]
        public ActionResult TimKiemNangCao(string key, int? DanhMuc, string price, string Gia)
        {
            var list = data.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(key))
            {
                string keyword = key.ToLower();
                list = list.Where(x => x.TenSanPham.ToLower().Contains(keyword));
            }

            if (DanhMuc.HasValue && DanhMuc.Value > 0)
                list = list.Where(x => x.MaDanhMuc == DanhMuc.Value); // ten
            // 2. Lọc theo giá (Mới)
            decimal minPrice = 0;
            decimal maxPrice = decimal.MaxValue;

            switch (price)
            {
                case "0": // 0-60000
                    minPrice = 0;
                    maxPrice = 60000;
                    list = list.Where(x => x.Gia >= minPrice && x.Gia <= maxPrice);
                    break;
                case "1": // 60000-120000
                    minPrice = 60000;
                    maxPrice = 120000;
                    list = list.Where(x => x.Gia >= minPrice && x.Gia <= maxPrice);
                    break;
                case "2": // 120000 trở lên
                    minPrice = 120000;
                    list = list.Where(x => x.Gia >= minPrice);
                    break;
            }
            if (Gia == "0")
            {
                list = list.OrderBy(x => x.Gia);
            }
            else if (Gia == "1")
            {
                list = list.OrderByDescending(x => x.Gia);
            }

            return View("Index", list.ToList());
        }
        public ActionResult Details(int id)
        {
            SanPham sp = data.SanPhams.FirstOrDefault(x => x.MaSanPham == id);
            List<SanPham> list = data.SanPhams.Where(x => x.MaDanhMuc == sp.MaDanhMuc && x.MaSanPham != sp.MaSanPham).ToList();
            ViewBag.SanPham = list;
            return View(sp);
        }
        [HttpGet]
        public ActionResult ThemSanPham()
        {
            ViewBag.ListLoai = new SelectList(data.DanhMucs.ToList().OrderBy(n => n.TenDanhMuc), "MaDanhMuc", "TenDanhMuc");

            return View();
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemSanPham(SanPham sp, HttpPostedFileBase fileupload)
        {
            ViewBag.ListLoai = new SelectList(data.DanhMucs.ToList().OrderBy(n => n.TenDanhMuc), "MaDanhMuc", "TenDanhMuc");
            if (fileupload == null)
            {
                ViewBag.ThongBao = "Vui lòng chọn ảnh bìa!";
                return View();
            }

            if (ModelState.IsValid)
            {
                var filename = Path.GetFileName(fileupload.FileName);
                var path = Path.Combine(Server.MapPath("~/Content/images/products/"), filename);

                if (System.IO.File.Exists(path))
                {
                    ViewBag.ThongBao = "Hình ảnh đã tồn tại!";
                }
                else
                {
                    fileupload.SaveAs(path);
                }

                sp.HinhDaiDien = filename;
                data.SanPhams.Add(sp);
                data.SaveChanges();
                ViewBag.ThongBao = "Thêm sản phẩm thành công!";
            }

            return RedirectToAction("Index", "Home");
        }
    }
}