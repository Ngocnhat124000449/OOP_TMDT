using System;
using OOP_MasterAlone_WPF_Upgrade.Enums;
using OOP_MasterAlone_WPF_Upgrade.Models;

namespace OOP_MasterAlone_WPF_Upgrade.Factories
{
    public class CBoTaoSanPham
    {
        public CSanPham taoSanPham(ELoaiSanPham loaiSanPham, string maSanPham, string tenSanPham, decimal donGiaChuaVat, decimal canNangKg, decimal chieuDaiCm, decimal chieuRongCm, decimal chieuCaoCm)
        {
            CKichThuocHangHoa kichThuoc = new CKichThuocHangHoa(chieuDaiCm, chieuRongCm, chieuCaoCm);

            switch (loaiSanPham)
            {
                case ELoaiSanPham.Thuong:
                    return new CSanPhamThuong(maSanPham, tenSanPham, donGiaChuaVat, canNangKg, kichThuoc);
                case ELoaiSanPham.DeVo:
                    return new CSanPhamDeVo(maSanPham, tenSanPham, donGiaChuaVat, canNangKg, kichThuoc);
                case ELoaiSanPham.CongKenh:
                    return new CSanPhamCongKenh(maSanPham, tenSanPham, donGiaChuaVat, canNangKg, kichThuoc);
                case ELoaiSanPham.DienTu:
                    return new CSanPhamDienTu(maSanPham, tenSanPham, donGiaChuaVat, canNangKg, kichThuoc);
                default:
                    throw new ArgumentOutOfRangeException(nameof(loaiSanPham));
            }
        }
    }
}
