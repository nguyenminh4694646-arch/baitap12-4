using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BUS;

namespace GUI
{
    public class frmStatistics : Form
    {
        private readonly ThongKeBUS tkBUS = new ThongKeBUS();
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private ComboBox cboLoaiBan;
        private Label lblTongDoanhThu, lblTienGio, lblTienDV, lblSoLuot;
        private Chart chartDoanhThuNgay, chartTyTrongBan, chartTop5DV, chartKhungGio;
        private DataGridView dgvHieuSuatBan, dgvCanhBaoTonKho;

        public frmStatistics()
        {
            InitializeUI();
            LoadAllStatistics();
        }

        private void InitializeUI()
        {
            this.Text = "Billiards Club Management System - Báo Cáo & Thống Kê Kinh Doanh (frmStatistics)";
            this.Size = new Size(1340, 820);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = Color.FromArgb(241, 245, 249);

            // Filter Bar
            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.White, Padding = new Padding(12) };
            Label l1 = new Label { Text = "Từ ngày:", Location = new Point(15, 17), AutoSize = true };
            dtpTuNgay = new DateTimePicker { Location = new Point(80, 14), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(-7) };
            Label l2 = new Label { Text = "Đến ngày:", Location = new Point(225, 17), AutoSize = true };
            dtpDenNgay = new DateTimePicker { Location = new Point(295, 14), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Now };
            Label l3 = new Label { Text = "Loại bàn:", Location = new Point(440, 17), AutoSize = true };
            cboLoaiBan = new ComboBox { Location = new Point(505, 14), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiBan.Items.AddRange(new object[] { "Tất cả bàn", "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLoaiBan.SelectedIndex = 0;

            Button btnThongKe = new Button
            {
                Text = "🔍 Thống Kê",
                Location = new Point(675, 11),
                Size = new Size(125, 32),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.Click += (s, e) => LoadAllStatistics();

            Button btnXuatCSV = new Button
            {
                Text = "📥 Xuất Phiếu Nhập Kho (CSV)",
                Location = new Point(1080, 11),
                Size = new Size(220, 32),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnXuatCSV.FlatAppearance.BorderSize = 0;
            btnXuatCSV.Click += BtnXuatCSV_Click;

            pnlFilter.Controls.AddRange(new Control[] { l1, dtpTuNgay, l2, dtpDenNgay, l3, cboLoaiBan, btnThongKe, btnXuatCSV });
            this.Controls.Add(pnlFilter);

            // KPI Cards
            lblTongDoanhThu = CreateKpiCard("TỔNG DOANH THU", "0 đ", Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175), 15, 65);
            lblTienGio = CreateKpiCard("DOANH THU TIỀN GIỜ", "0 đ", Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52), 345, 65);
            lblTienDV = CreateKpiCard("DOANH THU DỊCH VỤ", "0 đ", Color.FromArgb(254, 226, 226), Color.FromArgb(153, 27, 27), 675, 65);
            lblSoLuot = CreateKpiCard("TỔNG LƯỢT KHÁCH", "0 Hóa đơn", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14), 1005, 65);

            // TabControl for 2 Views (3.1-3.2 & 3.3)
            TabControl tabs = new TabControl { Location = new Point(15, 160), Size = new Size(1295, 610), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            // TAB 1: Doanh thu & Hiệu suất bàn
            TabPage tab1 = new TabPage("1. Cơ cấu Doanh thu & Hiệu suất Bàn");
            tab1.BackColor = Color.White;

            chartDoanhThuNgay = new Chart { Location = new Point(12, 12), Size = new Size(760, 285) };
            chartDoanhThuNgay.ChartAreas.Add(new ChartArea("Area1"));
            chartDoanhThuNgay.Legends.Add(new Legend("Legend1"));
            chartDoanhThuNgay.Titles.Add("BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)");

            chartTyTrongBan = new Chart { Location = new Point(785, 12), Size = new Size(490, 285) };
            chartTyTrongBan.ChartAreas.Add(new ChartArea("Area2"));
            chartTyTrongBan.Legends.Add(new Legend("Legend2"));
            chartTyTrongBan.Titles.Add("TỶ TRỌNG DOANH THU THEO LOẠI BÀN");

            Label lblGrid1 = new Label { Text = "CHI TIẾT HIỆU SUẤT KHAI THÁC TỪNG BÀN BIDA", Location = new Point(12, 305), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            dgvHieuSuatBan = new DataGridView
            {
                Location = new Point(12, 330),
                Size = new Size(1263, 235),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            };
            tab1.Controls.AddRange(new Control[] { chartDoanhThuNgay, chartTyTrongBan, lblGrid1, dgvHieuSuatBan });

            // TAB 2: Top 5 Dịch vụ, Khung giờ vàng & Cảnh báo tồn kho
            TabPage tab2 = new TabPage("2. Top Dịch vụ, Khung giờ & Cảnh báo Tồn kho");
            tab2.BackColor = Color.White;

            chartTop5DV = new Chart { Location = new Point(12, 12), Size = new Size(630, 285) };
            chartTop5DV.ChartAreas.Add(new ChartArea("Area3"));
            chartTop5DV.Titles.Add("TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT");

            chartKhungGio = new Chart { Location = new Point(655, 12), Size = new Size(620, 285) };
            chartKhungGio.ChartAreas.Add(new ChartArea("Area4"));
            chartKhungGio.Titles.Add("PHÂN BỐ LƯỢT KHÁCH THEO KHUNG GIỜ TRONG NGÀY");

            Label lblGrid2 = new Label { Text = "⚠ DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (TonKho <= 10)", Location = new Point(12, 305), AutoSize = true, ForeColor = Color.Crimson, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            dgvCanhBaoTonKho = new DataGridView
            {
                Location = new Point(12, 330),
                Size = new Size(1263, 235),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvCanhBaoTonKho.CellFormatting += DgvCanhBaoTonKho_CellFormatting;
            tab2.Controls.AddRange(new Control[] { chartTop5DV, chartKhungGio, lblGrid2, dgvCanhBaoTonKho });

            tabs.TabPages.AddRange(new TabPage[] { tab1, tab2 });
            this.Controls.Add(tabs);
        }

        private Label CreateKpiCard(string title, string value, Color bgColor, Color fgColor, int x, int y)
        {
            Panel pnl = new Panel { Location = new Point(x, y), Size = new Size(305, 82), BackColor = bgColor, Padding = new Padding(12) };
            Label lblT = new Label { Text = title, Location = new Point(12, 10), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
            Label lblV = new Label { Text = value, Location = new Point(12, 34), AutoSize = true, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = fgColor };
            pnl.Controls.AddRange(new Control[] { lblT, lblV });
            this.Controls.Add(pnl);
            return lblV;
        }

        private void LoadAllStatistics()
        {
            try
            {
                DateTime tu = dtpTuNgay.Value;
                DateTime den = dtpDenNgay.Value;
                string loaiBan = cboLoaiBan.SelectedItem.ToString();

                // 1. Doanh thu theo ngày & KPI
                DataTable dtNgay = tkBUS.GetDoanhThuTheoNgay(tu, den, loaiBan);
                decimal tongDT = 0, tongGio = 0, tongDV = 0;
                int tongHD = 0;

                chartDoanhThuNgay.Series.Clear();
                Series sGio = new Series("Tiền giờ chơi") { ChartType = SeriesChartType.StackedColumn, Color = Color.FromArgb(37, 99, 235), IsValueShownAsLabel = true };
                Series sDV = new Series("Tiền dịch vụ") { ChartType = SeriesChartType.StackedColumn, Color = Color.FromArgb(249, 115, 22), IsValueShownAsLabel = true };

                foreach (DataRow r in dtNgay.Rows)
                {
                    string ngayStr = Convert.ToDateTime(r["Ngay"]).ToString("dd/MM");
                    decimal g = Convert.ToDecimal(r["TongTienGio"]);
                    decimal d = Convert.ToDecimal(r["TongTienDichVu"]);
                    tongGio += g;
                    tongDV += d;
                    tongDT += Convert.ToDecimal(r["TongDoanhThu"]);
                    tongHD += Convert.ToInt32(r["SoHoaDon"]);

                    sGio.Points.AddXY(ngayStr, g);
                    sDV.Points.AddXY(ngayStr, d);
                }
                chartDoanhThuNgay.Series.Add(sGio);
                chartDoanhThuNgay.Series.Add(sDV);

                lblTongDoanhThu.Text = $"{tongDT:N0} đ";
                lblTienGio.Text = $"{tongGio:N0} đ";
                lblTienDV.Text = $"{tongDV:N0} đ";
                lblSoLuot.Text = $"{tongHD} Hóa đơn";

                // 2. Tỷ trọng loại bàn (Pie)
                DataTable dtLoai = tkBUS.GetTyTrongLoaiBan(tu, den);
                chartTyTrongBan.Series.Clear();
                Series sPie = new Series("LoaiBan") { ChartType = SeriesChartType.Pie, IsValueShownAsLabel = true };
                sPie.Label = "#PERCENT{P1} (#VALX)";
                foreach (DataRow r in dtLoai.Rows)
                {
                    sPie.Points.AddXY(r["LoaiBan"].ToString(), Convert.ToDecimal(r["DoanhThu"]));
                }
                chartTyTrongBan.Series.Add(sPie);

                // 3. Hiệu suất từng bàn
                dgvHieuSuatBan.DataSource = tkBUS.GetHieuSuatTungBan(tu, den, loaiBan);

                // 4. Top 5 dịch vụ
                DataTable dtTop5 = tkBUS.GetTop5DichVu(tu, den);
                chartTop5DV.Series.Clear();
                Series sTop = new Series("Số lượng bán") { ChartType = SeriesChartType.Bar, Color = Color.FromArgb(220, 38, 38), IsValueShownAsLabel = true };
                foreach (DataRow r in dtTop5.Rows)
                {
                    sTop.Points.AddXY(r["TenDV"].ToString(), Convert.ToInt32(r["TongSoLuong"]));
                }
                chartTop5DV.Series.Add(sTop);

                // 5. Phân bố khung giờ
                DataTable dtGio = tkBUS.GetPhanBoKhungGio(tu, den);
                chartKhungGio.Series.Clear();
                Series sKG = new Series("Lượt khách") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(14, 165, 233), IsValueShownAsLabel = true };
                foreach (DataRow r in dtGio.Rows)
                {
                    sKG.Points.AddXY(r["KhungGio"].ToString(), Convert.ToInt32(r["SoLuot"]));
                }
                chartKhungGio.Series.Add(sKG);

                // 6. Cảnh báo tồn kho
                dgvCanhBaoTonKho.DataSource = tkBUS.GetCanhBaoTonKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCanhBaoTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCanhBaoTonKho.Rows[e.RowIndex].Cells["TonKho"].Value != null)
            {
                int tonKho = Convert.ToInt32(dgvCanhBaoTonKho.Rows[e.RowIndex].Cells["TonKho"].Value);
                if (tonKho <= 10)
                {
                    dgvCanhBaoTonKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    dgvCanhBaoTonKho.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkRed;
                    dgvCanhBaoTonKho.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
            }
        }

        private void BtnXuatCSV_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvCanhBaoTonKho.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có mặt hàng nào dưới định mức tồn kho.", "Thông báo");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = $"PhieuNhapKho_{DateTime.Now:yyyyMMdd}.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("MaDV,TenDV,LoaiDV,DonGia,TonKhoHienTai,TrangThaiCanhBao");
                    foreach (DataRow r in dt.Rows)
                    {
                        sb.AppendLine($"{r["MaDV"]},"{r["TenDV"]}","{r["LoaiDV"]}",{r["DonGia"]},{r["TonKho"]},"{r["TrangThaiCanhBao"]}"");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất báo cáo nhập hàng CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
