using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Buoi11_B2.Models;
namespace LTW_Buoi11_B2.Controllers
{
    public class CartController : Controller
    {
        // GET: Cart
        InteriorDecorationDBEntities data = new InteriorDecorationDBEntities();
        public ActionResult Index()
        {
            Cart cart;
            if (Session["Cart"] == null)
            {
                cart = new Cart();
            }
            else
            {
                cart = (Cart)Session["Cart"];
            }
            return View(cart);
        }
        public ActionResult AddToCart(int id)
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "User");
            }
            Cart cart;
            if (Session["Cart"] == null)
            {
                cart = new Cart();
            }
            else
            {
                cart = (Cart)Session["Cart"];
            }
            int ketqua = cart.Them(id);
            if (ketqua == -1)
            {
                ViewBag.Error = "Lỗi ! Không thêm được";
            }
            else
            {
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index", "Home");
        }
        public ActionResult UpdateSL(int id, int type)
        {
            Cart cart;
            if (Session["Cart"] == null)
            {
                cart = new Cart();
            }
            else
            {
                cart = (Cart)Session["Cart"];
            }
            int ketqua = -1;
            if (type == 0)
            {
                ketqua = cart.Giam(id);
            }
            else
            {
                ketqua = cart.Them(id);
            }
            if (ketqua == -1)
            {
                ViewBag.Error = "Lỗi !";
            }
            else
            {
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index", "Cart");
        }
        public ActionResult Xoa(int id)
        {
            Cart cart;
            if (Session["Cart"] == null)
            {
                cart = new Cart();
            }
            else
            {
                cart = (Cart)Session["Cart"];
            }
            int ketqua = cart.Xoa(id);
            if (ketqua == -1)
            {
                ViewBag.Error = "Lỗi!";
            }
            else
            {
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index", "Cart");
        }
        public ActionResult ThanhToan()
        {
            Cart cart;
            if (Session["Cart"] == null)
            {
                cart = new Cart();
            }
            else
            {
                cart = (Cart)Session["Cart"];
            }
            KhachHang kh = (KhachHang)Session["User"];
            DonHang dh = new DonHang()
            {
                MaKhachHang = kh.MaKhachHang,
                NgayDatHang = DateTime.Now,
                TongTien = cart.TongThanhTien(),
                TrangThai = "",
                DiaChiGiaoHang = kh.DiaChi
            };
            data.DonHangs.Add(dh);
            data.SaveChanges();
            foreach (var sp in cart.list)
            {
                ChiTietDonHang ct = new ChiTietDonHang()
                {
                    MaDonHang = dh.MaDonHang,
                    MaSanPham = sp.MaSP,
                    SoLuong = sp.SoLuong,
                    DonGia = sp.Gia
                };
                data.ChiTietDonHangs.Add(ct);
            }
            data.SaveChanges();
            Session["Cart"] = new Cart();
            return View("ThanhToanThanhCong");
        }
        public ActionResult XoaTatCa()
        {
            Session["Cart"] = null;
            return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        public ActionResult UpdateCart(int[] maSP, int[] txtSoLuong)
        {
            if (Session["Cart"] != null)
            {
                Cart cart = (Cart)Session["Cart"];
                for (int i = 0; i < maSP.Length; i++)
                {
                    var item = cart.list.Find(s => s.MaSP == maSP[i]);
                    if (item != null)
                    {
                        item.SoLuong = txtSoLuong[i]; 
                    }
                }
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index", "Cart");
        }
    }
}