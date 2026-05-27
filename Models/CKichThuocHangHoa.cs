using System;

namespace OOP_MasterAlone_WPF_Upgrade.Models
{
    public class CKichThuocHangHoa
    {
        public decimal ChieuDaiCm { get; private set; }
        public decimal ChieuRongCm { get; private set; }
        public decimal ChieuCaoCm { get; private set; }

        public CKichThuocHangHoa(decimal chieuDaiCm, decimal chieuRongCm, decimal chieuCaoCm)
        {
            if (chieuDaiCm <= 0 || chieuRongCm <= 0 || chieuCaoCm <= 0)
            {
                throw new ArgumentException("Kich thuoc hang hoa phai lon hon 0.");
            }

            ChieuDaiCm = chieuDaiCm;
            ChieuRongCm = chieuRongCm;
            ChieuCaoCm = chieuCaoCm;
        }

        public decimal tinhCanNangQuyDoi()
        {
            return ChieuDaiCm * ChieuRongCm * ChieuCaoCm / 6000m;
        }
    }
}
