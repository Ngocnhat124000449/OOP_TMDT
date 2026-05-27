using OOP_MasterAlone_WPF_Upgrade.Enums;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CSanPhamThuong : CSanPham
    {
        public CSanPhamThuong(string maSanPham, string tenSanPham, decimal donGiaChuaVat, decimal canNangKg, CKichThuocHangHoa kichThuocHangHoa)
            : base(maSanPham, tenSanPham, donGiaChuaVat, ELoaiSanPham.Thuong, canNangKg, kichThuocHangHoa)
        {
        }

        public override decimal tinhPhiXuLy()
        {
            return 5000m;
        }

        public override decimal tinhPhiTheoLoaiHang(int soLuong)
        {
            return soLuong <= 0 ? 0m : 3000m * soLuong;
        }
    }
}
