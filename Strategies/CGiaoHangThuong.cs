namespace OOP_MasterAlone_WPF_Upgrade.Strategies
{
    public class CGiaoHangThuong : IPhuongThucGiaoHang
    {
        public decimal tinhPhiPhuongThuc(decimal phiTheoBangGia)
        {
            return 0m;
        }

        public string layTenPhuongThuc()
        {
            return "Giao hang thuong";
        }

        public override string ToString()
        {
            return layTenPhuongThuc();
        }
    }
}
