using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmQuanLyMenu : Form
    {
        private readonly BanBidaBUS banBUS = new BanBidaBUS();
        private DataGridView dgvMenu;
        private TextBox txtMaDV, txtTenDV;
        private ComboBox cboLoaiDV;
        private NumericUpDown numDonGia, numTonKho;

        public frmQuanLyMenu()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Quản Lý Menu Dịch Vụ & Tồn Kho";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = Color.White;

            Label l0 = new Label { Text = "Mã DV:", Location = new Point(20, 20), AutoSize = true };
            txtMaDV = new TextBox { Location = new Point(100, 17), Width = 80, ReadOnly = true };

            Label l1 = new Label { Text = "Tên dịch vụ:", Location = new Point(200, 20), AutoSize = true };
            txtTenDV = new TextBox { Location = new Point(290, 17), Width = 220 };

            Label l2 = new Label { Text = "Loại:", Location = new Point(525, 20), AutoSize = true };
            cboLoaiDV = new ComboBox { Location = new Point(570, 17), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLoaiDV.SelectedIndex = 0;

            Label l3 = new Label { Text = "Đơn giá:", Location = new Point(20, 58), AutoSize = true };
            numDonGia = new NumericUpDown { Location = new Point(100, 55), Width = 140, Maximum = 10000000, Increment = 1000, ThousandsSeparator = true };

            Label l4 = new Label { Text = "Tồn kho:", Location = new Point(265, 58), AutoSize = true };
            numTonKho = new NumericUpDown { Location = new Point(335, 55), Width = 100, Maximum = 10000 };

            Button btnThem = new Button { Text = "Thêm", Location = new Point(460, 52), Size = new Size(80, 30), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.Click += BtnThem_Click;

            Button btnSua = new Button { Text = "Cập nhật", Location = new Point(550, 52), Size = new Size(85, 30), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.Click += BtnSua_Click;

            Button btnXoa = new Button { Text = "Xóa", Location = new Point(645, 52), Size = new Size(75, 30), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.Click += BtnXoa_Click;

            dgvMenu = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(700, 320),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvMenu.CellClick += DgvMenu_CellClick;

            this.Controls.AddRange(new Control[] {
                l0, txtMaDV, l1, txtTenDV, l2, cboLoaiDV, l3, numDonGia, l4, numTonKho,
                btnThem, btnSua, btnXoa, dgvMenu
            });
        }

        private void LoadData()
        {
            dgvMenu.DataSource = banBUS.GetMenu();
        }

        private void DgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvMenu.Rows[e.RowIndex];
                txtMaDV.Text = row.Cells["MaDV"].Value.ToString();
                txtTenDV.Text = row.Cells["TenDV"].Value.ToString();
                cboLoaiDV.SelectedItem = row.Cells["LoaiDV"].Value.ToString();
                numDonGia.Value = Convert.ToDecimal(row.Cells["DonGia"].Value);
                numTonKho.Value = Convert.ToInt32(row.Cells["TonKho"].Value);
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                banBUS.ThemMenu(new MenuDichVuDTO
                {
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem.ToString(),
                    DonGia = numDonGia.Value,
                    TonKho = (int)numTonKho.Value
                });
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDV.Text)) return;
            try
            {
                banBUS.SuaMenu(new MenuDichVuDTO
                {
                    MaDV = int.Parse(txtMaDV.Text),
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem.ToString(),
                    DonGia = numDonGia.Value,
                    TonKho = (int)numTonKho.Value
                });
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDV.Text)) return;
            try
            {
                banBUS.XoaMenu(int.Parse(txtMaDV.Text));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Không thể xóa dịch vụ đã có trong hóa đơn: " + ex.Message); }
        }
    }
}
