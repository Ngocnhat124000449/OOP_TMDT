using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OOP_MasterAlone_WPF_Upgrade.Services;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CDonHang
    {
        private readonly List<CChiTietDonHang> danhSachChiTietDonHang = new List<CChiTietDonHang>();
        private readonly CBoTinhPhiGiaoHang boTinhPhiGiaoHang;

        public CKhachHang KhachHang { get; private set; }
        public CThongTinGiaoHang ThongTinGiaoHang { get; private set; }
        public IReadOnlyList<CChiTietDonHang> DanhSachChiTietDonHang => danhSachChiTietDonHang;

        public CDonHang(CKhachHang khachHang, CThongTinGiaoHang thongTinGiaoHang, CBoTinhPhiGiaoHang boTinhPhiGiaoHang)
        {
            KhachHang = khachHang ?? throw new ArgumentNullException(nameof(khachHang));
            ThongTinGiaoHang = thongTinGiaoHang ?? throw new ArgumentNullException(nameof(thongTinGiaoHang));
            this.boTinhPhiGiaoHang = boTinhPhiGiaoHang ?? throw new ArgumentNullException(nameof(boTinhPhiGiaoHang));
        }

        public void themSanPham(CSanPham sanPham, int soLuong)
        {
            CChiTietDonHang? chiTiet = danhSachChiTietDonHang.FirstOrDefault(x => x.SanPham.MaSanPham == sanPham.MaSanPham);
            if (chiTiet == null)
            {
                danhSachChiTietDonHang.Add(new CChiTietDonHang(sanPham, soLuong));
                return;
            }

            chiTiet.doiSoLuong(chiTiet.SoLuong + soLuong);
        }

        public void xoaSanPham(string maSanPham)
        {
            CChiTietDonHang? chiTiet = danhSachChiTietDonHang.FirstOrDefault(x => x.SanPham.MaSanPham == maSanPham);
            if (chiTiet != null)
            {
                danhSachChiTietDonHang.Remove(chiTiet);
            }
        }

        public void doiSoLuong(string maSanPham, int soLuong)
        {
            CChiTietDonHang? chiTiet = danhSachChiTietDonHang.FirstOrDefault(x => x.SanPham.MaSanPham == maSanPham);
            if (chiTiet == null)
            {
                throw new ArgumentException("Khong tim thay san pham trong don hang.");
            }

            chiTiet.doiSoLuong(soLuong);
        }

        public decimal tinhTongTienHangChuaVat()
        {
            return danhSachChiTietDonHang.Sum(x => x.tinhTienHangChuaVat());
        }

        public decimal tinhTongVatSanPham()
        {
            return danhSachChiTietDonHang.Sum(x => x.tinhVatSanPham());
        }

        public decimal tinhTongTienHangSauVat()
        {
            return danhSachChiTietDonHang.Sum(x => x.tinhTienHangSauVat());
        }

        public CChiTietPhiGiaoHang layChiTietPhiGiaoHang()
        {
            return boTinhPhiGiaoHang.tinhPhiGiaoHang(this);
        }

        public decimal tinhTongThanhToan()
        {
            return tinhTongTienHangSauVat() + layChiTietPhiGiaoHang().PhiGiaoHangSauVat;
        }

        public string xuatNoiDungHoaDonDangText()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("HOA DON BAN HANG");
            builder.AppendLine("Khach hang: " + KhachHang.HoTen);
            builder.AppendLine("So dien thoai: " + KhachHang.SoDienThoai);
            builder.AppendLine("Dia chi: " + KhachHang.DiaChiGiaoHang.layDiaChiDayDu());
            builder.AppendLine("Tinh thanh: " + ThongTinGiaoHang.VungGiaoHang.TinhThanhPho);
            builder.AppendLine("Ma vung: " + ThongTinGiaoHang.VungGiaoHang.MaVung);
            builder.AppendLine("Phuong thuc giao: " + ThongTinGiaoHang.PhuongThucGiaoHang.layTenPhuongThuc());
            builder.AppendLine();

            foreach (CChiTietDonHang chiTiet in danhSachChiTietDonHang)
            {
                builder.AppendLine(chiTiet.SanPham.TenSanPham + " x " + chiTiet.SoLuong);
                builder.AppendLine("  Tien hang chua VAT: " + chiTiet.tinhTienHangChuaVat().ToString("N0") + " VND");
                builder.AppendLine("  VAT san pham: " + chiTiet.tinhVatSanPham().ToString("N0") + " VND");
                builder.AppendLine("  Tien hang sau VAT: " + chiTiet.tinhTienHangSauVat().ToString("N0") + " VND");
            }

            CChiTietPhiGiaoHang phi = layChiTietPhiGiaoHang(); 
            builder.AppendLine();
            builder.AppendLine("CHI TIET TIEN HANG");
            builder.AppendLine("Tong tien hang chua VAT: " + tinhTongTienHangChuaVat().ToString("N0") + " VND");
            builder.AppendLine("Tong VAT san pham: " + tinhTongVatSanPham().ToString("N0") + " VND");
            builder.AppendLine("Tien hang sau VAT: " + tinhTongTienHangSauVat().ToString("N0") + " VND");
            builder.AppendLine();
            builder.AppendLine("CHI TIET PHI GIAO HANG");
            builder.AppendLine("Can nang tinh cuoc: " + phi.CanNangTinhCuoc.ToString("N1") + " kg");
            builder.AppendLine("Phi theo bang gia: " + phi.PhiTheoBangGia.ToString("N0") + " VND");
            builder.AppendLine("Phi theo loai hang: " + phi.PhiTheoLoaiHang.ToString("N0") + " VND");
            builder.AppendLine("Phi phuong thuc giao hang: " + phi.PhiPhuongThucGiaoHang.ToString("N0") + " VND");
            builder.AppendLine("Phu phi nhien lieu: " + phi.PhuPhiNhienLieu.ToString("N0") + " VND");
            builder.AppendLine("Phu phi vuot trong luong: " + phi.PhuPhiVuotTrongLuong.ToString("N0") + " VND");
            builder.AppendLine("Phu phi vung sau vung xa: " + phi.PhuPhiVungSauVungXa.ToString("N0") + " VND");
            builder.AppendLine("Phu phi hang dac biet: " + phi.PhuPhiHangDacBiet.ToString("N0") + " VND");
            builder.AppendLine("Phi giao hang chua VAT: " + phi.PhiGiaoHangChuaVat.ToString("N0") + " VND");
            builder.AppendLine("VAT giao hang: " + phi.VatGiaoHang.ToString("N0") + " VND");
            builder.AppendLine("Phi giao hang sau VAT: " + phi.PhiGiaoHangSauVat.ToString("N0") + " VND");
            builder.AppendLine();
            builder.AppendLine("Tong thanh toan: " + tinhTongThanhToan().ToString("N0") + " VND");
            return builder.ToString();
        }
    }
}
