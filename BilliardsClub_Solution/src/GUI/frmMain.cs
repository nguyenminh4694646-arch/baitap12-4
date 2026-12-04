using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmMain : Form
    {
        private readonly BanBidaBUS banBUS = new BanBidaBUS();
        private readonly HoaDonBUS hdBUS = new HoaDonBUS();

        private FlowLayoutPanel flpBanBida;
        private Label lblBanDangChon, lblTrangThaiBan, lblGioBatDau, lblThoiGianChoi, lblTienGioTamTinh, lblTongTienDV;
        private Button btnMoBan, btnChuyenBan, btnThanhToan, btnThemMon, btnGiamMon, btnXoaMon, btnThongKe, btnQuanLyMenu;
        private ComboBox cboBanTrongChuyen, cboDichVu;
        private NumericUpDown numSoLuong;
        private DataGridView dgvChiTietHD;
        private Timer timerRealtime;

        private List<BanBidaDTO> danhSachBan = new List<BanBidaDTO>();
        private BanBidaDTO banHienTai = null;
        private HoaDonDTO hoaDonHienTai = null;
        private DataTable dtChiTiet = new DataTable();
        private DataTable dtMenu = new DataTable();

        public frmMain()
        {
            InitializeUI();
            LoadMenuComboBox();
            LoadDanhSachBan();
        }

        private void InitializeUI()
        {
            this.Text = "Billiards Club Management System - Quản Lý Bàn Bida & Dịch Vụ";
            this.Size = new Size(1280, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Top Toolbar
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(30, 41, 59), Padding = new Padding(12, 8, 12, 8) };
            Label lblTitle = new Label
            {
                Text = "🎱 HỆ THỐNG QUẢN LÝ CLB BIDA & GIẢI TRÍ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 12)
            };

            btnThongKe = new Button
            {
                Text = "📊 Báo cáo & Thống kê",
                BackColor = Color.FromArgb(14, 165, 233),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(175, 34),
                Location = new Point(880, 9),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.Click += (s, e) => { using (var f = new frmStatistics()) f.ShowDialog(); };

            btnQuanLyMenu = new Button
            {
                Text = "🍔 Quản lý Menu & Kho",
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(175, 34),
                Location = new Point(1068, 9),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnQuanLyMenu.FlatAppearance.BorderSize = 0;
            btnQuanLyMenu.Click += (s, e) =>
            {
                using (var f = new frmQuanLyMenu()) f.ShowDialog();
                LoadMenuComboBox();
            };

            pnlTop.Controls.AddRange(new Control[] { lblTitle, btnThongKe, btnQuanLyMenu });
            this.Controls.Add(pnlTop);

            // Left Panel: Visual Table Grid
            GroupBox grpSoDo = new GroupBox
            {
                Text = "SƠ ĐỒ BÀN BIDA TRỰC QUAN (Xanh: Trống | Đỏ: Đang chơi | Xám: Bảo trì)",
                Location = new Point(14, 62),
                Size = new Size(650, 625),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White
            };

            flpBanBida = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(12)
            };
            grpSoDo.Controls.Add(flpBanBida);
            this.Controls.Add(grpSoDo);

            // Right Top: Thông tin bàn & Mở/Chuyển bàn
            GroupBox grpThongTin = new GroupBox
            {
                Text = "THÔNG TIN BÀN & THAO TÁC",
                Location = new Point(678, 62),
                Size = new Size(572, 185),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White
            };

            lblBanDangChon = new Label { Text = "Bàn đang chọn: (Chưa chọn)", Location = new Point(16, 30), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 64, 175) };
            lblTrangThaiBan = new Label { Text = "Trạng thái: ---", Location = new Point(320, 32), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Regular) };
            lblGioBatDau = new Label { Text = "Giờ bắt đầu: ---", Location = new Point(16, 62), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Regular) };
            lblThoiGianChoi = new Label { Text = "Thời gian đã chơi: 00:00:00", Location = new Point(320, 62), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.Crimson };
            lblTienGioTamTinh = new Label { Text = "Tiền giờ tạm tính: 0 đ", Location = new Point(16, 90), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.DarkGreen };

            btnMoBan = new Button
            {
                Text = "▶ Mở bàn",
                Location = new Point(16, 126),
                Size = new Size(125, 38),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Enabled = false
            };
            btnMoBan.FlatAppearance.BorderSize = 0;
            btnMoBan.Click += BtnMoBan_Click;

            cboBanTrongChuyen = new ComboBox
            {
                Location = new Point(155, 132),
                Size = new Size(155, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            btnChuyenBan = new Button
            {
                Text = "⇄ Chuyển bàn",
                Location = new Point(318, 126),
                Size = new Size(115, 38),
                BackColor = Color.FromArgb(245, 158, 11),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Enabled = false
            };
            btnChuyenBan.FlatAppearance.BorderSize = 0;
            btnChuyenBan.Click += BtnChuyenBan_Click;

            btnThanhToan = new Button
            {
                Text = "💳 Thanh toán",
                Location = new Point(442, 126),
                Size = new Size(118, 38),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Enabled = false
            };
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.Click += BtnThanhToan_Click;

            grpThongTin.Controls.AddRange(new Control[] {
                lblBanDangChon, lblTrangThaiBan, lblGioBatDau, lblThoiGianChoi, lblTienGioTamTinh,
                btnMoBan, cboBanTrongChuyen, btnChuyenBan, btnThanhToan
            });
            this.Controls.Add(grpThongTin);

            // Right Bottom: Gọi Đồ Uống / Dịch vụ
            GroupBox grpDichVu = new GroupBox
            {
                Text = "GỌI ĐỒ UỐNG / THUÊ PHỤ KIỆN (DISCONNECTED MODEL)",
                Location = new Point(678, 255),
                Size = new Size(572, 432),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White
            };

            Label lblChonMon = new Label { Text = "Chọn dịch vụ:", Location = new Point(16, 32), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cboDichVu = new ComboBox { Location = new Point(110, 28), Size = new Size(255, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };
            Label lblSL = new Label { Text = "SL:", Location = new Point(375, 32), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            numSoLuong = new NumericUpDown { Location = new Point(405, 29), Size = new Size(55, 28), Minimum = 1, Maximum = 100, Value = 1, Font = new Font("Segoe UI", 9.5F) };

            btnThemMon = new Button
            {
                Text = "+ Thêm",
                Location = new Point(468, 27),
                Size = new Size(88, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false
            };
            btnThemMon.FlatAppearance.BorderSize = 0;
            btnThemMon.Click += BtnThemMon_Click;

            dgvChiTietHD = new DataGridView
            {
                Location = new Point(16, 68),
                Size = new Size(540, 305),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaDV", HeaderText = "Mã", Width = 45 });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên dịch vụ / món", Width = 205 });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuong", HeaderText = "SL", Width = 45 });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn giá", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThanhTien", HeaderText = "Thành tiền", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });

            btnGiamMon = new Button
            {
                Text = "- Giảm 1",
                Location = new Point(16, 384),
                Size = new Size(95, 34),
                BackColor = Color.FromArgb(245, 158, 11),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false
            };
            btnGiamMon.FlatAppearance.BorderSize = 0;
            btnGiamMon.Click += BtnGiamMon_Click;

            btnXoaMon = new Button
            {
                Text = "🗑 Xóa món",
                Location = new Point(120, 384),
                Size = new Size(105, 34),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false
            };
            btnXoaMon.FlatAppearance.BorderSize = 0;
            btnXoaMon.Click += BtnXoaMon_Click;

            lblTongTienDV = new Label
            {
                Text = "Tổng tiền dịch vụ: 0 đ",
                Location = new Point(310, 390),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(185, 28, 28)
            };

            grpDichVu.Controls.AddRange(new Control[] {
                lblChonMon, cboDichVu, lblSL, numSoLuong, btnThemMon,
                dgvChiTietHD, btnGiamMon, btnXoaMon, lblTongTienDV
            });
            this.Controls.Add(grpDichVu);

            // Real-time Timer (1 second)
            timerRealtime = new Timer { Interval = 1000 };
            timerRealtime.Tick += TimerRealtime_Tick;
            timerRealtime.Start();
        }

        private void LoadMenuComboBox()
        {
            try
            {
                dtMenu = banBUS.GetMenu();
                dtMenu.Columns.Add("HienThi", typeof(string), "TenDV + ' (' + DonGia + ' đ | Kho: ' + TonKho + ')'");
                cboDichVu.DataSource = dtMenu;
                cboDichVu.DisplayMember = "HienThi";
                cboDichVu.ValueMember = "MaDV";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message + "\nVui lòng chạy ScriptDB.sql trước khi mở ứng dụng!", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachBan()
        {
            try
            {
                flpBanBida.Controls.Clear();
                danhSachBan = banBUS.GetDanhSachBan();

                var dsBanTrong = danhSachBan.Where(b => b.TrangThai == "Trống").ToList();
                cboBanTrongChuyen.DataSource = dsBanTrong;
                cboBanTrongChuyen.DisplayMember = "TenBan";
                cboBanTrongChuyen.ValueMember = "MaBan";

                foreach (var ban in danhSachBan)
                {
                    Button btn = new Button
                    {
                        Width = 142,
                        Height = 115,
                        Margin = new Padding(8),
                        Tag = ban,
                        FlatStyle = FlatStyle.Flat,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        Cursor = Cursors.Hand
                    };
                    btn.FlatAppearance.BorderSize = 0;

                    CapNhatGiaoDienNutBan(btn, ban);
                    btn.Click += BtnBan_Click;
                    flpBanBida.Controls.Add(btn);
                }

                if (banHienTai != null)
                {
                    banHienTai = danhSachBan.FirstOrDefault(x => x.MaBan == banHienTai.MaBan);
                    HienThiChiTietBan(banHienTai);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải sơ đồ bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatGiaoDienNutBan(Button btn, BanBidaDTO ban)
        {
            if (ban.TrangThai == "Trống")
            {
                btn.BackColor = ColorTranslator.FromHtml("#28A745");
                btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n{ban.GiaTheoGio:N0} đ/h\n[TRỐNG]";
            }
            else if (ban.TrangThai == "Đang chơi")
            {
                btn.BackColor = ColorTranslator.FromHtml("#DC3545");
                string thoiGian = "00:00:00";
                if (ban.GioBatDau.HasValue)
                {
                    TimeSpan ts = DateTime.Now - ban.GioBatDau.Value;
                    if (ts.TotalSeconds < 0) ts = TimeSpan.Zero;
                    thoiGian = $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
                }
                btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\nĐANG CHƠI\n⏱ {thoiGian}";
            }
            else
            {
                btn.BackColor = ColorTranslator.FromHtml("#6C757D");
                btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n[BẢO TRÌ]";
            }
        }

        private void TimerRealtime_Tick(object sender, EventArgs e)
        {
            foreach (Control ctrl in flpBanBida.Controls)
            {
                if (ctrl is Button btn && btn.Tag is BanBidaDTO ban && ban.TrangThai == "Đang chơi")
                {
                    CapNhatGiaoDienNutBan(btn, ban);
                }
            }

            if (banHienTai != null && banHienTai.TrangThai == "Đang chơi" && banHienTai.GioBatDau.HasValue)
            {
                TimeSpan ts = DateTime.Now - banHienTai.GioBatDau.Value;
                if (ts.TotalSeconds < 0) ts = TimeSpan.Zero;
                lblThoiGianChoi.Text = $"Thời gian đã chơi: {(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
                decimal tienGio = hdBUS.TinhTienGioChoi(banHienTai.GioBatDau.Value, DateTime.Now, banHienTai.GiaTheoGio);
                lblTienGioTamTinh.Text = $"Tiền giờ tạm tính: {tienGio:N0} đ";
            }
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is BanBidaDTO ban)
            {
                banHienTai = ban;
                HienThiChiTietBan(ban);
            }
        }

        private void HienThiChiTietBan(BanBidaDTO ban)
        {
            if (ban == null) return;
            lblBanDangChon.Text = $"Bàn đang chọn: {ban.TenBan} ({ban.GiaTheoGio:N0} đ/giờ)";
            lblTrangThaiBan.Text = $"Trạng thái: {ban.TrangThai}";

            if (ban.TrangThai == "Trống")
            {
                lblGioBatDau.Text = "Giờ bắt đầu: ---";
                lblThoiGianChoi.Text = "Thời gian đã chơi: 00:00:00";
                lblTienGioTamTinh.Text = "Tiền giờ tạm tính: 0 đ";
                btnMoBan.Enabled = true;
                btnChuyenBan.Enabled = false;
                btnThanhToan.Enabled = false;
                btnThemMon.Enabled = false;
                btnGiamMon.Enabled = false;
                btnXoaMon.Enabled = false;
                hoaDonHienTai = null;
                dgvChiTietHD.DataSource = null;
                lblTongTienDV.Text = "Tổng tiền dịch vụ: 0 đ";
            }
            else if (ban.TrangThai == "Đang chơi")
            {
                btnMoBan.Enabled = false;
                btnChuyenBan.Enabled = cboBanTrongChuyen.Items.Count > 0;
                btnThanhToan.Enabled = true;
                btnThemMon.Enabled = true;
                btnGiamMon.Enabled = true;
                btnXoaMon.Enabled = true;

                hoaDonHienTai = hdBUS.GetHoaDonChuaThanhToan(ban.MaBan);
                if (hoaDonHienTai != null)
                {
                    lblGioBatDau.Text = $"Giờ bắt đầu: {hoaDonHienTai.GioBatDau:HH:mm:ss dd/MM/yyyy}";
                    LoadChiTietHoaDon(hoaDonHienTai.MaHD);
                }
            }
            else // Bảo trì
            {
                lblGioBatDau.Text = "Giờ bắt đầu: ---";
                lblThoiGianChoi.Text = "Bàn đang bảo trì";
                lblTienGioTamTinh.Text = "Tiền giờ tạm tính: 0 đ";
                btnMoBan.Enabled = false;
                btnChuyenBan.Enabled = false;
                btnThanhToan.Enabled = false;
                btnThemMon.Enabled = false;
                btnGiamMon.Enabled = false;
                btnXoaMon.Enabled = false;
                hoaDonHienTai = null;
                dgvChiTietHD.DataSource = null;
                lblTongTienDV.Text = "Tổng tiền dịch vụ: 0 đ";
            }
        }

        private void LoadChiTietHoaDon(int maHD)
        {
            dtChiTiet = hdBUS.GetChiTietHoaDon(maHD);
            dgvChiTietHD.DataSource = dtChiTiet;

            decimal tongDV = 0;
            foreach (DataRow r in dtChiTiet.Rows)
            {
                tongDV += Convert.ToDecimal(r["ThanhTien"]);
            }
            lblTongTienDV.Text = $"Tổng tiền dịch vụ: {tongDV:N0} đ";
        }

        private void BtnMoBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (banBUS.MoBan(banHienTai))
                {
                    LoadDanhSachBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnChuyenBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboBanTrongChuyen.SelectedItem is BanBidaDTO banDich)
                {
                    if (MessageBox.Show($"Chuyển khách từ {banHienTai.TenBan} sang {banDich.TenBan}?", "Xác nhận chuyển bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        banBUS.ChuyenBan(banHienTai, banDich);
                        banHienTai = banDich;
                        LoadDanhSachBan();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThemMon_Click(object sender, EventArgs e)
        {
            if (hoaDonHienTai == null || cboDichVu.SelectedValue == null) return;
            try
            {
                int maDV = Convert.ToInt32(cboDichVu.SelectedValue);
                DataRow rowMenu = dtMenu.Select($"MaDV = {maDV}").FirstOrDefault();
                if (rowMenu == null) return;

                MenuDichVuDTO mon = new MenuDichVuDTO
                {
                    MaDV = maDV,
                    TenDV = rowMenu["TenDV"].ToString(),
                    LoaiDV = rowMenu["LoaiDV"].ToString(),
                    DonGia = Convert.ToDecimal(rowMenu["DonGia"]),
                    TonKho = Convert.ToInt32(rowMenu["TonKho"])
                };

                int daGoi = 0;
                if (dtChiTiet != null)
                {
                    DataRow existing = dtChiTiet.Select($"MaDV = {maDV}").FirstOrDefault();
                    if (existing != null) daGoi = Convert.ToInt32(existing["SoLuong"]);
                }

                int sl = (int)numSoLuong.Value;
                if (hdBUS.ThemMon(hoaDonHienTai.MaHD, mon, sl, daGoi))
                {
                    LoadChiTietHoaDon(hoaDonHienTai.MaHD);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGiamMon_Click(object sender, EventArgs e)
        {
            if (hoaDonHienTai == null || dgvChiTietHD.CurrentRow == null) return;
            int maDV = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells[0].Value);
            hdBUS.GiamHoacXoaMon(hoaDonHienTai.MaHD, maDV, 1);
            LoadChiTietHoaDon(hoaDonHienTai.MaHD);
        }

        private void BtnXoaMon_Click(object sender, EventArgs e)
        {
            if (hoaDonHienTai == null || dgvChiTietHD.CurrentRow == null) return;
            int maDV = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells[0].Value);
            int sl = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells[2].Value);
            hdBUS.GiamHoacXoaMon(hoaDonHienTai.MaHD, maDV, sl);
            LoadChiTietHoaDon(hoaDonHienTai.MaHD);
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (banHienTai == null || hoaDonHienTai == null) return;
            decimal tongDV = 0;
            foreach (DataRow r in dtChiTiet.Rows) tongDV += Convert.ToDecimal(r["ThanhTien"]);

            using (var f = new frmThanhToan(banHienTai, hoaDonHienTai, tongDV))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadMenuComboBox();
                    LoadDanhSachBan();
                }
            }
        }
    }
}
