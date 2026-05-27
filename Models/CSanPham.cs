using System;
using OOP_MasterAlone_WPF_Upgrade.Enums;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public abstract class CSanPham
    {
        private string maSanPham = string.Empty;
        private string tenSanPham = string.Empty;
        private decimal donGiaChuaVat;
        private decimal canNangKg;
        private CKichThuocHangHoa kichThuocHangHoa = new CKichThuocHangHoa(1m, 1m, 1m);

        public string MaSanPham
        {
            get { return maSanPham; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ma san pham khong duoc de trong.");
                }

                maSanPham = value;
            }
        }

        public string TenSanPham
        {
            get { return tenSanPham; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ten san pham khong duoc de trong.");
                }

                tenSanPham = value;
            }
        }

        public decimal DonGiaChuaVat
        {
            get { return donGiaChuaVat; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Don gia chua VAT khong duoc am.");
                }

                donGiaChuaVat = value;
            }
        }

        public ELoaiSanPham LoaiSanPham { get; private set; }

        public decimal CanNangKg
        {
            get { return canNangKg; }
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Can nang phai lon hon 0.");
                }

                canNangKg = value;
            }
        }

        public CKichThuocHangHoa KichThuocHangHoa
        {
            get { return kichThuocHangHoa; }
            private set { kichThuocHangHoa = value ?? throw new ArgumentNullException(nameof(value)); }
        }

        protected CSanPham(string maSanPham, string tenSanPham, decimal donGiaChuaVat, ELoaiSanPham loaiSanPham, decimal canNangKg, CKichThuocHangHoa kichThuocHangHoa)
        {
            MaSanPham = maSanPham;
            TenSanPham = tenSanPham;
            DonGiaChuaVat = donGiaChuaVat;
            LoaiSanPham = loaiSanPham;
            CanNangKg = canNangKg;
            KichThuocHangHoa = kichThuocHangHoa;
        }

        public decimal tinhCanNangQuyDoi()
        {
            return KichThuocHangHoa.tinhCanNangQuyDoi();
        }

        public decimal tinhCanNangTinhCuoc()
        {
            decimal canNangQuyDoi = tinhCanNangQuyDoi();
            return canNangQuyDoi > CanNangKg ? canNangQuyDoi : CanNangKg;
        }

        public decimal tinhTienVatSanPham(int soLuong)
        {
            return soLuong <= 0 ? 0m : DonGiaChuaVat * soLuong * CThueVat.THUE_SUAT_VAT;
        }

        public decimal tinhTienSauVat(int soLuong)
        {
            return soLuong <= 0 ? 0m : DonGiaChuaVat * soLuong + tinhTienVatSanPham(soLuong);
        }

        public abstract decimal tinhPhiXuLy();

        public abstract decimal tinhPhiTheoLoaiHang(int soLuong);

        public virtual decimal tinhPhuPhiHangDacBiet(int soLuong)
        {
            return 0m;
        }

        public virtual string layThongTin()
        {
            return MaSanPham + " - " + TenSanPham + " - " + DonGiaChuaVat.ToString("N0") + " VND - " + LoaiSanPham;
        }
    }
}
