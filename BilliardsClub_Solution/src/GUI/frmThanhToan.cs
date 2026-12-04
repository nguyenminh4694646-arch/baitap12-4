using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmThanhToan : Form
    {
        private readonly HoaDonBUS hdBUS = new HoaDonBUS();
        private readonly BanBidaDTO ban;
        private readonly HoaDonDTO hoaDon;
        private readonly decimal tienDichVu;
        private decimal tienGioChoi;
        private DateTime gioKetThuc;

        private NumericUpDown numGiamGia;
        private Label lblTongThanhToan;

        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hoaDon, decimal tienDichVu)
        {
            this.ban = ban;
            this.hoaDon = hoaDon;
            this.tienDichVu = tienDichVu;
            this.gioKetThuc = DateTime.Now;
            this.tienGioChoi = hdBUS.TinhTienGioChoi(hoaDon.GioBatDau, gioKetThuc, ban.GiaTheoGio);
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Xác Nhận Thanh Toán Hóa Đơn";
            this.Size = new Size(440, 410);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = Color.White;

            Label lblHeader = new Label
            {
                Text = $"HÓA ĐƠN THANH TOÁN - {ban.TenBan.ToUpper()}",
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            this.Controls.Add(lblHeader);

            TimeSpan ts = gioKetThuc - hoaDon.GioBatDau;
            if (ts.TotalSeconds < 0) ts = TimeSpan.Zero;

            int y = 62;
            AddRow("Giờ bắt đầu:", $"{hoaDon.GioBatDau:HH:mm dd/MM/yyyy}", y); y += 32;
            AddRow("Giờ kết thúc:", $"{gioKetThuc:HH:mm dd/MM/yyyy}", y); y += 32;
            AddRow("Tổng thời gian:", $"{(int)ts.TotalHours} giờ {ts.Minutes} phút (Block 15p)", y); y += 32;
            AddRow("Tiền giờ chơi:", $"{tienGioChoi:N0} đ", y, true); y += 32;
            AddRow("Tiền dịch vụ:", $"{tienDichVu:N0} đ", y, true); y += 35;

            Label lblGG = new Label { Text = "Giảm giá (VNĐ):", Location = new Point(25, y + 3), AutoSize = true };
            numGiamGia = new NumericUpDown
            {
                Location = new Point(210, y),
                Size = new Size(185, 28),
                Maximum = 100000000,
                Increment = 5000,
                ThousandsSeparator = true
            };
            numGiamGia.ValueChanged += (s, e) => CapNhatTong();
            this.Controls.AddRange(new Control[] { lblGG, numGiamGia });
            y += 45;

            lblTongThanhToan = new Label
            {
                Text = $"TỔNG CỘNG: {(tienGioChoi + tienDichVu):N0} đ",
                Location = new Point(25, y),
                Size = new Size(375, 36),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.Crimson
            };
            this.Controls.Add(lblTongThanhToan);
            y += 50;

            Button btnXacNhan = new Button
            {
                Text = "✔ Xác nhận & In hóa đơn",
                Location = new Point(25, y),
                Size = new Size(235, 42),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.Click += BtnXacNhan_Click;

            Button btnHuy = new Button
            {
                Text = "Hủy",
                Location = new Point(275, y),
                Size = new Size(120, 42),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { btnXacNhan, btnHuy });
        }

        private void AddRow(string title, string val, int y, bool bold = false)
        {
            Label l1 = new Label { Text = title, Location = new Point(25, y), AutoSize = true };
            Label l2 = new Label
            {
                Text = val,
                Location = new Point(210, y),
                Size = new Size(185, 24),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10F, bold ? FontStyle.Bold : FontStyle.Regular)
            };
            this.Controls.AddRange(new Control[] { l1, l2 });
        }

        private void CapNhatTong()
        {
            decimal tong = tienGioChoi + tienDichVu - numGiamGia.Value;
            if (tong < 0) tong = 0;
            lblTongThanhToan.Text = $"TỔNG CỘNG: {tong:N0} đ";
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                bool ok = hdBUS.ThanhToan(hoaDon.MaHD, ban.MaBan, gioKetThuc, tienGioChoi, tienDichVu, numGiamGia.Value);
                if (ok)
                {
                    MessageBox.Show("Thanh toán thành công! Đã cập nhật kho và giải phóng bàn.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giao dịch thất bại (Đã Rollback): " + ex.Message, "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
