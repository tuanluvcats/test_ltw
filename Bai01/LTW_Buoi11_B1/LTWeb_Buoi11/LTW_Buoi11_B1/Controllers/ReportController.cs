using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Buoi11_B1.Models;
using LTW_Buoi11_B1.ViewModel;
namespace LTW_Buoi11_B1.Controllers
{
    public class ReportController : Controller
    {
        QuanLyBanHangEntities1 data = new QuanLyBanHangEntities1();
        // GET: Report
        public ActionResult DoanhThu(DateTime? fromdate,DateTime? todate)
        {
            if(fromdate == null ) fromdate= DateTime.Now.Date;
            if(todate == null ) todate= DateTime.Now.Date;
            var danhsach = data.tbl_HoaDon.Where(m=>m.NgayHoaDon >=fromdate && m.NgayHoaDon<=todate).Include("tbl_ChiTiet.tbl_SanPham").ToList();
            decimal tongthu = 0;
            foreach(var m in danhsach)
            {
                tongthu += (decimal)m.tbl_ChiTiet.Sum(a => a.SoLuong * a.tbl_SanPham.Dongia);
            }
            ViewBag.fromdate = fromdate;
            ViewBag.todate=todate;
            ViewBag.tongthu=tongthu;
            return View(danhsach);
        }
        public ActionResult BaoCaoSanPham()
        {
            var query = from ct in data.tbl_ChiTiet group ct by ct.MaSP into g select new
                        {
                            MaSP = g.Key, 
                            TongSoLuong = g.Sum(x => x.SoLuong),
                            GiaBan = g.FirstOrDefault().tbl_SanPham.Dongia
                        };
            var listSanPhamBanChay = query.ToList().Select(x => new SanPhamBaoCaoViewModel
            {
                MaSP = x.MaSP,
                SoLuongBan = x.TongSoLuong,
                DoanhThu = x.TongSoLuong * x.GiaBan
            }).OrderByDescending(x => x.SoLuongBan).ToList(); 
            foreach (var item in listSanPhamBanChay)
            {
                var sp = data.tbl_SanPham.Find(item.MaSP);
                if (sp != null) item.TenSP = sp.TenSP;
            }

            return View(listSanPhamBanChay);
        }
        public ActionResult TraCuuDonHang()
        {
            return View();
        }
        [HttpPost]
        public ActionResult TraCuuDonHang(string sdt)
        {
            var khach = data.tbl_KhachHang.FirstOrDefault(k => k.SoDienThoai == sdt);
            if (khach == null)
            {
                ViewBag.Error = "Số điện thoại này chưa mua hàng bao giờ!";
                return View(); 
            }
            var lichSu = data.tbl_HoaDon.Where(h => h.MaKH == khach.MaKhachHang).Include("tbl_ChiTiet.tbl_SanPham")
                .OrderByDescending(h => h.NgayHoaDon).ToList();
            ViewBag.KhachHang = khach;
            return View("KetQuaLichSu", lichSu);
        }
    }
}