using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using OOP_MasterAlone_WPF_Upgrade.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OOP_MasterAlone_WPF_Upgrade.Services
{
    public class CPdfHoaDonExporter : IHoaDonExporter
    {
        public void xuatHoaDon(CDonHang donHang, string duongDanTapTin)
        {
            if (donHang == null)
            {
                throw new ArgumentNullException(nameof(donHang));
            }

            QuestPDF.Settings.License = LicenseType.Community;

            string duongDanXuat = taoDuongDanKhongTrung(duongDanTapTin);
            DateTime ngayXuat = DateTime.Now;
            CChiTietPhiGiaoHang phi = donHang.layChiTietPhiGiaoHang();
            decimal tongPhiDongGoi = donHang.DanhSachChiTietDonHang.Sum(x => x.tinhPhiXuLy());
            decimal tongTruocVat = donHang.tinhTongTienHangChuaVat() + tongPhiDongGoi + phi.PhiGiaoHangChuaVat;
            decimal tongVat = donHang.tinhTongVatSanPham() + phi.VatGiaoHang;
            decimal tongThanhToan = donHang.tinhTongThanhToan() + tongPhiDongGoi;
            string maTraCuu = "OOPINV" + ngayXuat.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Row(row =>
                        {
                            row.ConstantItem(70).Height(50).Background("#111827").AlignCenter().AlignMiddle().Column(logo =>
                            {
                                logo.Item().AlignCenter().Text("OOP").FontColor(Colors.White).FontSize(18).Bold();
                                logo.Item().AlignCenter().Text("SHOP").FontColor("#93C5FD").FontSize(10).Bold();
                            });

                            row.RelativeItem().PaddingLeft(12).Column(info =>
                            {
                                info.Item().Text("E-COMMERCE INVOICE DEMO").FontSize(8).FontColor("#2563EB").Bold();
                                info.Item().Text("CÔNG TY TNHH OOP E-COMMERCE DEMO").FontSize(12).Bold();
                                info.Item().Text("Mã dự án: OOP_TMDT_Invoice - Xử lý hóa đơn thương mại điện tử");
                                info.Item().Text("Địa chỉ: Khoa CNTT, Trường Đại học Lạc Hồng, Biên Hòa, Đồng Nai");
                                info.Item().Text("Điện thoại: 0123 456 789        MST: 0000000000 (mô phỏng)");
                            });
                        });

                        column.Item().BorderTop(1).BorderColor("#CBD5E1").PaddingTop(8).Column(title =>
                        {
                            title.Item().AlignCenter().Text("HÓA ĐƠN THƯƠNG MẠI ĐIỆN TỬ").FontSize(16).Bold();
                            title.Item().AlignCenter().Text("Ngày " + ngayXuat.Day + " tháng " + ngayXuat.Month + " năm " + ngayXuat.Year);
                            title.Item().AlignCenter().Text("Ký hiệu: OOP26TMDT        Số: " + ngayXuat.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
                            title.Item().AlignCenter().Text("HÓA ĐƠN MẪU - CHỈ DÙNG CHO ĐỒ ÁN OOP").FontSize(8).FontColor("#DC2626").Bold();
                        });

                        column.Item().Border(1).BorderColor("#CBD5E1").Padding(8).Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Spacing(4);
                                themDongThongTin(left, "Người mua hàng:", donHang.KhachHang.HoTen);
                                themDongThongTin(left, "Đơn vị:", "Khách hàng cá nhân");
                                themDongThongTin(left, "Địa chỉ:", donHang.KhachHang.DiaChiGiaoHang.layDiaChiDayDu());
                                themDongThongTin(left, "Số điện thoại:", donHang.KhachHang.SoDienThoai);
                            });

                            row.RelativeItem().PaddingLeft(12).Column(right =>
                            {
                                right.Spacing(4);
                                themDongThongTin(right, "Mã đơn hàng:", "OD-OOP-" + ngayXuat.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));
                                themDongThongTin(right, "Mã khách hàng:", "CUS-" + taoMaKhachHang(donHang.KhachHang.HoTen));
                                themDongThongTin(right, "Thanh toán:", "COD");
                                themDongThongTin(right, "Kênh bán:", "WPF App");
                                themDongThongTin(right, "Vận chuyển:", donHang.ThongTinGiaoHang.PhuongThucGiaoHang.layTenPhuongThuc());
                                themDongThongTin(right, "Trạng thái:", "Đã tạo");
                                themDongThongTin(right, "Ngày đặt:", ngayXuat.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
                            });
                        });

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(24);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(1);
                                columns.ConstantColumn(28);
                                columns.ConstantColumn(28);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                themHeaderBang(header.Cell(), "STT");
                                themHeaderBang(header.Cell(), "Tên hàng hóa / dịch vụ");
                                themHeaderBang(header.Cell(), "Loại");
                                themHeaderBang(header.Cell(), "ĐVT");
                                themHeaderBang(header.Cell(), "SL");
                                themHeaderBang(header.Cell(), "Đơn giá");
                                themHeaderBang(header.Cell(), "Đóng gói");
                                themHeaderBang(header.Cell(), "Thành tiền");
                            });

                            int stt = 1;
                            foreach (CChiTietDonHang chiTiet in donHang.DanhSachChiTietDonHang)
                            {
                                themCellBang(table.Cell(), stt.ToString(CultureInfo.InvariantCulture), true);
                                themCellBang(table.Cell(), chiTiet.SanPham.TenSanPham, false);
                                themCellBang(table.Cell(), chiTiet.SanPham.LoaiSanPham.ToString(), false);
                                themCellBang(table.Cell(), "Cái", true);
                                themCellBang(table.Cell(), chiTiet.SoLuong.ToString(CultureInfo.InvariantCulture), true);
                                themCellBang(table.Cell(), dinhDangTien(chiTiet.SanPham.DonGiaChuaVat), true);
                                themCellBang(table.Cell(), dinhDangTien(chiTiet.tinhPhiXuLy()), true);
                                themCellBang(table.Cell(), dinhDangTien(chiTiet.tinhTienHangChuaVat() + chiTiet.tinhPhiXuLy()), true);
                                stt++;
                            }
                        });

                        column.Item().AlignRight().Width(260).Column(total =>
                        {
                            total.Spacing(4);
                            themDongTongTien(total, "Cộng tiền hàng:", donHang.tinhTongTienHangChuaVat());
                            themDongTongTien(total, "Tổng phí đóng gói:", tongPhiDongGoi);
                            themDongTongTien(total, "Phí vận chuyển:", phi.PhiGiaoHangChuaVat);
                            themDongTongTien(total, "Thuế suất GTGT:", CThueVat.THUE_SUAT_VAT * 100m, "%");
                            themDongTongTien(total, "Tiền thuế GTGT:", tongVat);
                            themDongTongTien(total, "Tổng tiền thanh toán:", tongThanhToan, "VND", true);
                        });

                        column.Item().Border(1).BorderColor("#CBD5E1").Padding(8).Text("Số tiền viết bằng chữ: " + chuyenSoTienThanhChu(tongThanhToan)).Bold();

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().AlignCenter().Column(sign =>
                            {
                                sign.Item().Text("Người mua hàng").Bold();
                                sign.Item().Text("(Chữ ký số nếu có)").FontSize(8);
                            });

                            row.RelativeItem().AlignCenter().Column(sign =>
                            {
                                sign.Item().Text("Người bán hàng").Bold();
                                sign.Item().Text("(Chữ ký điện tử, chữ ký số)").FontSize(8);
                                sign.Item().PaddingTop(8).Border(1).BorderColor("#16A34A").Padding(6).Text("Signature Valid\nKý bởi: OOP E-commerce Demo\nKý ngày: " + ngayXuat.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)).FontSize(8).FontColor("#166534");
                            });
                        });

                        column.Item().Text("Ghi chú: Hóa đơn được sinh từ các lớp CDonHang, CChiTietDonHang, CSanPham, CChiTietPhiGiaoHang và CThueVat.").FontSize(8);
                        column.Item().Text("Mẫu này dùng để demo xử lý nghiệp vụ OOP, không có giá trị thay thế hóa đơn điện tử hợp pháp.").FontSize(8);
                        column.Item().Text("Tra cứu tại Website: https://oop-ecommerce-demo.local/invoice - Mã tra cứu: " + maTraCuu).FontSize(8);
                    });
                });
            }).GeneratePdf(duongDanXuat);
        }

        private static string taoDuongDanKhongTrung(string duongDanTapTin)
        {
            string thuMuc = Path.GetDirectoryName(duongDanTapTin) ?? AppDomain.CurrentDomain.BaseDirectory;
            string tenKhongMoRong = Path.GetFileNameWithoutExtension(duongDanTapTin);
            string phanMoRong = Path.GetExtension(duongDanTapTin);
            string duongDanKetQua = Path.Combine(thuMuc, tenKhongMoRong + phanMoRong);
            int lanThu = 1;

            while (File.Exists(duongDanKetQua))
            {
                duongDanKetQua = Path.Combine(thuMuc, tenKhongMoRong + "_" + lanThu.ToString("00", CultureInfo.InvariantCulture) + phanMoRong);
                lanThu++;
            }

            return duongDanKetQua;
        }

        private static void themDongThongTin(ColumnDescriptor column, string nhan, string giaTri)
        {
            column.Item().Text(text =>
            {
                text.Span(nhan + " ").Bold();
                text.Span(giaTri);
            });
        }

        private static void themHeaderBang(IContainer cell, string text)
        {
            cell.Background("#E5E7EB").Border(1).BorderColor("#CBD5E1").Padding(4).AlignCenter().Text(text).Bold().FontSize(8);
        }

        private static void themCellBang(IContainer cell, string text, bool canGiua)
        {
            IContainer container = cell.Border(1).BorderColor("#CBD5E1").Padding(4);
            if (canGiua)
            {
                container.AlignCenter().Text(text).FontSize(8);
                return;
            }

            container.Text(text).FontSize(8);
        }

        private static void themDongTongTien(ColumnDescriptor column, string nhan, decimal giaTri, string donVi = "VND", bool inDam = false)
        {
            column.Item().Row(row =>
            {
                row.RelativeItem().Text(nhan).Bold();
                string text = donVi == "%" ? giaTri.ToString("N0", CultureInfo.InvariantCulture) + "%" : dinhDangTien(giaTri);
                TextBlockDescriptor value = row.ConstantItem(100).AlignRight().Text(text);
                if (inDam)
                {
                    value.Bold();
                }
            });
        }

        private static string dinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));
        }

        private static string taoMaKhachHang(string hoTen)
        {
            string ten = new string(hoTen.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
            if (ten.Length > 8)
            {
                ten = ten.Substring(0, 8);
            }

            return string.IsNullOrWhiteSpace(ten) ? "KHACHHANG" : ten;
        }

        private static string chuyenSoTienThanhChu(decimal soTien)
        {
            long giaTri = (long)Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
            if (giaTri == 0)
            {
                return "Không đồng.";
            }

            return docSo(giaTri) + " đồng.";
        }

        private static string docSo(long so)
        {
            string[] hang = { "", " nghìn", " triệu", " tỷ" };
            List<string> phan = new List<string>();
            int viTri = 0;

            while (so > 0)
            {
                int nhom = (int)(so % 1000);
                if (nhom > 0)
                {
                    phan.Insert(0, docNhomBaSo(nhom) + hang[viTri]);
                }

                so /= 1000;
                viTri++;
            }

            string ketQua = string.Join(" ", phan).Trim();
            return char.ToUpper(ketQua[0], CultureInfo.GetCultureInfo("vi-VN")) + ketQua.Substring(1);
        }

        private static string docNhomBaSo(int so)
        {
            string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            int tram = so / 100;
            int chuc = so % 100 / 10;
            int donVi = so % 10;
            List<string> ketQua = new List<string>();

            if (tram > 0)
            {
                ketQua.Add(chuSo[tram] + " trăm");
            }

            if (chuc > 1)
            {
                ketQua.Add(chuSo[chuc] + " mươi");
                if (donVi == 1)
                {
                    ketQua.Add("mốt");
                }
                else if (donVi == 5)
                {
                    ketQua.Add("lăm");
                }
                else if (donVi > 0)
                {
                    ketQua.Add(chuSo[donVi]);
                }
            }
            else if (chuc == 1)
            {
                ketQua.Add("mười");
                if (donVi == 5)
                {
                    ketQua.Add("lăm");
                }
                else if (donVi > 0)
                {
                    ketQua.Add(chuSo[donVi]);
                }
            }
            else if (donVi > 0)
            {
                if (tram > 0)
                {
                    ketQua.Add("lẻ");
                }

                ketQua.Add(chuSo[donVi]);
            }

            return string.Join(" ", ketQua);
        }
    }
}
