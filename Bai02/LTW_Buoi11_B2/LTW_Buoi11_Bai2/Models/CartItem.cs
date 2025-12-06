using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTW_Buoi11_B2.Models
{
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string Anh { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien
        {
            get
            {
                return SoLuong * Gia;
            }
        }
        InteriorDecorationDBEntities data = new InteriorDecorationDBEntities();
        public CartItem(int id)
        {
            SanPham sp = data.SanPhams.FirstOrDefault(x => x.MaSanPham == id);
            if (sp != null)
            {
                MaSP = sp.MaSanPham;
                TenSP = sp.TenSanPham;
                Anh = sp.HinhDaiDien;
                Gia = sp.Gia;
                SoLuong = 1;
            }
        }
    }
}