using System;
using System.Collections.Generic;
using OOP_MasterAlone_WPF_Upgrade.Enums;

namespace OOP_MasterAlone_WPF_Upgrade.Services
{
    public class CBangGiaVanChuyen
    {
        private readonly Dictionary<EMaVungGiaoHang, decimal[]> bangGia = new Dictionary<EMaVungGiaoHang, decimal[]>
        {
            { EMaVungGiaoHang.A, new[] { 22000m, 28000m, 34000m, 40000m, 6000m } },
            { EMaVungGiaoHang.B, new[] { 30000m, 38000m, 46000m, 54000m, 8000m } },
            { EMaVungGiaoHang.C, new[] { 38000m, 48000m, 58000m, 68000m, 10000m } },
            { EMaVungGiaoHang.F, new[] { 50000m, 65000m, 80000m, 95000m, 15000m } }
        };

        public decimal lamTronCanNangLenNuaKg(decimal canNangKg)
        {
            if (canNangKg <= 0)
            {
                throw new ArgumentException("Can nang tinh cuoc phai lon hon 0.");
            }

            return Math.Ceiling(canNangKg * 2m) / 2m;
        }

        public decimal tinhPhiTheoBangGia(decimal canNangKg, EMaVungGiaoHang maVung)
        {
            decimal canNangDaLamTron = lamTronCanNangLenNuaKg(canNangKg);
            decimal[] gia = bangGia[maVung];

            if (canNangDaLamTron <= 0.5m)
            {
                return gia[0];
            }

            if (canNangDaLamTron <= 1m)
            {
                return gia[1];
            }

            if (canNangDaLamTron <= 1.5m)
            {
                return gia[2];
            }

            if (canNangDaLamTron <= 2m)
            {
                return gia[3];
            }

            decimal soNacVuot = Math.Ceiling((canNangDaLamTron - 2m) / 0.5m);
            return gia[3] + soNacVuot * gia[4];
        }

        public decimal tinhPhuPhiVuotTrongLuong(decimal canNangKg)
        {
            return canNangKg > 20m ? (canNangKg - 20m) * 5000m : 0m;
        }
    }
}
