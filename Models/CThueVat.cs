using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public static class CThueVat
    {

        public const decimal THUE_SUAT_VAT = 0.10m;

        public static decimal tinhTienVat(decimal soTienChuaVat)
        {
            if (soTienChuaVat < 0)
            {
                throw new ArgumentException("So tien chua VAT khong duoc am.");
            }

            return soTienChuaVat * THUE_SUAT_VAT;
        }

        public static decimal tinhTienSauVat(decimal soTienChuaVat)
        {
            if (soTienChuaVat < 0)
            {
                throw new ArgumentException("So tien chua VAT khong duoc am.");
            }

            return soTienChuaVat + tinhTienVat(soTienChuaVat);
        }
    }
}
