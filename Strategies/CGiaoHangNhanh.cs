namespace OOP_MasterAlone_WPF_Upgrade.Strategies
{
    public class CGiaoHangNhanh : IPhuongThucGiaoHang
    {
        public decimal tinhPhiPhuongThuc(decimal phiTheoBangGia)
        {
            return phiTheoBangGia * 0.25m;
        }

        public string layTenPhuongThuc()
        {
            return "Giao hang nhanh";
        }

        public override string ToString()
        {
            return layTenPhuongThuc();
        }
    }
}
