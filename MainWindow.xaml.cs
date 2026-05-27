using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using OOP_MasterAlone_WPF_Upgrade.Enums;
using OOP_MasterAlone_WPF_Upgrade.Factories;
using OOP_MasterAlone_WPF_Upgrade.Models;
using OOP_MasterAlone_WPF_Upgrade.Services;
using OOP_MasterAlone_WPF_Upgrade.Strategies;

namespace OOP_MasterAlone_WPF_Upgrade
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<CSanPham> danhSachSanPham = new ObservableCollection<CSanPham>();
        private readonly ObservableCollection<CChiTietDonHangView> danhSachChiTiet = new ObservableCollection<CChiTietDonHangView>();
        private readonly CBoTaoSanPham boTaoSanPham = new CBoTaoSanPham();
        private readonly CExcelSanPhamDataSource sanPhamDataSource = new CExcelSanPhamDataSource();
        private readonly CBoTraCuuVungGiaoHang boTraCuuVung = new CBoTraCuuVungGiaoHang();
        private readonly CBoTinhPhiGiaoHang boTinhPhi = new CBoTinhPhiGiaoHang(new CBangGiaVanChuyen());
        private readonly CPdfHoaDonExporter hoaDonExporter = new CPdfHoaDonExporter();
        private readonly DispatcherTimer boHenGioAnThongBao = new DispatcherTimer();
        private ELoaiSanPham? loaiSanPhamDangLoc;

        public MainWindow()
        {
            InitializeComponent();
            boHenGioAnThongBao.Interval = TimeSpan.FromSeconds(3);
            boHenGioAnThongBao.Tick += boHenGioAnThongBao_Tick;
            khoiTaoDuLieu();
        }

        private void khoiTaoDuLieu()
        {
            cboPhuongThuc.ItemsSource = new List<IPhuongThucGiaoHang>
            {
                new CGiaoHangThuong(),
                new CGiaoHangNhanh(),
                new CGiaoHangNoiThanhHaiGio()
            };
            cboPhuongThuc.SelectedIndex = 0;

            txtHoTen.Text = "Nguyen Van A";
            txtSoDienThoai.Text = "0900000000";
            txtDiaChi.Text = "So 1 Duong A, Phuong Minh Khai, Quan Bac Tu Liem";
            cboTinhThanh.ItemsSource = boTraCuuVung.layDanhSachTinhThanhPho();
            cboTinhThanh.Text = "Hà Nội";

            gridSanPham.ItemsSource = danhSachSanPham;
            gridDonHang.ItemsSource = danhSachChiTiet;
            danhSachChiTiet.CollectionChanged += danhSachChiTiet_CollectionChanged;
            cboPhuongThuc.SelectionChanged += (_, _) => capNhatTongTien();
            cboTinhThanh.SelectionChanged += (_, _) => capNhatTongTien();
            chkVungSau.Checked += (_, _) => capNhatTongTien();
            chkVungSau.Unchecked += (_, _) => capNhatTongTien();
            docSanPhamTuThuMucData();
            capNhatTongTien();
        }

        private void btnLocTatCa_Click(object sender, RoutedEventArgs e)
        {
            locSanPham(null);
        }

        private void btnLocThuong_Click(object sender, RoutedEventArgs e)
        {
            locSanPham(ELoaiSanPham.Thuong);
        }

        private void btnLocDeVo_Click(object sender, RoutedEventArgs e)
        {
            locSanPham(ELoaiSanPham.DeVo);
        }

        private void btnLocCongKenh_Click(object sender, RoutedEventArgs e)
        {
            locSanPham(ELoaiSanPham.CongKenh);
        }

        private void btnLocDienTu_Click(object sender, RoutedEventArgs e)
        {
            locSanPham(ELoaiSanPham.DienTu);
        }

        private void locSanPham(ELoaiSanPham? loai)
        {
            loaiSanPhamDangLoc = loai;
            gridSanPham.ItemsSource = loai == null
                ? danhSachSanPham
                : danhSachSanPham.Where(x => x.LoaiSanPham == loai.Value).ToList();

            capNhatTrangThaiNutLoc();
        }

        private void capNhatTrangThaiNutLoc()
        {
            btnLocTatCa.Style = loaiSanPhamDangLoc == null ? (Style)FindResource("ActiveChipButtonStyle") : (Style)FindResource("ChipButtonStyle");
            btnLocThuong.Style = loaiSanPhamDangLoc == ELoaiSanPham.Thuong ? (Style)FindResource("ActiveChipButtonStyle") : (Style)FindResource("ChipButtonStyle");
            btnLocDeVo.Style = loaiSanPhamDangLoc == ELoaiSanPham.DeVo ? (Style)FindResource("ActiveChipButtonStyle") : (Style)FindResource("ChipButtonStyle");
            btnLocCongKenh.Style = loaiSanPhamDangLoc == ELoaiSanPham.CongKenh ? (Style)FindResource("ActiveChipButtonStyle") : (Style)FindResource("ChipButtonStyle");
            btnLocDienTu.Style = loaiSanPhamDangLoc == ELoaiSanPham.DienTu ? (Style)FindResource("ActiveChipButtonStyle") : (Style)FindResource("ChipButtonStyle");
        }

        private void btnDocFile_Click(object sender, RoutedEventArgs e)
        {
            docSanPhamTuThuMucData();
        }

        private void docSanPhamTuThuMucData()
        {
            string? duongDanTapTin = timTapTinSanPhamTrongThuMucData();

            if (duongDanTapTin == null)
            {
                MessageBox.Show("Khong tim thay Data\\san_pham.xlsx.");
                return;
            }

            danhSachSanPham.Clear();
            foreach (CSanPham sanPham in sanPhamDataSource.docDanhSachSanPham(duongDanTapTin))
            {
                danhSachSanPham.Add(sanPham);
            }

            locSanPham(loaiSanPhamDangLoc);
            hienThongBao("Đã đọc " + danhSachSanPham.Count.ToString("N0") + " sản phẩm từ " + duongDanTapTin);
        }

        private static string? timTapTinSanPhamTrongThuMucData()
        {
            DirectoryInfo? thuMuc = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (thuMuc != null)
            {
                string duongDan = Path.Combine(thuMuc.FullName, "Data", "san_pham.xlsx");
                if (File.Exists(duongDan))
                {
                    return duongDan;
                }

                thuMuc = thuMuc.Parent;
            }

            return null;
        }

        private void btnThemVaoDon_Click(object sender, RoutedEventArgs e)
        {
            if (gridSanPham.SelectedItem is not CSanPham sanPham)
            {
                hienThongBao("Chọn sản phẩm trước khi thêm.");
                return;
            }

            themSanPhamVaoDon(sanPham, laySoLuongNhap());
        }

        private void btnThemSanPhamDong_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is CSanPham sanPham)
            {
                themSanPhamVaoDon(sanPham, laySoLuongNhap());
            }
        }

        private void themSanPhamVaoDon(CSanPham sanPham, int soLuong)
        {
            if (soLuong <= 0)
            {
                hienThongBao("Số lượng phải lớn hơn 0.");
                return;
            }

            CChiTietDonHangView? chiTiet = danhSachChiTiet.FirstOrDefault(x => x.SanPham.MaSanPham == sanPham.MaSanPham);
            if (chiTiet == null)
            {
                danhSachChiTiet.Add(new CChiTietDonHangView(sanPham, soLuong));
            }
            else
            {
                chiTiet.tangSoLuong(soLuong);
            }

            capNhatTongTien();
        }

        private int laySoLuongNhap()
        {
            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                return 0;
            }

            return soLuong;
        }

        private void btnXoaDong_Click(object sender, RoutedEventArgs e)
        {
            if (gridDonHang.SelectedItem is CChiTietDonHangView chiTiet)
            {
                danhSachChiTiet.Remove(chiTiet);
                capNhatTongTien();
            }
        }

        private void btnXoaMotSanPhamDong_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is CChiTietDonHangView chiTiet)
            {
                if (chiTiet.SoLuong <= 1)
                {
                    danhSachChiTiet.Remove(chiTiet);
                }
                else
                {
                    chiTiet.giamSoLuong(1);
                }

                capNhatTongTien();
            }
        }

        private void btnXoaHetSanPhamDong_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is CChiTietDonHangView chiTiet)
            {
                danhSachChiTiet.Remove(chiTiet);
                capNhatTongTien();
            }
        }

        private void btnTinhTien_Click(object sender, RoutedEventArgs e)
        {
            capNhatTongTien();
        }

        private void btnXuatHoaDon_Click(object sender, RoutedEventArgs e)
        {
            if (danhSachChiTiet.Count == 0)
            {
                hienThongBao("Đơn hàng chưa có sản phẩm.");
                return;
            }

            CDonHang donHang = taoDonHangTuUi();
            string thuMucExports = timHoacTaoThuMucExports();
            string tenTapTin = taoTenTapTinHoaDon(donHang.KhachHang.HoTen, DateTime.Now);
            string duongDanTapTin = Path.Combine(thuMucExports, tenTapTin);

            hoaDonExporter.xuatHoaDon(donHang, duongDanTapTin);
            hienThongBao("Đã xuất hóa đơn: " + duongDanTapTin);
        }

        private void btnXemHoaDonMau_Click(object sender, RoutedEventArgs e)
        {
            string duongDanMau = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents", "Downloads", "hoa_don_oop_tmdt.pdf");
            if (!File.Exists(duongDanMau))
            {
                hienThongBao("Không tìm thấy file mẫu: " + duongDanMau);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = duongDanMau,
                UseShellExecute = true
            });
        }

        private static string timHoacTaoThuMucExports()
        {
            DirectoryInfo? thuMuc = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (thuMuc != null)
            {
                string duongDanExports = Path.Combine(thuMuc.FullName, "Exports");
                string duongDanData = Path.Combine(thuMuc.FullName, "Data");
                if (Directory.Exists(duongDanExports) || Directory.Exists(duongDanData))
                {
                    Directory.CreateDirectory(duongDanExports);
                    return duongDanExports;
                }

                thuMuc = thuMuc.Parent;
            }

            string fallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Exports");
            Directory.CreateDirectory(fallback);
            return fallback;
        }

        private static string taoTenTapTinHoaDon(string tenKhachHang, DateTime ngayDatDon)
        {
            string tenHopLe = tenKhachHang.Trim();
            foreach (char kyTuKhongHopLe in Path.GetInvalidFileNameChars())
            {
                tenHopLe = tenHopLe.Replace(kyTuKhongHopLe, '_');
            }

            tenHopLe = string.IsNullOrWhiteSpace(tenHopLe) ? "KhachHang" : tenHopLe;
            return tenHopLe + "_" + ngayDatDon.ToString("yyyyMMdd_HHmmss_fff") + ".pdf";
        }

        private void capNhatTongTien()
        {
            if (danhSachChiTiet.Count == 0)
            {
                txtTamTinh.Text = "0đ";
                txtVat.Text = "0đ";
                txtPhiDongGoi.Text = "0đ";
                txtPhiVanChuyen.Text = "0đ";
                txtTongTien.Text = "0đ";
                return;
            }

            CDonHang donHang = taoDonHangTuUi();
            CChiTietPhiGiaoHang phi = donHang.layChiTietPhiGiaoHang();
            decimal tamTinh = donHang.tinhTongTienHangChuaVat();
            decimal vat = donHang.tinhTongVatSanPham() + phi.VatGiaoHang;
            decimal phiDongGoi = danhSachChiTiet.Sum(x => x.tinhPhiDongGoi());
            decimal phiVanChuyen = phi.PhiGiaoHangChuaVat;
            decimal tongThanhToan = tamTinh + vat + phiDongGoi + phiVanChuyen;

            txtTamTinh.Text = dinhDangTien(tamTinh);
            txtVat.Text = dinhDangTien(vat);
            txtPhiDongGoi.Text = dinhDangTien(phiDongGoi);
            txtPhiVanChuyen.Text = dinhDangTien(phiVanChuyen);
            txtTongTien.Text = dinhDangTien(tongThanhToan);
        }

        private CDonHang taoDonHangTuUi()
        {
            string tinhThanhPho = cboTinhThanh.Text;
            CDiaChiGiaoHang diaChi = new CDiaChiGiaoHang(txtDiaChi.Text, string.Empty, string.Empty, tinhThanhPho, chkVungSau.IsChecked == true);
            CKhachHang khachHang = new CKhachHang(txtHoTen.Text, txtSoDienThoai.Text, diaChi);
            CVungGiaoHang vung = boTraCuuVung.traCuuTheoTinhThanhPho(tinhThanhPho);
            IPhuongThucGiaoHang phuongThuc = (IPhuongThucGiaoHang)cboPhuongThuc.SelectedItem;
            CThongTinGiaoHang thongTinGiaoHang = new CThongTinGiaoHang(diaChi, vung, phuongThuc);
            CDonHang donHang = new CDonHang(khachHang, thongTinGiaoHang, boTinhPhi);

            foreach (CChiTietDonHangView chiTiet in danhSachChiTiet)
            {
                donHang.themSanPham(chiTiet.SanPham, chiTiet.SoLuong);
            }

            return donHang;
        }

        private void danhSachChiTiet_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (CChiTietDonHangView chiTiet in e.NewItems)
                {
                    chiTiet.PropertyChanged += chiTiet_PropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (CChiTietDonHangView chiTiet in e.OldItems)
                {
                    chiTiet.PropertyChanged -= chiTiet_PropertyChanged;
                }
            }

            capNhatTongTien();
        }

        private void chiTiet_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            capNhatTongTien();
        }

        private void hienThongBao(string noiDung, bool tuDongAn = true)
        {
            txtKetQua.Text = noiDung;
            brdThongBao.Visibility = Visibility.Visible;
            boHenGioAnThongBao.Stop();

            if (tuDongAn)
            {
                boHenGioAnThongBao.Start();
            }
        }

        private void boHenGioAnThongBao_Tick(object? sender, EventArgs e)
        {
            boHenGioAnThongBao.Stop();
            brdThongBao.Visibility = Visibility.Collapsed;
        }

        private class CChiTietDonHangView : INotifyPropertyChanged
        {
            private int soLuong;

            public event PropertyChangedEventHandler? PropertyChanged;

            public CSanPham SanPham { get; }
            public string BieuTuong
            {
                get
                {
                    return SanPham.LoaiSanPham switch
                    {
                        ELoaiSanPham.Thuong => "👕",
                        ELoaiSanPham.DeVo => "🍵",
                        ELoaiSanPham.CongKenh => "🪑",
                        ELoaiSanPham.DienTu => "⌨",
                        _ => "📦"
                    };
                }
            }

            public string MoTaDonHang => "SL: " + SoLuong + " · " + layTenLoaiSanPham() + " · Sau VAT";

            public int SoLuong
            {
                get { return soLuong; }
                private set
                {
                    if (soLuong == value)
                    {
                        return;
                    }

                    soLuong = value;
                    phatThongBaoThayDoi(nameof(SoLuong));
                    phatThongBaoThayDoi(nameof(TienSauVat));
                    phatThongBaoThayDoi(nameof(MoTaDonHang));
                }
            }

            public decimal TienSauVat => SanPham.tinhTienSauVat(SoLuong);

            public CChiTietDonHangView(CSanPham sanPham, int soLuong)
            {
                SanPham = sanPham;
                SoLuong = soLuong;
            }

            public void tangSoLuong(int soLuongThem)
            {
                SoLuong += soLuongThem;
            }

            public void giamSoLuong(int soLuongGiam)
            {
                SoLuong -= soLuongGiam;
            }

            private void phatThongBaoThayDoi(string tenThuocTinh)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(tenThuocTinh));
            }

            public decimal tinhPhiDongGoi()
            {
                return SanPham.tinhPhiXuLy() * SoLuong;
            }

            private string layTenLoaiSanPham()
            {
                return SanPham.LoaiSanPham switch
                {
                    ELoaiSanPham.Thuong => "Thường",
                    ELoaiSanPham.DeVo => "Dễ vỡ",
                    ELoaiSanPham.CongKenh => "Cồng kềnh",
                    ELoaiSanPham.DienTu => "Điện tử",
                    _ => SanPham.LoaiSanPham.ToString()
                };
            }
        }

        private static string dinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0") + "đ";
        }
    }
}
