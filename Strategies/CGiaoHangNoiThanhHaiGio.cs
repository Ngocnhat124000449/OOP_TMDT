namespace OOP_MasterAlone_WPF_Upgrade.Strategies
{
    public class CGiaoHangNoiThanhHaiGio : IPhuongThucGiaoHang
    {
        public decimal tinhPhiPhuongThuc(decimal phiTheoBangGia)
        {
            return phiTheoBangGia * 0.5m + 30000m;
        }

        public string layTenPhuongThuc()
        {
            return "Giao noi thanh 2 gio";
        }

        public override string ToString()
        {
            return layTenPhuongThuc();
        }
    }
}
