using System;
using OOP_MasterAlone_WPF_Upgrade.Strategies;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CThongTinGiaoHang
    {
        public CDiaChiGiaoHang DiaChiGiaoHang { get; private set; }
        public CVungGiaoHang VungGiaoHang { get; private set; }
        public IPhuongThucGiaoHang PhuongThucGiaoHang { get; private set; }

        public CThongTinGiaoHang(CDiaChiGiaoHang diaChiGiaoHang, CVungGiaoHang vungGiaoHang, IPhuongThucGiaoHang phuongThucGiaoHang)
        {
            DiaChiGiaoHang = diaChiGiaoHang ?? throw new ArgumentNullException(nameof(diaChiGiaoHang));
            VungGiaoHang = vungGiaoHang ?? throw new ArgumentNullException(nameof(vungGiaoHang));
            PhuongThucGiaoHang = phuongThucGiaoHang ?? throw new ArgumentNullException(nameof(phuongThucGiaoHang));
        }
    }
}
