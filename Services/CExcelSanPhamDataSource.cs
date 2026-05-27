using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using OOP_MasterAlone_WPF_Upgrade.Enums;
using OOP_MasterAlone_WPF_Upgrade.Factories;
using OOP_MasterAlone_WPF_Upgrade.Models;

namespace OOP_MasterAlone_WPF_Upgrade.Services
{
    public class CExcelSanPhamDataSource : ISanPhamDataSource
    {
        private readonly CBoTaoSanPham boTaoSanPham = new CBoTaoSanPham();

        public List<CSanPham> docDanhSachSanPham(string duongDanTapTin)
        {
            if (Path.GetExtension(duongDanTapTin).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return docDanhSachSanPhamTuXlsx(duongDanTapTin);
            }

            List<CSanPham> danhSach = new List<CSanPham>();
            if (!File.Exists(duongDanTapTin))
            {
                return danhSach;
            }

            string[] dongDuLieu = File.ReadAllLines(duongDanTapTin);
            for (int i = 1; i < dongDuLieu.Length; i++)
            {
                string[] cot = dongDuLieu[i].Split(',');
                if (cot.Length < 8)
                {
                    continue;
                }

                ELoaiSanPham loai = Enum.Parse<ELoaiSanPham>(cot[3], true);
                danhSach.Add(boTaoSanPham.taoSanPham(
                    loai,
                    cot[0],
                    cot[1],
                    decimal.Parse(cot[2], CultureInfo.InvariantCulture),
                    decimal.Parse(cot[4], CultureInfo.InvariantCulture),
                    decimal.Parse(cot[5], CultureInfo.InvariantCulture),
                    decimal.Parse(cot[6], CultureInfo.InvariantCulture),
                    decimal.Parse(cot[7], CultureInfo.InvariantCulture)));
            }

            return danhSach;
        }

        private List<CSanPham> docDanhSachSanPhamTuXlsx(string duongDanTapTin)
        {
            List<CSanPham> danhSach = new List<CSanPham>();
            if (!File.Exists(duongDanTapTin))
            {
                return danhSach;
            }

            using ZipArchive archive = ZipFile.OpenRead(duongDanTapTin);
            List<string> sharedStrings = docSharedStrings(archive);
            ZipArchiveEntry? sheetEntry = archive.GetEntry("xl/worksheets/sheet1.xml");
            if (sheetEntry == null)
            {
                return danhSach;
            }

            XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            using Stream sheetStream = sheetEntry.Open();
            XDocument sheetDocument = XDocument.Load(sheetStream);
            IEnumerable<XElement> rows = sheetDocument.Descendants(ns + "row").Skip(1);

            foreach (XElement row in rows)
            {
                Dictionary<string, string> giaTriTheoCot = new Dictionary<string, string>();
                foreach (XElement cell in row.Elements(ns + "c"))
                {
                    string cellRef = cell.Attribute("r")?.Value ?? string.Empty;
                    string columnName = new string(cellRef.Where(char.IsLetter).ToArray());
                    string rawValue = cell.Element(ns + "v")?.Value ?? cell.Descendants(ns + "t").FirstOrDefault()?.Value ?? string.Empty;
                    string cellType = cell.Attribute("t")?.Value ?? string.Empty;
                    string value = cellType == "s" && int.TryParse(rawValue, out int sharedIndex) && sharedIndex >= 0 && sharedIndex < sharedStrings.Count
                        ? sharedStrings[sharedIndex]
                        : rawValue;

                    giaTriTheoCot[columnName] = value;
                }

                if (!giaTriTheoCot.TryGetValue("A", out string? maSanPham) ||
                    !giaTriTheoCot.TryGetValue("B", out string? tenSanPham) ||
                    !giaTriTheoCot.TryGetValue("C", out string? donGiaText) ||
                    !giaTriTheoCot.TryGetValue("D", out string? loaiText))
                {
                    continue;
                }

                ELoaiSanPham loai = chuyenLoaiSanPham(loaiText);
                (decimal canNangMacDinh, decimal daiMacDinh, decimal rongMacDinh, decimal caoMacDinh) = layThongSoMacDinh(loai);
                decimal canNang = docDecimal(giaTriTheoCot, "E", canNangMacDinh);
                decimal dai = docDecimal(giaTriTheoCot, "F", daiMacDinh);
                decimal rong = docDecimal(giaTriTheoCot, "G", rongMacDinh);
                decimal cao = docDecimal(giaTriTheoCot, "H", caoMacDinh);
                danhSach.Add(boTaoSanPham.taoSanPham(
                    loai,
                    maSanPham,
                    tenSanPham,
                    decimal.Parse(donGiaText, CultureInfo.InvariantCulture),
                    canNang,
                    dai,
                    rong,
                    cao));
            }

            return danhSach;
        }

        private static decimal docDecimal(Dictionary<string, string> giaTriTheoCot, string tenCot, decimal giaTriMacDinh)
        {
            if (!giaTriTheoCot.TryGetValue(tenCot, out string? value) || string.IsNullOrWhiteSpace(value))
            {
                return giaTriMacDinh;
            }

            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }

        private static List<string> docSharedStrings(ZipArchive archive)
        {
            List<string> sharedStrings = new List<string>();
            ZipArchiveEntry? sharedStringEntry = archive.GetEntry("xl/sharedStrings.xml");
            if (sharedStringEntry == null)
            {
                return sharedStrings;
            }

            XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            using Stream stream = sharedStringEntry.Open();
            XDocument document = XDocument.Load(stream);
            foreach (XElement item in document.Descendants(ns + "si"))
            {
                sharedStrings.Add(string.Concat(item.Descendants(ns + "t").Select(x => x.Value)));
            }

            return sharedStrings;
        }

        private static ELoaiSanPham chuyenLoaiSanPham(string loaiText)
        {
            string normalized = loaiText.Trim().ToLowerInvariant();
            return normalized switch
            {
                "thuong" => ELoaiSanPham.Thuong,
                "devo" => ELoaiSanPham.DeVo,
                "devỡ" => ELoaiSanPham.DeVo,
                "congkenh" => ELoaiSanPham.CongKenh,
                "dientu" => ELoaiSanPham.DienTu,
                _ => Enum.Parse<ELoaiSanPham>(loaiText, true)
            };
        }

        private static (decimal canNang, decimal dai, decimal rong, decimal cao) layThongSoMacDinh(ELoaiSanPham loai)
        {
            return loai switch
            {
                ELoaiSanPham.DeVo => (0.7m, 18m, 18m, 20m),
                ELoaiSanPham.CongKenh => (5m, 80m, 45m, 12m),
                ELoaiSanPham.DienTu => (0.8m, 30m, 20m, 10m),
                _ => (0.4m, 20m, 15m, 5m)
            };
        }

        public void ghiDanhSachSanPham(string duongDanTapTin, IEnumerable<CSanPham> danhSachSanPham)
        {
            List<string> dong = new List<string>
            {
                "MaSanPham,TenSanPham,DonGiaChuaVat,LoaiSanPham,CanNangKg,ChieuDaiCm,ChieuRongCm,ChieuCaoCm"
            };

            foreach (CSanPham sanPham in danhSachSanPham)
            {
                dong.Add(string.Join(",", sanPham.MaSanPham, sanPham.TenSanPham, sanPham.DonGiaChuaVat.ToString(CultureInfo.InvariantCulture), sanPham.LoaiSanPham, sanPham.CanNangKg.ToString(CultureInfo.InvariantCulture), sanPham.KichThuocHangHoa.ChieuDaiCm.ToString(CultureInfo.InvariantCulture), sanPham.KichThuocHangHoa.ChieuRongCm.ToString(CultureInfo.InvariantCulture), sanPham.KichThuocHangHoa.ChieuCaoCm.ToString(CultureInfo.InvariantCulture)));
            }

            File.WriteAllLines(duongDanTapTin, dong);
        }
    }
}
