using System.Collections.Generic;
using OOP_MasterAlone_WPF_Upgrade.Models;

namespace OOP_MasterAlone_WPF_Upgrade.Services
{
    public interface ISanPhamDataSource
    {
        List<CSanPham> docDanhSachSanPham(string duongDanTapTin);

        void ghiDanhSachSanPham(string duongDanTapTin, IEnumerable<CSanPham> danhSachSanPham);
    }
}
