using System;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CKhachHang
    {
        public string HoTen { get; private set; }
        public string SoDienThoai { get; private set; }
        public CDiaChiGiaoHang DiaChiGiaoHang { get; private set; }

        public CKhachHang(string hoTen, string soDienThoai, CDiaChiGiaoHang diaChiGiaoHang)
        {
            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(soDienThoai))
            {
                throw new ArgumentException("Ho ten va so dien thoai khong duoc de trong.");
            }

            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            DiaChiGiaoHang = diaChiGiaoHang ?? throw new ArgumentNullException(nameof(diaChiGiaoHang));
        }
    }
}
