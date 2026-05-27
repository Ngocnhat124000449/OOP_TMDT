using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using OOP_MasterAlone_WPF_Upgrade.Enums;
using OOP_MasterAlone_WPF_Upgrade.Models;

namespace OOP_MasterAlone_WPF_Upgrade.Services
{
    public class CBoTraCuuVungGiaoHang
    {
        private readonly Dictionary<string, CVungGiaoHang> bangVung = new Dictionary<string, CVungGiaoHang>(StringComparer.OrdinalIgnoreCase);

        public CBoTraCuuVungGiaoHang()
        {
            napBangVungTuPdfGiaoHang();
        }

        private void napBangVungTuPdfGiaoHang()
        {
            themVung("An Giang", EMaVungGiaoHang.F, 102, 138);
            themVung("BR - Vũng Tàu", EMaVungGiaoHang.F, 102, 138);
            themVung("Bà Rịa - Vũng Tàu", EMaVungGiaoHang.F, 102, 138);
            themVung("Bắc Kạn", EMaVungGiaoHang.C, 72, 126);
            themVung("Bắc Giang", EMaVungGiaoHang.B, 60, 108);
            themVung("Bạc Liêu", EMaVungGiaoHang.F, 114, 150);
            themVung("Bắc Ninh", EMaVungGiaoHang.B, 60, 108);
            themVung("Bến Tre", EMaVungGiaoHang.F, 114, 150);
            themVung("Bình Định", EMaVungGiaoHang.F, 108, 150);
            themVung("Bình Dương", EMaVungGiaoHang.F, 102, 150);
            themVung("Bình Phước", EMaVungGiaoHang.F, 114, 156);
            themVung("Bình Thuận", EMaVungGiaoHang.F, 108, 162);
            themVung("Cà Mau", EMaVungGiaoHang.F, 108, 144);
            themVung("Cần Thơ", EMaVungGiaoHang.F, 102, 138);
            themVung("Cao Bằng", EMaVungGiaoHang.F, 78, 132);
            themVung("Đà Nẵng", EMaVungGiaoHang.F, 90, 144);
            themVung("Đắk Lắk", EMaVungGiaoHang.F, 108, 144);
            themVung("Đắk Nông", EMaVungGiaoHang.F, 114, 168);
            themVung("Điện Biên", EMaVungGiaoHang.F, 90, 126);
            themVung("Đồng Nai", EMaVungGiaoHang.F, 102, 138);
            themVung("Đồng Tháp", EMaVungGiaoHang.F, 108, 144);
            themVung("Gia Lai", EMaVungGiaoHang.F, 108, 144);
            themVung("Hà Giang", EMaVungGiaoHang.F, 84, 132);
            themVung("Hà Nam", EMaVungGiaoHang.B, 60, 114);
            themVung("Hà Nội", EMaVungGiaoHang.B, 54, 90);
            themVung("Hà Tĩnh", EMaVungGiaoHang.F, 102, 150);
            themVung("Hải Dương", EMaVungGiaoHang.B, 54, 90);
            themVung("Hải Phòng", EMaVungGiaoHang.B, 54, 102);
            themVung("Hậu Giang", EMaVungGiaoHang.F, 114, 150);
            themVung("Hồ Chí Minh", EMaVungGiaoHang.F, 102, 126);
            themVung("Hòa Bình", EMaVungGiaoHang.C, 72, 108);
            themVung("Hưng Yên", EMaVungGiaoHang.A, 30, 78);
            themVung("Khánh Hòa", EMaVungGiaoHang.F, 108, 144);
            themVung("Kiên Giang", EMaVungGiaoHang.F, 102, 138);
            themVung("Kon Tum", EMaVungGiaoHang.F, 114, 168);
            themVung("Lai Châu", EMaVungGiaoHang.F, 90, 114);
            themVung("Lâm Đồng", EMaVungGiaoHang.F, 108, 144);
            themVung("Lạng Sơn", EMaVungGiaoHang.C, 72, 108);
            themVung("Lào Cai", EMaVungGiaoHang.F, 84, 132);
            themVung("Long An", EMaVungGiaoHang.F, 108, 132);
            themVung("Nam Định", EMaVungGiaoHang.B, 60, 108);
            themVung("Nghệ An", EMaVungGiaoHang.C, 84, 120);
            themVung("Ninh Bình", EMaVungGiaoHang.B, 60, 114);
            themVung("Ninh Thuận", EMaVungGiaoHang.F, 114, 150);
            themVung("Phú Thọ", EMaVungGiaoHang.C, 72, 108);
            themVung("Phú Yên", EMaVungGiaoHang.F, 102, 138);
            themVung("Quảng Bình", EMaVungGiaoHang.F, 102, 144);
            themVung("Quảng Nam", EMaVungGiaoHang.F, 108, 144);
            themVung("Quảng Ngãi", EMaVungGiaoHang.F, 108, 132);
            themVung("Quảng Ninh", EMaVungGiaoHang.C, 78, 102);
            themVung("Quảng Trị", EMaVungGiaoHang.F, 96, 132);
            themVung("Sóc Trăng", EMaVungGiaoHang.F, 114, 150);
            themVung("Sơn La", EMaVungGiaoHang.F, 84, 138);
            themVung("Tây Ninh", EMaVungGiaoHang.F, 108, 144);
            themVung("Thái Bình", EMaVungGiaoHang.B, 60, 108);
            themVung("Thái Nguyên", EMaVungGiaoHang.C, 72, 108);
            themVung("Thanh Hóa", EMaVungGiaoHang.C, 78, 108);
            themVung("Thừa Thiên Huế", EMaVungGiaoHang.F, 96, 132);
            themVung("Tiền Giang", EMaVungGiaoHang.F, 108, 144);
            themVung("Trà Vinh", EMaVungGiaoHang.F, 114, 150);
            themVung("Tuyên Quang", EMaVungGiaoHang.C, 72, 126);
            themVung("Vĩnh Long", EMaVungGiaoHang.F, 114, 150);
            themVung("Vĩnh Phúc", EMaVungGiaoHang.C, 72, 96);
            themVung("Yên Bái", EMaVungGiaoHang.C, 78, 126);
        }

        private void themVung(string tinhThanhPho, EMaVungGiaoHang maVung, int gioTrungTam, int gioNgoaiThanh)
        {
            CVungGiaoHang vung = new CVungGiaoHang(tinhThanhPho, maVung, gioTrungTam + " gio", gioNgoaiThanh + " gio");
            bangVung[taoKhoaTraCuu(tinhThanhPho)] = vung;
        }

        public CVungGiaoHang traCuuTheoTinhThanhPho(string tinhThanhPho)
        {
            if (string.IsNullOrWhiteSpace(tinhThanhPho))
            {
                throw new ArgumentException("Tinh thanh pho khong duoc de trong.");
            }

            string khoa = taoKhoaTraCuu(tinhThanhPho);
            if (bangVung.TryGetValue(khoa, out CVungGiaoHang? vung))
            {
                return vung;
            }

            return new CVungGiaoHang(tinhThanhPho.Trim(), EMaVungGiaoHang.C, "72 gio", "126 gio");
        }

        public List<string> layDanhSachTinhThanhPho()
        {
            List<string> danhSach = new List<string>();
            foreach (CVungGiaoHang vung in bangVung.Values)
            {
                if (!danhSach.Contains(vung.TinhThanhPho))
                {
                    danhSach.Add(vung.TinhThanhPho);
                }
            }

            danhSach.Sort(StringComparer.CurrentCulture);
            return danhSach;
        }

        private static string taoKhoaTraCuu(string giaTri)
        {
            string normalized = giaTri.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder builder = new StringBuilder();

            foreach (char kyTu in normalized)
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(kyTu);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(kyTu);
                }
            }

            return builder.ToString().Replace("Đ", "D").Replace("đ", "d").Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }
    }
}
