using OOP_MasterAlone_WPF_Upgrade.Enums;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CSanPhamDeVo : CSanPham
    {
        public CSanPhamDeVo(string maSanPham, string tenSanPham, decimal donGiaChuaVat, decimal canNangKg, CKichThuocHangHoa kichThuocHangHoa)
            : base(maSanPham, tenSanPham, donGiaChuaVat, ELoaiSanPham.DeVo, canNangKg, kichThuocHangHoa)
        {
        }

        public override decimal tinhPhiXuLy()
        {
            return 10000m;
        }

        public override decimal tinhPhiTheoLoaiHang(int soLuong)
        {
            return soLuong <= 0 ? 0m : 20000m * soLuong;
        }
    }
}
