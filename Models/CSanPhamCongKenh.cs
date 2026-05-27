using OOP_MasterAlone_WPF_Upgrade.Enums;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CSanPhamCongKenh : CSanPham
    {
        public CSanPhamCongKenh(string maSanPham, string tenSanPham, decimal donGiaChuaVat, decimal canNangKg, CKichThuocHangHoa kichThuocHangHoa)
            : base(maSanPham, tenSanPham, donGiaChuaVat, ELoaiSanPham.CongKenh, canNangKg, kichThuocHangHoa)
        {
        }

        public override decimal tinhPhiXuLy()
        {
            return 15000m;
        }

        public override decimal tinhPhiTheoLoaiHang(int soLuong)
        {
            return soLuong <= 0 ? 0m : 30000m * soLuong;
        }
    }
}
