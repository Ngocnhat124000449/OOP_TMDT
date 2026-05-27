using System;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CDiaChiGiaoHang
    {
        public string DiaChiChiTiet { get; private set; }
        public string PhuongXa { get; private set; }
        public string QuanHuyen { get; private set; }
        public string TinhThanhPho { get; private set; }
        public bool LaVungSauVungXa { get; private set; }

        public CDiaChiGiaoHang(string diaChiChiTiet, string phuongXa, string quanHuyen, string tinhThanhPho, bool laVungSauVungXa)
        {
            if (string.IsNullOrWhiteSpace(diaChiChiTiet) || string.IsNullOrWhiteSpace(tinhThanhPho))
            {
                throw new ArgumentException("Dia chi chi tiet va tinh thanh pho khong duoc de trong.");
            }

            DiaChiChiTiet = diaChiChiTiet;
            PhuongXa = phuongXa ?? string.Empty;
            QuanHuyen = quanHuyen ?? string.Empty;
            TinhThanhPho = tinhThanhPho;
            LaVungSauVungXa = laVungSauVungXa;
        }

        public string layDiaChiDayDu()
        {
            return DiaChiChiTiet + ", " + PhuongXa + ", " + QuanHuyen + ", " + TinhThanhPho;
        }
    }
}
