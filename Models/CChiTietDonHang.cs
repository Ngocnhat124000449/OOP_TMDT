using System;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CChiTietDonHang
    {
        private int soLuong;

        public CSanPham SanPham { get; private set; }

        public int SoLuong
        {
            get { return soLuong; }
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("So luong phai lon hon 0.");
                }

                soLuong = value;
            }
        }

        public CChiTietDonHang(CSanPham sanPham, int soLuong)
        {
            SanPham = sanPham ?? throw new ArgumentNullException(nameof(sanPham));
            SoLuong = soLuong;
        }

        public void doiSoLuong(int soLuongMoi)
        {
            SoLuong = soLuongMoi;
        }

        public decimal tinhTienHangChuaVat()
        {
            return SanPham.DonGiaChuaVat * SoLuong;
        }

        public decimal tinhVatSanPham()
        {
            return SanPham.tinhTienVatSanPham(SoLuong);
        }

        public decimal tinhTienHangSauVat()
        {
            return SanPham.tinhTienSauVat(SoLuong);
        }

        public decimal tinhPhiXuLy()
        {
            return SanPham.tinhPhiXuLy() * SoLuong;
        }

        public decimal tinhPhiTheoLoaiHang()
        {
            return SanPham.tinhPhiTheoLoaiHang(SoLuong);
        }

        public decimal tinhCanNangTinhCuoc()
        {
            return SanPham.tinhCanNangTinhCuoc() * SoLuong;
        }
    }
}
