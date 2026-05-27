using System;
using OOP_MasterAlone_WPF_Upgrade.Enums;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CVungGiaoHang
    {
        public string TinhThanhPho { get; private set; }
        public EMaVungGiaoHang MaVung { get; private set; }
        public string ThoiGianGiaoTrongTrungTam { get; private set; }
        public string ThoiGianGiaoNgoaiThanh { get; private set; }

        public CVungGiaoHang(string tinhThanhPho, EMaVungGiaoHang maVung, string thoiGianGiaoTrongTrungTam, string thoiGianGiaoNgoaiThanh)
        {
            if (string.IsNullOrWhiteSpace(tinhThanhPho))
            {
                throw new ArgumentException("Tinh thanh pho khong duoc de trong.");
            }

            TinhThanhPho = tinhThanhPho;
            MaVung = maVung;
            ThoiGianGiaoTrongTrungTam = thoiGianGiaoTrongTrungTam;
            ThoiGianGiaoNgoaiThanh = thoiGianGiaoNgoaiThanh;
        }
    }
}
