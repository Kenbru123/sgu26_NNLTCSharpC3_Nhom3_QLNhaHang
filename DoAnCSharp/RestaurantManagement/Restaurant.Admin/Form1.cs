using Restaurant.Admin.Services;
using Restaurant.Application.DTOs;
using Restaurant.Admin.Controls;
using Restaurant.Application.DTOs.Account;

namespace Restaurant.Admin
{
    // Form chính gom các tab quản lý và điều phối dữ liệu tới Restaurant.API.
    public partial class Form1 : Form
    {
        private readonly MonAnApiService _monAnApiService;
        private readonly KhuVucApiService _khuVucApiService;
        private readonly BanAnApiService _banAnApiService;
        private readonly KhoApiService _khoApiService;
        private readonly AccountApiService _accountApiService;
        private readonly ThanhToanApiService _thanhToanApiService;
        private readonly GoiMonControl _goiMonControl;
        private readonly CheBienControl _cheBienControl;
        private readonly DashboardControl _dashboardControl;
        private readonly CongThucControl _congThucControl;
        private readonly DataGridView dgvBanAn = new();
        private readonly Panel pnlDanhSachBanAn = new();
        private readonly Label lblBanAnKhongCoKetQua = new();
        private readonly TextBox txtMaBan = new();
        private readonly TextBox txtTenBan = new();
        private readonly TextBox txtSoCho = new();
        private readonly TextBox txtTimBan = new();
        private readonly ComboBox cmbKhuVucBan = new();
        private readonly ComboBox cmbLocKhuVucBan = new();
        private readonly ComboBox cmbLocTrangThaiBan = new();
        private readonly CheckBox chkBanHoatDong = new();
        private readonly Button btnThemBan = new();
        private readonly Button btnSuaBan = new();
        private readonly Button btnXoaBan = new();
        private readonly Button btnCapNhatTrangThaiBan = new();
        private readonly TextBox txtMaMon = new();
        private readonly TextBox txtTenMon = new();
        private readonly TextBox txtMoTaMon = new();
        private readonly TextBox txtHinhAnhMon = new();
        private readonly CompactNumericUpDown nudDonGiaMon = new();
        private readonly ComboBox cmbDanhMucMon = new();
        private readonly TextBox txtTenDanhMuc = new();
        private readonly TextBox txtMoTaDanhMuc = new();
        private readonly CheckBox chkMonDangBan = new();
        private readonly Button btnThemMon = new();
        private readonly Button btnSuaMon = new();
        private readonly Button btnXoaMon = new();
        private readonly Button btnLamMoiMon = new();
        private readonly Button btnThemDanhMuc = new();
        private readonly DataGridView dgvKhoData = new();
        private readonly DataGridView dgvKhoLowStock = new();
        private readonly DataGridView dgvKhoPhieu = new();
        private readonly TextBox txtKhoTenNguyenLieu = new();
        private readonly TextBox txtKhoDonViTinh = new();
        private readonly CompactNumericUpDown nudKhoMucTonToiThieu = new();
        private readonly Button btnKhoThemNguyenLieu = new();
        private readonly DataGridView dgvThanhToan = new();
        private readonly DataGridView dgvDonOnline = new();
        private readonly OnlineOrderApiService _onlineOrderApiService = new();
        private readonly Button btnTaiLaiDonOnline = new();
        private readonly Button btnXacNhanDonOnline = new();
        private readonly Button btnHuyDonOnline = new();
        private readonly Button btnXemChiTietDonOnline = new();
        private readonly TextBox txtKhoMaNguyenLieuNhap = new();
        private readonly CompactNumericUpDown nudKhoSoLuongNhap = new();
        private readonly CompactNumericUpDown nudKhoDonGiaNhap = new();
        private readonly TextBox txtKhoGhiChuNhap = new();
        private readonly Button btnKhoNhapNhanh = new();
        private readonly TextBox txtKhoMaNguyenLieuXuat = new();
        private readonly CompactNumericUpDown nudKhoSoLuongXuat = new();
        private readonly ComboBox cmbKhoLoaiXuat = new();
        private readonly CompactNumericUpDown nudKhoMaChiTietDonHang = new();
        private readonly CompactNumericUpDown nudKhoMaNhanVienXuat = new();
        private readonly TextBox txtKhoLyDoXuat = new();
        private readonly TextBox txtKhoGhiChuXuat = new();
        private readonly Button btnKhoXuatNhanh = new();
        private readonly ComboBox cmbTrangThaiGiao = new();
        private readonly Button btnCapNhatTrangThaiGiao = new();
        private readonly Button btnKhoXacNhanNhap = new();
        private readonly Button btnKhoHuyNhap = new();
        private readonly Button btnKhoXacNhanXuat = new();
        private readonly Button btnKhoHuyXuat = new();
        private readonly Button btnDangXuat = new();
        private readonly DatBanApiService _datBanApiService;
        private readonly DataGridView dgvDatBan = new();
        private readonly ComboBox cmbLocTrangThaiDatBan = new();
        private readonly Button btnTaiLaiDatBan = new();
        private readonly Button btnXacNhanDatBan = new();
        private readonly Button btnHuyDatBan = new();
        private readonly Button btnDaDenDatBan = new();
        private readonly Button btnHoanTatDatBan = new();
        private readonly Button btnKhongDenDatBan = new();
        private readonly DataGridView dgvTaiKhoanNhanVien = new();
        private readonly TextBox txtTaiKhoanUsername = new();
        private readonly TextBox txtTaiKhoanPassword = new();
        private readonly TextBox txtTaiKhoanHoTen = new();
        private readonly TextBox txtTaiKhoanSoDienThoai = new();
        private readonly DateTimePicker dtpTaiKhoanNgaySinh = new();
        private readonly ComboBox cmbTaiKhoanVaiTro = new();
        private readonly Button btnTaiKhoanThem = new();
        private readonly Button btnTaiKhoanCapNhat = new();
        private readonly Button btnTaiKhoanDatLaiMatKhau = new();
        private readonly Button btnTaiKhoanDoiTrangThai = new();
        private readonly Button btnTaiKhoanLamMoi = new();
        private EmployeeAccountResponse? _selectedEmployeeAccount;
        private bool _loadingBanAn;
        private bool _loadingBanFilters;

        public Form1()
        {
            // Khởi tạo giao diện, API client và các control nghiệp vụ sau khi đăng nhập.
            InitializeComponent();

            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.Size = new Size(120, 34);
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.Location = new Point(ClientSize.Width - btnDangXuat.Width - 16, 8);
            btnDangXuat.Click += btnDangXuat_Click;
            Controls.Add(btnDangXuat);
            tabQuanLy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabQuanLy.Location = new Point(8, 48);
            tabQuanLy.Size = new Size(ClientSize.Width - 16, ClientSize.Height - 56);
            Resize += (_, _) =>
            {
                btnDangXuat.Location = new Point(ClientSize.Width - btnDangXuat.Width - 16, 8);
                tabQuanLy.Size = new Size(ClientSize.Width - 16, ClientSize.Height - 56);
            };
            btnDangXuat.BringToFront();

            _monAnApiService = new MonAnApiService();
            _khuVucApiService = new KhuVucApiService();
            _banAnApiService = new BanAnApiService();
            _khoApiService = new KhoApiService();
            _accountApiService = new AccountApiService();
            _thanhToanApiService = new ThanhToanApiService();
            _datBanApiService = new DatBanApiService();
            _goiMonControl = new GoiMonControl();
            _cheBienControl = new CheBienControl();
            _dashboardControl = new DashboardControl();
            _congThucControl = new CongThucControl();
            InitializeMonAnTab();
            InitializeCongThucTab();
            InitializeKhoTab();
            InitializePaymentTab();
            InitializeOnlineOrdersTab();
            ConfigureKhuVucGrid();
            InitializeBanAnTab();
            InitializeDatBanTab();
            var tabGoiMon = new TabPage("Gọi món")
            {
                Padding = new Padding(8)
            };
            tabGoiMon.Controls.Add(_goiMonControl);
            tabQuanLy.Controls.Add(tabGoiMon);
            var tabCheBien = new TabPage("Quản lý chế biến")
            {
                Padding = new Padding(8)
            };
            tabCheBien.Controls.Add(_cheBienControl);
            tabQuanLy.Controls.Add(tabCheBien);
            btnThemKhuVuc.Enabled = ApiSession.IsManager;
            InitializeAccountTab();
            InitializeDashboardTab();
            ConfigureReadableLayout();
        }

        private void InitializeCongThucTab()
        {
            if (!ApiSession.IsManager)
            {
                return;
            }

            var page = new TabPage("Công thức món")
            {
                Padding = new Padding(8)
            };
            page.Controls.Add(_congThucControl);
            tabQuanLy.Controls.Add(page);
        }

        private void InitializeDashboardTab()
        {
            var page = new TabPage("Dashboard")
            {
                Padding = new Padding(8)
            };
            page.Controls.Add(_dashboardControl);
            tabQuanLy.TabPages.Insert(0, page);
            tabQuanLy.SelectedIndex = 0;
        }

        private void ConfigureReadableLayout()
        {
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;

            tabQuanLy.Multiline = false;
            tabQuanLy.SizeMode = TabSizeMode.Fixed;
            tabQuanLy.ItemSize = new Size(132, 36);
            tabQuanLy.Padding = new Point(8, 4);

            foreach (var control in GetAllControls(this))
            {
                control.Font = new Font("Segoe UI", 10F);

                if (control is Button button)
                {
                    button.MinimumSize = new Size(0, 34);
                    button.Padding = new Padding(10, 5, 10, 5);
                    button.AutoSize = true;
                    button.AutoSizeMode = AutoSizeMode.GrowOnly;
                }
                else if (control is TextBox textBox)
                {
                    textBox.MinimumSize = new Size(0, 30);
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.MinimumSize = new Size(0, 30);
                    comboBox.Margin = new Padding(4, 3, 4, 3);
                }
                else if (control is NumericUpDown numericUpDown)
                {
                    numericUpDown.MinimumSize = new Size(0, 30);
                    numericUpDown.Margin = new Padding(4, 3, 4, 3);
                    ConfigureNonNegativeNumericInput(numericUpDown);
                }
                else if (control is DataGridView grid)
                {
                    grid.BackgroundColor = SystemColors.Window;
                    grid.BorderStyle = BorderStyle.FixedSingle;
                    grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                    grid.RowTemplate.Height = 32;
                    grid.ColumnHeadersHeight = 42;
                    grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                    grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
                    grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                    grid.RowTemplate.Height = 32;
                    grid.ColumnHeadersHeight = 42;
                    grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                    grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
                    grid.RowHeadersVisible = false;
                    grid.AllowUserToResizeRows = false;
                }
                else if (control is GroupBox groupBox)
                {
                    groupBox.Padding = new Padding(10, 24, 10, 10);
                }
            }
        }

        private void dgvTaiKhoanNhanVien_SelectionChanged(object? sender, EventArgs e)
        {
            _selectedEmployeeAccount = dgvTaiKhoanNhanVien.CurrentRow?.DataBoundItem as EmployeeAccountResponse;
            var selected = _selectedEmployeeAccount;
            btnTaiKhoanCapNhat.Enabled = selected is not null;
            btnTaiKhoanDatLaiMatKhau.Enabled = selected is not null;
            btnTaiKhoanDoiTrangThai.Enabled = selected is not null;
            if (selected is null)
            {
                return;
            }

            txtTaiKhoanUsername.Text = selected.UserName;
            txtTaiKhoanUsername.ReadOnly = true;
            txtTaiKhoanHoTen.Text = selected.FullName;
            txtTaiKhoanSoDienThoai.Text = selected.PhoneNumber ?? string.Empty;
            dtpTaiKhoanNgaySinh.Checked = selected.BirthDate.HasValue;
            if (selected.BirthDate is DateOnly birthDate)
            {
                dtpTaiKhoanNgaySinh.Value = birthDate.ToDateTime(TimeOnly.MinValue);
            }

            cmbTaiKhoanVaiTro.SelectedItem = selected.RoleName;
            btnTaiKhoanDoiTrangThai.Text = selected.IsActive ? "Khóa tài khoản" : "Mở khóa tài khoản";
        }

        private async Task UpdateSelectedEmployeeProfileAsync()
        {
            if (_selectedEmployeeAccount is null)
            {
                return;
            }

            try
            {
                await _accountApiService.UpdateProfileAsync(_selectedEmployeeAccount.AccountId, new UpdateEmployeeProfileRequest
                {
                    FullName = txtTaiKhoanHoTen.Text.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(txtTaiKhoanSoDienThoai.Text) ? null : txtTaiKhoanSoDienThoai.Text.Trim(),
                    BirthDate = dtpTaiKhoanNgaySinh.Checked ? DateOnly.FromDateTime(dtpTaiKhoanNgaySinh.Value) : null
                });
                await _accountApiService.UpdateRoleAsync(_selectedEmployeeAccount.AccountId, new UpdateRoleRequest
                {
                    RoleName = cmbTaiKhoanVaiTro.SelectedItem?.ToString() ?? "NhanVien"
                });
                await LoadEmployeeAccountsAsync();
                MessageBox.Show("Đã cập nhật tài khoản.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể cập nhật tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ResetSelectedEmployeePasswordAsync()
        {
            if (_selectedEmployeeAccount is null)
            {
                return;
            }

            using var dialog = new Form
            {
                Text = "Đặt lại mật khẩu",
                Size = new Size(360, 145),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var password = new TextBox { UseSystemPasswordChar = true, Location = new Point(20, 20), Width = 300 };
            var save = new Button { Text = "Lưu", DialogResult = DialogResult.OK, Location = new Point(150, 62), Width = 80 };
            var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Location = new Point(240, 62), Width = 80 };
            dialog.Controls.AddRange([password, save, cancel]);
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(password.Text))
            {
                return;
            }

            try
            {
                await _accountApiService.ChangePasswordAsync(_selectedEmployeeAccount.AccountId, new ChangePasswordRequest { NewPassword = password.Text });
                MessageBox.Show("Đã đặt lại mật khẩu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể đặt lại mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ToggleSelectedEmployeeStatusAsync()
        {
            if (_selectedEmployeeAccount is null)
            {
                return;
            }

            try
            {
                await _accountApiService.UpdateStatusAsync(_selectedEmployeeAccount.AccountId, new UpdateAccountStatusRequest
                {
                    IsActive = !_selectedEmployeeAccount.IsActive
                });
                await LoadEmployeeAccountsAsync();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể cập nhật trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetEmployeeAccountEditor()
        {
            _selectedEmployeeAccount = null;
            dgvTaiKhoanNhanVien.ClearSelection();
            txtTaiKhoanUsername.Clear();
            txtTaiKhoanUsername.ReadOnly = false;
            txtTaiKhoanPassword.Clear();
            txtTaiKhoanHoTen.Clear();
            txtTaiKhoanSoDienThoai.Clear();
            dtpTaiKhoanNgaySinh.Checked = false;
            cmbTaiKhoanVaiTro.SelectedIndex = 0;
            btnTaiKhoanCapNhat.Enabled = false;
            btnTaiKhoanDatLaiMatKhau.Enabled = false;
            btnTaiKhoanDoiTrangThai.Enabled = false;
            btnTaiKhoanDoiTrangThai.Text = "Bật/tắt tài khoản";
        }

        private static IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                yield return control;

                foreach (var child in GetAllControls(control))
                {
                    yield return child;
                }
            }
        }

        private void InitializeOnlineOrdersTab()
        {
            if (!ApiSession.IsManager)
            {
                return;
            }

            var page = new TabPage("Đơn online") { Padding = new Padding(12) };
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0)
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 4, 0, 4)
            };
            btnTaiLaiDonOnline.Text = "Tải lại đơn online";
            btnTaiLaiDonOnline.Size = new Size(150, 34);
            btnTaiLaiDonOnline.Click += async (_, _) => await LoadOnlineOrdersAsync();
            toolbar.Controls.Add(btnTaiLaiDonOnline);
            btnXacNhanDonOnline.Text = "Xác nhận đơn";
            btnXacNhanDonOnline.Size = new Size(130, 34);
            btnXacNhanDonOnline.Click += async (_, _) => await UpdateOnlineOrderStatusAsync("DangPhucVu");
            toolbar.Controls.Add(btnXacNhanDonOnline);
            btnHuyDonOnline.Text = "Hủy đơn";
            btnHuyDonOnline.Size = new Size(100, 34);
            btnHuyDonOnline.Click += async (_, _) => await UpdateOnlineOrderStatusAsync("DaHuy");
            toolbar.Controls.Add(btnHuyDonOnline);
            btnXemChiTietDonOnline.Text = "Xem chi tiết";
            btnXemChiTietDonOnline.Size = new Size(120, 34);
            btnXemChiTietDonOnline.Click += (_, _) => ShowOnlineOrderDetails();
            toolbar.Controls.Add(btnXemChiTietDonOnline);

            cmbTrangThaiGiao.Size = new Size(140, 34);
            cmbTrangThaiGiao.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrangThaiGiao.Items.AddRange(new object[] { "ChoLayHang", "DangGiao", "DaGiao", "DaNhan", "HoanTat" });
            cmbTrangThaiGiao.SelectedIndex = 0;
            toolbar.Controls.Add(cmbTrangThaiGiao);
            btnCapNhatTrangThaiGiao.Text = "Cập nhật giao hàng";
            btnCapNhatTrangThaiGiao.Size = new Size(160, 34);
            btnCapNhatTrangThaiGiao.Click += async (_, _) => await UpdateSelectedOnlineDeliveryStatusAsync();
            toolbar.Controls.Add(btnCapNhatTrangThaiGiao);
            panel.Controls.Add(toolbar, 0, 0);

            dgvDonOnline.Dock = DockStyle.Fill;
            dgvDonOnline.ReadOnly = true;
            dgvDonOnline.AutoGenerateColumns = false;
            dgvDonOnline.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonOnline.SelectionChanged += (_, _) => UpdateOnlineOrderActionState();
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.MaDonHang), HeaderText = "Mã đơn", FillWeight = 45, MinimumWidth = 55 });
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.LoaiDon), HeaderText = "Loại nhận", FillWeight = 90, MinimumWidth = 100 });
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.TenNguoiNhan), HeaderText = "Người nhận", FillWeight = 100, MinimumWidth = 100 });
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.SDTNguoiNhan), HeaderText = "Số điện thoại", FillWeight = 90, MinimumWidth = 100 });
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.TrangThaiDon), HeaderText = "Trạng thái đơn", FillWeight = 105, MinimumWidth = 115 });
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.TrangThaiGiao), HeaderText = "Trạng thái giao", FillWeight = 105, MinimumWidth = 115 });
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.TongTien), HeaderText = "Tổng tiền", FillWeight = 75, MinimumWidth = 85, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvDonOnline.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OnlineOrderResponse.ThoiGianTao), HeaderText = "Thời gian", FillWeight = 95, MinimumWidth = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
            panel.Controls.Add(dgvDonOnline, 0, 1);
            page.Controls.Add(panel);
            tabQuanLy.Controls.Add(page);
        }

        private void InitializeDatBanTab()
        {
            var page = new TabPage("Đặt bàn")
            {
                Padding = new Padding(12)
            };
            var filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 4, 0, 4)
            };
            filters.Controls.Add(new Label
            {
                Text = "Trạng thái",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 8, 8, 0)
            });
            cmbLocTrangThaiDatBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocTrangThaiDatBan.Width = 180;
            cmbLocTrangThaiDatBan.DataSource = new[]
            {
                new { Text = "Tất cả", Value = "TatCa" },
                new { Text = "Chờ xác nhận", Value = "ChoXacNhan" },
                new { Text = "Đã xác nhận", Value = "DaXacNhan" },
                new { Text = "Đã đến", Value = "DaDen" },
                new { Text = "Hoàn tất", Value = "HoanTat" },
                new { Text = "Đã hủy", Value = "DaHuy" },
                new { Text = "Không đến", Value = "KhongDen" }
            };
            cmbLocTrangThaiDatBan.DisplayMember = "Text";
            cmbLocTrangThaiDatBan.ValueMember = "Value";
            cmbLocTrangThaiDatBan.SelectedIndexChanged += async (_, _) =>
                await LoadDatBanAsync();
            filters.Controls.Add(cmbLocTrangThaiDatBan);

            btnTaiLaiDatBan.Text = "Tải lại danh sách";
            btnTaiLaiDatBan.Click += async (_, _) => await LoadDatBanAsync();
            filters.Controls.Add(btnTaiLaiDatBan);

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 4, 0, 4)
            };
            btnXacNhanDatBan.Text = "Xác nhận đặt bàn";
            btnHuyDatBan.Text = "Hủy đặt bàn";
            btnDaDenDatBan.Text = "Khách đã đến";
            btnHoanTatDatBan.Text = "Hoàn tất";
            btnKhongDenDatBan.Text = "Không đến";
            btnXacNhanDatBan.Click += async (_, _) => await UpdateDatBanStatusAsync("DaXacNhan");
            btnHuyDatBan.Click += async (_, _) => await UpdateDatBanStatusAsync("DaHuy");
            btnDaDenDatBan.Click += async (_, _) => await UpdateDatBanStatusAsync("DaDen");
            btnHoanTatDatBan.Click += async (_, _) => await UpdateDatBanStatusAsync("HoanTat");
            btnKhongDenDatBan.Click += async (_, _) => await UpdateDatBanStatusAsync("KhongDen");
            actions.Controls.AddRange(
            [
                btnXacNhanDatBan,
                btnHuyDatBan,
                btnDaDenDatBan,
                btnHoanTatDatBan,
                btnKhongDenDatBan
            ]);

            dgvDatBan.Dock = DockStyle.Fill;
            dgvDatBan.ReadOnly = true;
            dgvDatBan.AllowUserToAddRows = false;
            dgvDatBan.MultiSelect = false;
            dgvDatBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatBan.AutoGenerateColumns = false;
            dgvDatBan.Columns.AddRange(
            [
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.MaDatBan),
                    HeaderText = "Mã đặt bàn",
                    Width = 90
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.HoTenKhachHang),
                    HeaderText = "Khách hàng",
                    Width = 170
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.SoDienThoaiKhachHang),
                    HeaderText = "Số điện thoại",
                    Width = 130
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.TenBan),
                    HeaderText = "Bàn",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.TenKhuVuc),
                    HeaderText = "Khu vực",
                    Width = 120
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.ThoiGianDen),
                    HeaderText = "Thời gian đến",
                    Width = 150,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.SoLuongKhach),
                    HeaderText = "Số khách",
                    Width = 90
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.TrangThai),
                    HeaderText = "Trạng thái",
                    Width = 130
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(DatBanManagementResponse.GhiChu),
                    HeaderText = "Ghi chú",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                }
            ]);
            dgvDatBan.CellFormatting += (_, e) =>
            {
                if (e.RowIndex >= 0 &&
                    dgvDatBan.Columns[e.ColumnIndex].DataPropertyName ==
                    nameof(DatBanManagementResponse.TrangThai) &&
                    e.Value is string status)
                {
                    e.Value = DatBanStatusLabel(status);
                    e.FormattingApplied = true;
                }
            };
            dgvDatBan.SelectionChanged += (_, _) => UpdateDatBanActionStates();

            page.Controls.Add(dgvDatBan);
            page.Controls.Add(actions);
            page.Controls.Add(filters);
            tabQuanLy.Controls.Add(page);
        }

        private async Task LoadDatBanAsync()
        {
            try
            {
                var status = cmbLocTrangThaiDatBan.SelectedValue?.ToString();
                dgvDatBan.DataSource = await _datBanApiService.GetAllAsync(status);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Không thể tải danh sách đặt bàn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                UpdateDatBanActionStates();
            }
        }

        private async Task UpdateDatBanStatusAsync(string status)
        {
            if (dgvDatBan.CurrentRow?.DataBoundItem is not DatBanManagementResponse reservation)
            {
                MessageBox.Show(
                    this,
                    "Hãy chọn một yêu cầu đặt bàn.",
                    "Chưa chọn đặt bàn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _datBanApiService.UpdateStatusAsync(reservation.MaDatBan, status);
                await LoadDatBanAsync();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Không thể cập nhật đặt bàn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateDatBanActionStates()
        {
            var status = (dgvDatBan.CurrentRow?.DataBoundItem as DatBanManagementResponse)?.TrangThai;
            btnXacNhanDatBan.Enabled = status == "ChoXacNhan";
            btnHuyDatBan.Enabled = status is "ChoXacNhan" or "DaXacNhan";
            btnDaDenDatBan.Enabled = status == "DaXacNhan";
            btnHoanTatDatBan.Enabled = status == "DaDen";
            btnKhongDenDatBan.Enabled = status == "DaDen";
        }

        private static string DatBanStatusLabel(string status) => status switch
        {
            "ChoXacNhan" => "Chờ xác nhận",
            "DaXacNhan" => "Đã xác nhận",
            "DaDen" => "Đã đến",
            "HoanTat" => "Hoàn tất",
            "DaHuy" => "Đã hủy",
            "KhongDen" => "Không đến",
            _ => status
        };

        private async Task UpdateSelectedOnlineDeliveryStatusAsync()
        {
            if (dgvDonOnline.CurrentRow?.DataBoundItem is not OnlineOrderResponse order ||
                cmbTrangThaiGiao.SelectedItem?.ToString() is not { Length: > 0 } status)
            {
                MessageBox.Show("Vui lòng chọn đơn giao hàng và trạng thái.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (order.LoaiDon != "OnlineGiaoHang")
            {
                MessageBox.Show(
                    "Chỉ đơn giao tận nơi mới có trạng thái giao hàng.",
                    "Không áp dụng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _onlineOrderApiService.UpdateDeliveryStatusAsync(order.MaDonHang, status);
                await LoadOnlineOrdersAsync();
                MessageBox.Show("Đã cập nhật trạng thái giao hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể cập nhật giao hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowOnlineOrderDetails()
        {
            if (dgvDonOnline.CurrentRow?.DataBoundItem is not OnlineOrderResponse order)
            {
                MessageBox.Show("Vui lòng chọn một đơn online.", "Chưa chọn đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var items = string.Join(Environment.NewLine, order.MonAn.Select(item =>
                $"- {item.TenMon} x{item.SoLuong}: {item.ThanhTien:N0} đ"));
            MessageBox.Show(
                $"Mã đơn: {order.MaDonHang}\n" +
                $"Người nhận: {order.TenNguoiNhan}\n" +
                $"Số điện thoại: {order.SDTNguoiNhan}\n" +
                $"Địa chỉ: {order.DiaChiGiao ?? "Nhận tại quầy"}\n" +
                $"Trạng thái đơn: {order.TrangThaiDon}\n" +
                $"Trạng thái giao: {order.TrangThaiGiao ?? "Không áp dụng"}\n" +
                $"Tổng tiền: {order.TongTien:N0} đ\n\nMón ăn:\n{items}",
                "Chi tiết đơn online", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task UpdateOnlineOrderStatusAsync(string status)
        {
            if (dgvDonOnline.CurrentRow?.DataBoundItem is not OnlineOrderResponse order)
            {
                MessageBox.Show("Vui lòng chọn một đơn online.", "Chưa chọn đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _onlineOrderApiService.UpdateStatusAsync(order.MaDonHang, status);
                await LoadOnlineOrdersAsync();
                MessageBox.Show(status == "DangPhucVu" ? "Đã xác nhận đơn và chuyển sang chế biến." : "Đã hủy đơn online.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể cập nhật đơn online", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOnlineOrdersAsync()
        {
            try
            {
                dgvDonOnline.DataSource = await _onlineOrderApiService.GetAllAsync();
                dgvDonOnline.ClearSelection();
                UpdateOnlineOrderActionState();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể tải đơn online", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOnlineOrderActionState()
        {
            var order = dgvDonOnline.CurrentRow?.DataBoundItem as OnlineOrderResponse;
            var canProcess = order?.TrangThaiDon == "ChoXacNhan";
            var canUpdateDelivery = order?.LoaiDon == "OnlineGiaoHang";
            btnXacNhanDonOnline.Enabled = canProcess;
            btnHuyDonOnline.Enabled = canProcess;
            cmbTrangThaiGiao.Enabled = canUpdateDelivery;
            btnCapNhatTrangThaiGiao.Enabled = canUpdateDelivery;
        }
        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return;
            }

            ApiSession.Clear();
            Close();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await _dashboardControl.LoadAsync();
            await LoadMonAnAsync();
            await LoadKhuVucAsync();
            await LoadBanAnAsync();
            await LoadDatBanAsync();
            await LoadKhoAsync();
            await LoadPaymentAsync();
            if (ApiSession.IsManager)
            {
                await LoadOnlineOrdersAsync();
            }
            await _goiMonControl.LoadAsync();
            await _cheBienControl.LoadAsync();
            if (ApiSession.IsManager)
            {
                await LoadEmployeeAccountsAsync();
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await LoadMonAnAsync();
        }

        private async Task LoadMonAnAsync()
        {
            try
            {
                var categoriesTask = _monAnApiService.GetCategoriesAsync();
                var foodsTask = _monAnApiService.GetAllAsync();
                await Task.WhenAll(categoriesTask, foodsTask);
                var foods = await foodsTask;
                var categories = await categoriesTask;

                cmbDanhMucMon.DataSource = categories;
                cmbDanhMucMon.DisplayMember = nameof(FoodCategoryResponse.TenDanhMuc);
                cmbDanhMucMon.ValueMember = nameof(FoodCategoryResponse.MaDanhMuc);
                dgvMonAn.DataSource = foods;
                dgvMonAn.ClearSelection();
                ResetMonAnForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu món ăn.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadKhoAsync()
        {
            try
            {
                var ingredients = await _khoApiService.GetIngredientsAsync();
                var lowStock = await _khoApiService.GetLowStockIngredientsAsync();
                var purchaseReceipts = await _khoApiService.GetPurchaseReceiptsAsync();
                var issueReceipts = await _khoApiService.GetIssueReceiptsAsync();

                if (dgvKhoData is not null)
                {
                    dgvKhoData.DataSource = ingredients;
                    dgvKhoData.ClearSelection();
                }

                if (dgvKhoLowStock is not null)
                {
                    dgvKhoLowStock.DataSource = lowStock;
                    dgvKhoLowStock.ClearSelection();
                }

                if (dgvKhoPhieu is not null)
                {
                    var rows = new List<object>();
                    foreach (var receipt in purchaseReceipts)
                    {
                        rows.Add(new
                        {
                            MaPhieu = receipt.MaPhieuNhap,
                            Loai = "Nhập kho",
                            TrangThai = receipt.TrangThai,
                            ThoiGian = receipt.ThoiGianNhap,
                            GhiChu = receipt.GhiChu ?? string.Empty
                        });
                    }

                    foreach (var receipt in issueReceipts)
                    {
                        rows.Add(new
                        {
                            MaPhieu = receipt.MaPhieuXuat,
                            Loai = "Xuất kho",
                            TrangThai = receipt.TrangThai,
                            ThoiGian = receipt.ThoiGianXuat,
                            GhiChu = receipt.GhiChu ?? string.Empty
                        });
                    }

                    dgvKhoPhieu.DataSource = rows
                        .OrderByDescending(item => (DateTime)item.GetType().GetProperty("ThoiGian")!.GetValue(item)!)
                        .ToList();
                    dgvKhoPhieu.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu kho.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task CreateIngredientAsync()
        {
            var name = txtKhoTenNguyenLieu.Text.Trim();
            var unit = txtKhoDonViTinh.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show("Vui lòng nhập tên nguyên liệu và đơn vị tính.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _khoApiService.CreateIngredientAsync(new CreateNguyenLieuRequest
                {
                    TenNguyenLieu = name,
                    DonViTinh = unit,
                    MucTonToiThieu = nudKhoMucTonToiThieu.Value,
                    TrangThai = true
                });

                txtKhoTenNguyenLieu.Clear();
                txtKhoDonViTinh.Clear();
                nudKhoMucTonToiThieu.Value = 0;
                await LoadKhoAsync();
                MessageBox.Show("Đã thêm nguyên liệu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể thêm nguyên liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadPaymentAsync()
        {
            try
            {
                if (dgvThanhToan is null)
                {
                    return;
                }

                var orders = await new GoiMonApiService().GetOrdersAsync();
                var rows = new List<object>();
                foreach (var order in orders)
                {
                    var invoice = await _thanhToanApiService.GetInvoiceAsync(order.MaDonHang);
                    rows.Add(new
                    {
                        order.MaDonHang,
                        order.MaBan,
                        order.TenBan,
                        order.TrangThaiDon,
                        order.SoMon,
                        order.TongTien,
                        HoaDon = invoice is null ? "Chưa có" : invoice.TrangThaiThanhToan
                    });
                }

                dgvThanhToan.DataSource = rows;
                dgvThanhToan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu thanh toán.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void InitializeKhoTab()
        {
            var page = new TabPage("Kho");
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            var khoTabs = new TabControl
            {
                Dock = DockStyle.Fill
            };
            var overviewPage = new TabPage("Tổng quan tồn kho")
            {
                Padding = new Padding(12)
            };
            var movementPage = new TabPage("Nhập / xuất kho")
            {
                Padding = new Padding(12),
                AutoScroll = true
            };
            khoTabs.TabPages.Add(overviewPage);
            khoTabs.TabPages.Add(movementPage);
            panel.Controls.Add(khoTabs);

            var movementRoot = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(0)
            };
            movementRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 420));
            movementRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            movementRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            movementRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            movementPage.Controls.Add(movementRoot);

            var movementEditors = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 0, 0, 8)
            };
            movementEditors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            movementEditors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            movementEditors.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
            movementEditors.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
            movementRoot.Controls.Add(movementEditors, 0, 0);

            var grpThemNguyenLieu = new GroupBox
            {
                Text = "Thêm nguyên liệu",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            movementEditors.Controls.Add(grpThemNguyenLieu, 0, 0);

            var nhapInner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2,
                Padding = new Padding(8, 28, 8, 8)
            };
            nhapInner.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            nhapInner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            nhapInner.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            nhapInner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            nhapInner.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            nhapInner.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            grpThemNguyenLieu.Controls.Add(nhapInner);

            nhapInner.Controls.Add(CreateWarehouseLabel("Tên nguyên liệu"), 0, 0);
            txtKhoTenNguyenLieu.Dock = DockStyle.Fill;
            nhapInner.Controls.Add(txtKhoTenNguyenLieu, 1, 0);
            nhapInner.Controls.Add(CreateWarehouseLabel("ĐVT"), 2, 0);
            txtKhoDonViTinh.Dock = DockStyle.Fill;
            nhapInner.Controls.Add(txtKhoDonViTinh, 3, 0);

            nhapInner.Controls.Add(CreateWarehouseLabel("Tồn tối thiểu"), 0, 1);
            nudKhoMucTonToiThieu.Dock = DockStyle.Fill;
            nudKhoMucTonToiThieu.DecimalPlaces = 2;
            nudKhoMucTonToiThieu.Minimum = 0;
            nudKhoMucTonToiThieu.Maximum = 999999999;
            ConfigureNonNegativeNumericInput(nudKhoMucTonToiThieu);
            nhapInner.Controls.Add(nudKhoMucTonToiThieu, 1, 1);

            btnKhoThemNguyenLieu.Text = "Thêm nguyên liệu";
            btnKhoThemNguyenLieu.AutoSize = true;
            btnKhoThemNguyenLieu.Anchor = AnchorStyles.Left;
            btnKhoThemNguyenLieu.Click += async (_, _) => await CreateIngredientAsync();
            nhapInner.Controls.Add(btnKhoThemNguyenLieu, 2, 1);
            nhapInner.SetColumnSpan(btnKhoThemNguyenLieu, 2);

            var lblKho = new Label
            {
                Text = "Tồn kho nguyên liệu",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(0, 4, 0, 0)
            };
            overviewPage.Controls.Add(lblKho);

            dgvKhoData.Dock = DockStyle.Top;
            dgvKhoData.Height = 190;
            dgvKhoData.ReadOnly = true;
            dgvKhoData.AutoGenerateColumns = false;
            dgvKhoData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.MaNguyenLieu), HeaderText = "Mã", Width = 60 });
            dgvKhoData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.TenNguyenLieu), HeaderText = "Tên nguyên liệu", Width = 220 });
            dgvKhoData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.DonViTinh), HeaderText = "ĐVT", Width = 80 });
            dgvKhoData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.MucTonToiThieu), HeaderText = "Tối thiểu", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            dgvKhoData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.TonKho), HeaderText = "Tồn kho", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            dgvKhoData.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(NguyenLieuDto.TrangThai), HeaderText = "Hoạt động", Width = 100 });
            dgvKhoData.SelectionChanged += (_, _) =>
            {
                if (dgvKhoData.CurrentRow?.DataBoundItem is not NguyenLieuDto ingredient)
                {
                    return;
                }

                txtKhoMaNguyenLieuNhap.Text = ingredient.MaNguyenLieu.ToString();
                txtKhoMaNguyenLieuXuat.Text = ingredient.MaNguyenLieu.ToString();
            };
            overviewPage.Controls.Add(dgvKhoData);

            var lblTonThap = new Label
            {
                Text = "Nguyên liệu dưới mức tối thiểu",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(0, 4, 0, 0)
            };
            overviewPage.Controls.Add(lblTonThap);

            dgvKhoLowStock.Dock = DockStyle.Top;
            dgvKhoLowStock.Height = 175;
            dgvKhoLowStock.ReadOnly = true;
            dgvKhoLowStock.AutoGenerateColumns = false;
            dgvKhoLowStock.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.MaNguyenLieu), HeaderText = "Mã", Width = 60 });
            dgvKhoLowStock.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.TenNguyenLieu), HeaderText = "Tên nguyên liệu", Width = 220 });
            dgvKhoLowStock.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.DonViTinh), HeaderText = "ĐVT", Width = 80 });
            dgvKhoLowStock.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.MucTonToiThieu), HeaderText = "Tối thiểu", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            dgvKhoLowStock.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(NguyenLieuDto.TonKho), HeaderText = "Tồn kho", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            overviewPage.Controls.Add(dgvKhoLowStock);

            var grpNhapNhanh = new GroupBox
            {
                Text = "Nhập kho",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Padding = new Padding(12, 28, 12, 10)
            };
            movementEditors.Controls.Add(grpNhapNhanh, 0, 1);
            movementEditors.SetColumnSpan(grpNhapNhanh, 2);

            var nhapLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 3,
                Padding = new Padding(0)
            };
            nhapLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            nhapLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            nhapLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            nhapLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            nhapLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            nhapLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            nhapLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            grpNhapNhanh.Controls.Add(nhapLayout);

            nhapLayout.Controls.Add(CreateWarehouseLabel("Mã NL"), 0, 0);
            txtKhoMaNguyenLieuNhap.Dock = DockStyle.Fill;
            nhapLayout.Controls.Add(txtKhoMaNguyenLieuNhap, 1, 0);
            nhapLayout.Controls.Add(CreateWarehouseLabel("Số lượng"), 2, 0);
            nudKhoSoLuongNhap.Dock = DockStyle.Fill;
            nudKhoSoLuongNhap.DecimalPlaces = 2;
            nudKhoSoLuongNhap.Minimum = 1;
            nudKhoSoLuongNhap.Maximum = 999999;
            nudKhoSoLuongNhap.Value = 1;
            ConfigureNonNegativeNumericInput(nudKhoSoLuongNhap);
            nhapLayout.Controls.Add(nudKhoSoLuongNhap, 3, 0);

            nhapLayout.Controls.Add(CreateWarehouseLabel("Đơn giá"), 0, 1);
            nudKhoDonGiaNhap.Dock = DockStyle.Fill;
            nudKhoDonGiaNhap.DecimalPlaces = 2;
            nudKhoDonGiaNhap.Minimum = 0;
            nudKhoDonGiaNhap.Maximum = 999999999;
            nudKhoDonGiaNhap.Value = 0;
            ConfigureNonNegativeNumericInput(nudKhoDonGiaNhap);
            nhapLayout.Controls.Add(nudKhoDonGiaNhap, 1, 1);
            nhapLayout.Controls.Add(CreateWarehouseLabel("Ghi chú"), 2, 1);
            txtKhoGhiChuNhap.Dock = DockStyle.Fill;
            nhapLayout.Controls.Add(txtKhoGhiChuNhap, 3, 1);

            var btnKhoRefresh = new Button
            {
                Text = "Làm mới",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };
            btnKhoRefresh.Click += async (_, _) => await LoadKhoAsync();
            nhapLayout.Controls.Add(btnKhoRefresh, 2, 2);

            btnKhoNhapNhanh.Text = "Tạo phiếu nhập";
            btnKhoNhapNhanh.AutoSize = true;
            btnKhoNhapNhanh.Anchor = AnchorStyles.Left;
            btnKhoNhapNhanh.Click += async (_, _) => await CreateQuickPurchaseReceiptAsync();
            nhapLayout.Controls.Add(btnKhoNhapNhanh, 3, 2);

            var grpXuatNhanh = new GroupBox
            {
                Text = "Xuất kho nhanh",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Padding = new Padding(12, 28, 12, 10)
            };
            movementEditors.Controls.Add(grpXuatNhanh, 1, 0);

            var xuatLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 4,
                Padding = new Padding(0)
            };
            xuatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            xuatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            xuatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            xuatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            xuatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            xuatLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            xuatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            xuatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            xuatLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            xuatLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            grpXuatNhanh.Controls.Add(xuatLayout);

            xuatLayout.Controls.Add(CreateWarehouseLabel("Mã NL"), 0, 0);
            txtKhoMaNguyenLieuXuat.Dock = DockStyle.Fill;
            xuatLayout.Controls.Add(txtKhoMaNguyenLieuXuat, 1, 0);
            xuatLayout.Controls.Add(CreateWarehouseLabel("Số lượng"), 2, 0);
            nudKhoSoLuongXuat.Dock = DockStyle.Fill;
            nudKhoSoLuongXuat.DecimalPlaces = 2;
            nudKhoSoLuongXuat.Minimum = 1;
            nudKhoSoLuongXuat.Maximum = 999999;
            nudKhoSoLuongXuat.Value = 1;
            ConfigureNonNegativeNumericInput(nudKhoSoLuongXuat);
            xuatLayout.Controls.Add(nudKhoSoLuongXuat, 3, 0);
            xuatLayout.Controls.Add(CreateWarehouseLabel("Loại"), 4, 0);
            cmbKhoLoaiXuat.Dock = DockStyle.Fill;
            cmbKhoLoaiXuat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKhoLoaiXuat.Items.Add("CheBien");
            cmbKhoLoaiXuat.Items.Add("ThuCong");
            cmbKhoLoaiXuat.SelectedIndex = 0;
            xuatLayout.Controls.Add(cmbKhoLoaiXuat, 5, 0);

            xuatLayout.Controls.Add(CreateWarehouseLabel("Mã ĐH"), 0, 1);
            nudKhoMaChiTietDonHang.Dock = DockStyle.Fill;
            nudKhoMaChiTietDonHang.Minimum = 0;
            nudKhoMaChiTietDonHang.Maximum = 999999;
            nudKhoMaChiTietDonHang.Value = 0;
            ConfigureNonNegativeNumericInput(nudKhoMaChiTietDonHang);
            xuatLayout.Controls.Add(nudKhoMaChiTietDonHang, 1, 1);
            xuatLayout.Controls.Add(CreateWarehouseLabel("Mã NV"), 2, 1);
            nudKhoMaNhanVienXuat.Dock = DockStyle.Fill;
            nudKhoMaNhanVienXuat.Minimum = 0;
            nudKhoMaNhanVienXuat.Maximum = 999999;
            nudKhoMaNhanVienXuat.Value = 0;
            xuatLayout.Controls.Add(nudKhoMaNhanVienXuat, 3, 1);
            xuatLayout.Controls.Add(CreateWarehouseLabel("Lý do"), 4, 1);
            txtKhoLyDoXuat.Dock = DockStyle.Fill;
            xuatLayout.Controls.Add(txtKhoLyDoXuat, 5, 1);

            xuatLayout.Controls.Add(CreateWarehouseLabel("Ghi chú"), 0, 2);
            txtKhoGhiChuXuat.Dock = DockStyle.Fill;
            xuatLayout.Controls.Add(txtKhoGhiChuXuat, 1, 2);
            xuatLayout.SetColumnSpan(txtKhoGhiChuXuat, 3);

            btnKhoXuatNhanh.Text = "Tạo phiếu xuất";
            btnKhoXuatNhanh.AutoSize = true;
            btnKhoXuatNhanh.Anchor = AnchorStyles.Left;
            btnKhoXuatNhanh.Click += async (_, _) => await CreateQuickIssueReceiptAsync();
            xuatLayout.Controls.Add(btnKhoXuatNhanh, 4, 2);
            xuatLayout.SetColumnSpan(btnKhoXuatNhanh, 2);

            var lblPhieuKho = new Label
            {
                Text = "Phiếu nhập/xuất kho gần nhất",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(0, 4, 0, 0)
            };
            movementRoot.Controls.Add(lblPhieuKho, 0, 1);

            dgvKhoPhieu.Dock = DockStyle.Fill;
            dgvKhoPhieu.Margin = new Padding(0, 0, 0, 8);
            dgvKhoPhieu.ReadOnly = true;
            dgvKhoPhieu.AutoGenerateColumns = false;
            dgvKhoPhieu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaPhieu", HeaderText = "Mã phiếu", Width = 90 });
            dgvKhoPhieu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Loai", HeaderText = "Loại", Width = 120 });
            dgvKhoPhieu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 130 });
            dgvKhoPhieu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGian", HeaderText = "Thời gian", Width = 180, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
            dgvKhoPhieu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GhiChu", HeaderText = "Ghi chú", Width = 320 });
            movementRoot.Controls.Add(dgvKhoPhieu, 0, 2);

            var receiptActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(0, 4, 0, 4)
            };

            btnKhoXacNhanNhap.Text = "Xác nhận nhập";
            btnKhoXacNhanNhap.AutoSize = true;
            btnKhoXacNhanNhap.Click += async (_, _) => await UpdateSelectedWarehouseReceiptAsync(isPurchase: true, confirmed: true);
            receiptActions.Controls.Add(btnKhoXacNhanNhap);

            btnKhoHuyNhap.Text = "Hủy nhập";
            btnKhoHuyNhap.AutoSize = true;
            btnKhoHuyNhap.Click += async (_, _) => await UpdateSelectedWarehouseReceiptAsync(isPurchase: true, confirmed: false);
            receiptActions.Controls.Add(btnKhoHuyNhap);

            btnKhoXacNhanXuat.Text = "Xác nhận xuất";
            btnKhoXacNhanXuat.AutoSize = true;
            btnKhoXacNhanXuat.Click += async (_, _) => await UpdateSelectedWarehouseReceiptAsync(isPurchase: false, confirmed: true);
            receiptActions.Controls.Add(btnKhoXacNhanXuat);

            btnKhoHuyXuat.Text = "Hủy xuất";
            btnKhoHuyXuat.AutoSize = true;
            btnKhoHuyXuat.Click += async (_, _) => await UpdateSelectedWarehouseReceiptAsync(isPurchase: false, confirmed: false);
            receiptActions.Controls.Add(btnKhoHuyXuat);
            movementRoot.Controls.Add(receiptActions, 0, 3);

            page.Controls.Add(panel);
            tabQuanLy.Controls.Add(page);
        }

        private void InitializeAccountTab()
        {
            if (!ApiSession.IsManager)
            {
                return;
            }

            var page = new TabPage("Tài khoản nhân viên") { Padding = new Padding(12) };
            var panel = new Panel { Dock = DockStyle.Fill };
            var editor = new GroupBox
            {
                Text = "Tạo tài khoản nhân viên",
                Dock = DockStyle.Top,
                Height = 142,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            AddAccountField(editor, "Tên đăng nhập", txtTaiKhoanUsername, 12, 28, 120);
            AddAccountField(editor, "Mật khẩu", txtTaiKhoanPassword, 270, 28, 120);
            txtTaiKhoanPassword.UseSystemPasswordChar = true;
            AddAccountField(editor, "Họ tên", txtTaiKhoanHoTen, 520, 28, 130);
            AddAccountField(editor, "Số điện thoại", txtTaiKhoanSoDienThoai, 760, 28, 120);
            editor.Controls.Add(new Label
            {
                Text = "Ngày sinh",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(12, 68),
                Size = new Size(72, 30)
            });
            dtpTaiKhoanNgaySinh.Location = new Point(90, 68);
            dtpTaiKhoanNgaySinh.Size = new Size(150, 26);
            dtpTaiKhoanNgaySinh.Format = DateTimePickerFormat.Short;
            dtpTaiKhoanNgaySinh.ShowCheckBox = true;
            editor.Controls.Add(dtpTaiKhoanNgaySinh);
            var lblTaiKhoanVaiTro = new Label
            {
                Text = "Vai trò",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(270, 68),
                Size = new Size(55, 30)
            };
            editor.Controls.Add(lblTaiKhoanVaiTro);
            cmbTaiKhoanVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTaiKhoanVaiTro.Location = new Point(330, 68);
            cmbTaiKhoanVaiTro.Size = new Size(120, 30);
            cmbTaiKhoanVaiTro.Items.Clear();
            cmbTaiKhoanVaiTro.Items.AddRange(["NhanVien", "QuanLy", "Admin"]);
            cmbTaiKhoanVaiTro.SelectedIndex = 0;
            editor.Controls.Add(cmbTaiKhoanVaiTro);
            btnTaiKhoanThem.Text = "Tạo tài khoản";
            btnTaiKhoanThem.Size = new Size(140, 32);
            btnTaiKhoanThem.Location = new Point(470, 66);
            btnTaiKhoanThem.Click += async (_, _) => await CreateEmployeeAccountAsync();
            editor.Controls.Add(btnTaiKhoanThem);
            btnTaiKhoanCapNhat.Text = "Lưu chỉnh sửa";
            btnTaiKhoanCapNhat.Size = new Size(130, 32);
            btnTaiKhoanCapNhat.Location = new Point(620, 66);
            btnTaiKhoanCapNhat.Enabled = false;
            btnTaiKhoanCapNhat.Click += async (_, _) => await UpdateSelectedEmployeeProfileAsync();
            editor.Controls.Add(btnTaiKhoanCapNhat);
            btnTaiKhoanDatLaiMatKhau.Text = "Đặt lại mật khẩu";
            btnTaiKhoanDatLaiMatKhau.Size = new Size(150, 32);
            btnTaiKhoanDatLaiMatKhau.Location = new Point(760, 66);
            btnTaiKhoanDatLaiMatKhau.Enabled = false;
            btnTaiKhoanDatLaiMatKhau.Click += async (_, _) => await ResetSelectedEmployeePasswordAsync();
            editor.Controls.Add(btnTaiKhoanDatLaiMatKhau);
            btnTaiKhoanDoiTrangThai.Text = "Bật/tắt tài khoản";
            btnTaiKhoanDoiTrangThai.Size = new Size(145, 32);
            btnTaiKhoanDoiTrangThai.Location = new Point(12, 104);
            btnTaiKhoanDoiTrangThai.Enabled = false;
            btnTaiKhoanDoiTrangThai.Click += async (_, _) => await ToggleSelectedEmployeeStatusAsync();
            editor.Controls.Add(btnTaiKhoanDoiTrangThai);
            btnTaiKhoanLamMoi.Text = "Làm mới";
            btnTaiKhoanLamMoi.Size = new Size(100, 32);
            btnTaiKhoanLamMoi.Location = new Point(165, 104);
            btnTaiKhoanLamMoi.Click += (_, _) => ResetEmployeeAccountEditor();
            editor.Controls.Add(btnTaiKhoanLamMoi);
            editor.Controls.Add(new Label
            {
                Text = "Chọn vai trò phù hợp với quyền hạn của tài khoản.",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(630, 68),
                Size = new Size(300, 30)
            });
            panel.Controls.Add(editor);

            dgvTaiKhoanNhanVien.Dock = DockStyle.Fill;
            dgvTaiKhoanNhanVien.ReadOnly = true;
            dgvTaiKhoanNhanVien.AutoGenerateColumns = false;
            dgvTaiKhoanNhanVien.AllowUserToAddRows = false;
            dgvTaiKhoanNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoanNhanVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(EmployeeAccountResponse.EmployeeId), HeaderText = "Mã NV", FillWeight = 55, MinimumWidth = 65 });
            dgvTaiKhoanNhanVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(EmployeeAccountResponse.UserName), HeaderText = "Tài khoản", FillWeight = 100, MinimumWidth = 110 });
            dgvTaiKhoanNhanVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(EmployeeAccountResponse.FullName), HeaderText = "Họ tên", FillWeight = 135, MinimumWidth = 130 });
            dgvTaiKhoanNhanVien.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(EmployeeAccountResponse.RoleName), HeaderText = "Vai trò", FillWeight = 90, MinimumWidth = 100 });
            dgvTaiKhoanNhanVien.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(EmployeeAccountResponse.IsActive), HeaderText = "Hoạt động", FillWeight = 80, MinimumWidth = 90 });
            dgvTaiKhoanNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoanNhanVien.MultiSelect = false;
            dgvTaiKhoanNhanVien.SelectionChanged += dgvTaiKhoanNhanVien_SelectionChanged;
            panel.Controls.Add(dgvTaiKhoanNhanVien);
            dgvTaiKhoanNhanVien.BringToFront();
            page.Controls.Add(panel);
            tabQuanLy.Controls.Add(page);
        }

        private static void AddAccountField(Control parent, string labelText, TextBox textBox, int x, int y, int width)
        {
            using var labelFont = new Font("Segoe UI", 10F);
            var labelWidth = TextRenderer.MeasureText(labelText, labelFont).Width;
            parent.Controls.Add(new Label
            {
                Text = labelText,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(x, y),
                Size = new Size(labelWidth, 30)
            });
            textBox.Location = new Point(x + labelWidth + 8, y);
            textBox.Size = new Size(width, 30);
            parent.Controls.Add(textBox);
        }

        private static Label CreateWarehouseLabel(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 8, 0)
        };

        private static void ConfigureNonNegativeNumericInput(NumericUpDown numericInput)
        {
            var editor = numericInput.Controls.OfType<TextBox>().FirstOrDefault();
            if (editor is null)
            {
                return;
            }

            void RefreshCompactText()
            {
                editor.Text = numericInput.Value.ToString("0.###");
            }

            editor.KeyPress += (_, eventArgs) =>
            {
                if (eventArgs.KeyChar == '-')
                {
                    eventArgs.Handled = true;
                }
            };
            numericInput.ValueChanged += (_, _) => RefreshCompactText();
            RefreshCompactText();
        }

        private async Task LoadEmployeeAccountsAsync()
        {
            try
            {
                dgvTaiKhoanNhanVien.DataSource = await _accountApiService.GetEmployeesAsync();
                dgvTaiKhoanNhanVien.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể tải tài khoản nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CreateEmployeeAccountAsync()
        {
            if (string.IsNullOrWhiteSpace(txtTaiKhoanUsername.Text) ||
                string.IsNullOrWhiteSpace(txtTaiKhoanPassword.Text) ||
                string.IsNullOrWhiteSpace(txtTaiKhoanHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập, mật khẩu và họ tên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _accountApiService.CreateEmployeeAsync(new CreateEmployeeAccountRequest
                {
                    UserName = txtTaiKhoanUsername.Text.Trim(),
                    Password = txtTaiKhoanPassword.Text,
                    FullName = txtTaiKhoanHoTen.Text.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(txtTaiKhoanSoDienThoai.Text) ? null : txtTaiKhoanSoDienThoai.Text.Trim(),
                    BirthDate = dtpTaiKhoanNgaySinh.Checked ? DateOnly.FromDateTime(dtpTaiKhoanNgaySinh.Value) : null,
                    RoleName = cmbTaiKhoanVaiTro.SelectedItem?.ToString() ?? "NhanVien"
                });

                txtTaiKhoanUsername.Clear();
                txtTaiKhoanPassword.Clear();
                txtTaiKhoanHoTen.Clear();
                txtTaiKhoanSoDienThoai.Clear();
                dtpTaiKhoanNgaySinh.Checked = false;
                cmbTaiKhoanVaiTro.SelectedIndex = 0;
                await LoadEmployeeAccountsAsync();
                MessageBox.Show("Đã tạo tài khoản nhân viên và liên kết hồ sơ nhân viên.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Không thể tạo tài khoản nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializePaymentTab()
        {
            var page = new TabPage("Thanh toán");
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 1,
                RowCount = 3
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            var lblTitle = new Label
            {
                Text = "Tình trạng hóa đơn và trạng thái thanh toán",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lblTitle, 0, 0);

            dgvThanhToan.Dock = DockStyle.Fill;
            dgvThanhToan.ReadOnly = true;
            dgvThanhToan.AutoGenerateColumns = false;
            dgvThanhToan.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaDonHang", DataPropertyName = "MaDonHang", HeaderText = "Mã đơn", Width = 80 });
            dgvThanhToan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBan", HeaderText = "Mã bàn", Width = 80 });
            dgvThanhToan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenBan", HeaderText = "Tên bàn", Width = 150 });
            dgvThanhToan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThaiDon", HeaderText = "Trạng thái đơn", Width = 160 });
            dgvThanhToan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoMon", HeaderText = "Số món", Width = 80 });
            dgvThanhToan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TongTien", HeaderText = "Tổng tiền", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvThanhToan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HoaDon", HeaderText = "Hóa đơn", Width = 130 });
            panel.Controls.Add(dgvThanhToan, 0, 1);

            var btnReload = new Button
            {
                Text = "Tải lại",
                Size = new Size(120, 32),
                Dock = DockStyle.Fill,
                Anchor = AnchorStyles.Left
            };
            btnReload.Click += async (_, _) => await LoadPaymentAsync();
            panel.Controls.Add(btnReload, 0, 2);

            page.Controls.Add(panel);
            tabQuanLy.Controls.Add(page);
        }

        private async Task CreateQuickPurchaseReceiptAsync()
        {
            if (!int.TryParse(txtKhoMaNguyenLieuNhap.Text.Trim(), out var materialId) || materialId <= 0)
            {
                MessageBox.Show("Vui lòng nhập mã nguyên liệu hợp lệ.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudKhoDonGiaNhap.Value < 0)
            {
                MessageBox.Show("Đơn giá nhập không hợp lệ.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var request = new CreatePhieuNhapRequest
                {
                    ChiTiet = new[]
                    {
                        new NguyenLieuItemRequest(materialId, nudKhoSoLuongNhap.Value, nudKhoDonGiaNhap.Value)
                    },
                    GhiChu = string.IsNullOrWhiteSpace(txtKhoGhiChuNhap.Text)
                        ? null
                        : txtKhoGhiChuNhap.Text.Trim()
                };

                await _khoApiService.CreatePurchaseReceiptAsync(request);
                await LoadKhoAsync();
                MessageBox.Show("Đã tạo phiếu nhập kho thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể tạo phiếu nhập kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CreateQuickIssueReceiptAsync()
        {
            if (!int.TryParse(txtKhoMaNguyenLieuXuat.Text.Trim(), out var materialId) || materialId <= 0)
            {
                MessageBox.Show("Vui lòng nhập mã nguyên liệu hợp lệ.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var type = cmbKhoLoaiXuat.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(type) || type is not ("CheBien" or "ThuCong"))
            {
                MessageBox.Show("Vui lòng chọn loại xuất kho hợp lệ.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (type == "CheBien" && nudKhoMaChiTietDonHang.Value <= 0)
            {
                MessageBox.Show("Xuất chế biến phải điền mã chi tiết đơn hàng.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (type == "ThuCong" && nudKhoMaNhanVienXuat.Value <= 0)
            {
                MessageBox.Show("Xuất thủ công phải điền mã nhân viên thực hiện.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var request = new CreatePhieuXuatRequest
                {
                    LoaiXuat = type,
                    ChiTiet = new[]
                    {
                        new NguyenLieuItemRequest(materialId, nudKhoSoLuongXuat.Value, 0m)
                    },
                    MaChiTietDonHang = type == "CheBien" ? (int)nudKhoMaChiTietDonHang.Value : null,
                    MaNhanVien = type == "ThuCong" ? (int)nudKhoMaNhanVienXuat.Value : null,
                    LyDo = string.IsNullOrWhiteSpace(txtKhoLyDoXuat.Text)
                        ? null
                        : txtKhoLyDoXuat.Text.Trim(),
                    GhiChu = string.IsNullOrWhiteSpace(txtKhoGhiChuXuat.Text)
                        ? null
                        : txtKhoGhiChuXuat.Text.Trim()
                };

                await _khoApiService.CreateIssueReceiptAsync(request);
                await LoadKhoAsync();
                MessageBox.Show("Đã tạo phiếu xuất kho thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể tạo phiếu xuất kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateSelectedWarehouseReceiptAsync(bool isPurchase, bool confirmed)
        {
            if (dgvKhoPhieu.CurrentRow is null || dgvKhoPhieu.CurrentRow.DataBoundItem is null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu kho để cập nhật.", "Chưa chọn phiếu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = dgvKhoPhieu.CurrentRow.DataBoundItem;
            var id = (int)item.GetType().GetProperty("MaPhieu")!.GetValue(item)!;
            var receiptType = item.GetType().GetProperty("Loai")?.GetValue(item)?.ToString();
            var expectedType = isPurchase ? "Nhập kho" : "Xuất kho";
            if (!string.Equals(receiptType, expectedType, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    $"Bạn đang chọn {receiptType ?? "phiếu không xác định"}. Hãy chọn phiếu {expectedType} để thực hiện thao tác này.",
                    "Sai loại phiếu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var status = confirmed ? "XacNhan" : "Huy";

            try
            {
                if (isPurchase)
                {
                    await _khoApiService.UpdatePurchaseReceiptStatusAsync(id, status);
                }
                else
                {
                    await _khoApiService.UpdateIssueReceiptStatusAsync(id, status);
                }

                await LoadKhoAsync();
                MessageBox.Show("Đã cập nhật trạng thái phiếu kho.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật phiếu kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateSelectedOrderDeliveryStatusAsync()
        {
            if (dgvThanhToan.CurrentRow is null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần cập nhật trạng thái giao.", "Chưa chọn đơn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var orderId = Convert.ToInt32(dgvThanhToan.CurrentRow.Cells["MaDonHang"].Value);
            var status = cmbTrangThaiGiao.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("Vui lòng chọn trạng thái giao hàng.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _thanhToanApiService.UpdateDeliveryStatusAsync(orderId, status);
                await LoadPaymentAsync();
                MessageBox.Show($"Đã cập nhật trạng thái giao hàng thành {status}.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể cập nhật giao hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeMonAnTab()
        {
            var editor = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 178,
                ColumnCount = 8,
                RowCount = 4,
                Padding = new Padding(8),
                AutoSize = false
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            for (var row = 0; row < 4; row++)
            {
                editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            }

            static Label FoodLabel(string text) => new()
            {
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(4, 8, 6, 4)
            };

            txtMaMon.ReadOnly = true;
            txtMaMon.Dock = DockStyle.Fill;
            txtTenMon.MaxLength = 150;
            txtTenMon.Dock = DockStyle.Fill;
            nudDonGiaMon.DecimalPlaces = 2;
            nudDonGiaMon.Minimum = 0.01m;
            nudDonGiaMon.Maximum = 999999999m;
            nudDonGiaMon.Dock = DockStyle.Fill;
            cmbDanhMucMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDanhMucMon.Dock = DockStyle.Fill;
            editor.Controls.Add(FoodLabel("Mã món"), 0, 0);
            editor.Controls.Add(txtMaMon, 1, 0);
            editor.Controls.Add(FoodLabel("Tên món"), 2, 0);
            editor.Controls.Add(txtTenMon, 3, 0);
            editor.Controls.Add(FoodLabel("Đơn giá"), 4, 0);
            editor.Controls.Add(nudDonGiaMon, 5, 0);
            editor.Controls.Add(FoodLabel("Danh mục"), 6, 0);
            editor.Controls.Add(cmbDanhMucMon, 7, 0);

            txtMoTaMon.MaxLength = 500;
            txtMoTaMon.Dock = DockStyle.Fill;
            txtHinhAnhMon.MaxLength = 500;
            txtHinhAnhMon.Dock = DockStyle.Fill;
            editor.Controls.Add(FoodLabel("Mô tả"), 0, 1);
            editor.Controls.Add(txtMoTaMon, 1, 1);
            editor.SetColumnSpan(txtMoTaMon, 3);
            editor.Controls.Add(FoodLabel("Hình ảnh (URL)"), 4, 1);
            editor.Controls.Add(txtHinhAnhMon, 5, 1);
            editor.SetColumnSpan(txtHinhAnhMon, 3);

            chkMonDangBan.Text = "Đang bán";
            chkMonDangBan.AutoSize = true;
            chkMonDangBan.Checked = true;
            editor.Controls.Add(chkMonDangBan, 1, 2);
            editor.SetColumnSpan(chkMonDangBan, 2);

            var actionPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoSize = false,
                Margin = new Padding(0)
            };
            ConfigureFoodButton(btnThemMon, "Thêm món", 0);
            ConfigureFoodButton(btnSuaMon, "Cập nhật món", 0);
            ConfigureFoodButton(btnXoaMon, "Ngừng bán", 0);
            ConfigureFoodButton(btnLamMoiMon, "Làm mới", 0);
            actionPanel.Controls.AddRange([btnThemMon, btnSuaMon, btnXoaMon, btnLamMoiMon]);
            editor.Controls.Add(actionPanel, 3, 2);
            editor.SetColumnSpan(actionPanel, 5);

            txtTenDanhMuc.MaxLength = 100;
            txtTenDanhMuc.Dock = DockStyle.Fill;
            txtMoTaDanhMuc.MaxLength = 500;
            txtMoTaDanhMuc.Dock = DockStyle.Fill;
            btnThemDanhMuc.Text = "Thêm danh mục";
            btnThemDanhMuc.AutoSize = true;
            editor.Controls.Add(FoodLabel("Danh mục mới"), 0, 3);
            editor.Controls.Add(txtTenDanhMuc, 1, 3);
            editor.SetColumnSpan(txtTenDanhMuc, 2);
            editor.Controls.Add(FoodLabel("Mô tả danh mục"), 3, 3);
            editor.Controls.Add(txtMoTaDanhMuc, 4, 3);
            editor.SetColumnSpan(txtMoTaDanhMuc, 2);
            editor.Controls.Add(btnThemDanhMuc, 6, 3);
            editor.SetColumnSpan(btnThemDanhMuc, 2);

            btnThemDanhMuc.Click += async (_, _) => await btnThemDanhMuc_Click();
            btnThemDanhMuc.Enabled = ApiSession.IsManager;
            btnThemMon.Click += btnThemMon_Click;
            btnSuaMon.Click += btnSuaMon_Click;
            btnXoaMon.Click += btnXoaMon_Click;
            btnLamMoiMon.Click += (_, _) => ResetMonAnForm();

            dgvMonAn.Dock = DockStyle.Fill;
            dgvMonAn.Margin = new Padding(12, 6, 12, 12);
            dgvMonAn.AutoGenerateColumns = false;
            dgvMonAn.Columns.Clear();
            dgvMonAn.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MonAnDto.MaMon),
                HeaderText = "Mã món",
                Width = 75
            });
            dgvMonAn.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MonAnDto.TenMon),
                HeaderText = "Tên món",
                Width = 210
            });
            dgvMonAn.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MonAnDto.TenDanhMuc),
                HeaderText = "Danh mục",
                Width = 150
            });
            dgvMonAn.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MonAnDto.DonGia),
                HeaderText = "Đơn giá",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0"
                }
            });
            dgvMonAn.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = nameof(MonAnDto.TrangThai),
                HeaderText = "Đang bán",
                Width = 100
            });
            dgvMonAn.SelectionChanged += dgvMonAn_SelectionChanged;
            tabMonAn.Controls.Add(editor);
            dgvMonAn.BringToFront();

            btnSuaMon.Enabled = ApiSession.IsManager;
            btnXoaMon.Enabled = ApiSession.IsManager;
            btnThemMon.Enabled = ApiSession.IsManager;
        }

        private async Task btnThemDanhMuc_Click()
        {
            var name = txtTenDanhMuc.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên danh mục.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await _monAnApiService.CreateCategoryAsync(new CreateFoodCategoryRequest
                {
                    TenDanhMuc = name,
                    MoTa = string.IsNullOrWhiteSpace(txtMoTaDanhMuc.Text)
                        ? null
                        : txtMoTaDanhMuc.Text.Trim()
                });

                txtTenDanhMuc.Clear();
                txtMoTaDanhMuc.Clear();
                await LoadMonAnAsync();
                MessageBox.Show(
                    "Đã thêm danh mục.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    exception.Message,
                    "Không thể thêm danh mục",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void AddFoodLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(x, y + 4),
                Text = text
            });
        }

        private static void ConfigureFoodButton(Button button, string text, int x)
        {
            button.Location = new Point(x, 76);
            button.Size = new Size(110, 32);
            button.Text = text;
        }

        private void dgvMonAn_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMonAn.CurrentRow?.DataBoundItem is not MonAnDto food)
            {
                ResetMonAnForm();
                return;
            }

            txtMaMon.Text = food.MaMon.ToString();
            txtTenMon.Text = food.TenMon;
            txtMoTaMon.Text = food.MoTa ?? string.Empty;
            txtHinhAnhMon.Text = food.HinhAnh ?? string.Empty;
            nudDonGiaMon.Value = Math.Clamp(food.DonGia, nudDonGiaMon.Minimum, nudDonGiaMon.Maximum);
            cmbDanhMucMon.SelectedValue = food.MaDanhMuc;
            chkMonDangBan.Checked = food.TrangThai;
            btnSuaMon.Enabled = ApiSession.IsManager;
            btnXoaMon.Enabled = ApiSession.IsManager && food.TrangThai;
        }

        private void ResetMonAnForm()
        {
            txtMaMon.Clear();
            txtTenMon.Clear();
            txtMoTaMon.Clear();
            txtHinhAnhMon.Clear();
            nudDonGiaMon.Value = nudDonGiaMon.Minimum;
            chkMonDangBan.Checked = true;
            if (cmbDanhMucMon.Items.Count > 0)
            {
                cmbDanhMucMon.SelectedIndex = 0;
            }

            btnThemMon.Enabled = ApiSession.IsManager;
            btnSuaMon.Enabled = false;
            btnXoaMon.Enabled = false;
        }

        private bool ValidateMonAnInput()
        {
            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập tên món.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return false;
            }

            if (cmbDanhMucMon.SelectedValue is not int)
            {
                MessageBox.Show("Vui lòng chọn danh mục món ăn.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private CreateFoodRequest BuildCreateFoodRequest() =>
            new()
            {
                TenMon = txtTenMon.Text.Trim(),
                MoTa = txtMoTaMon.Text.Trim(),
                DonGia = nudDonGiaMon.Value,
                HinhAnh = txtHinhAnhMon.Text.Trim(),
                MaDanhMuc = (int)cmbDanhMucMon.SelectedValue!,
                TrangThai = chkMonDangBan.Checked
            };

        private UpdateFoodRequest BuildUpdateFoodRequest() =>
            new()
            {
                TenMon = txtTenMon.Text.Trim(),
                MoTa = txtMoTaMon.Text.Trim(),
                DonGia = nudDonGiaMon.Value,
                HinhAnh = txtHinhAnhMon.Text.Trim(),
                MaDanhMuc = (int)cmbDanhMucMon.SelectedValue!,
                TrangThai = chkMonDangBan.Checked
            };

        private async void btnThemMon_Click(object? sender, EventArgs e)
        {
            if (!ValidateMonAnInput())
            {
                return;
            }

            try
            {
                await _monAnApiService.CreateAsync(BuildCreateFoodRequest());
                await LoadMonAnAsync();
                MessageBox.Show("Đã thêm món ăn.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                ShowMonAnError(exception);
            }
        }

        private async void btnSuaMon_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaMon.Text, out var id) || !ValidateMonAnInput())
            {
                return;
            }

            try
            {
                await _monAnApiService.UpdateAsync(id, BuildUpdateFoodRequest());
                await LoadMonAnAsync();
                MessageBox.Show("Đã cập nhật món ăn.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                ShowMonAnError(exception);
            }
        }

        private async void btnXoaMon_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaMon.Text, out var id))
            {
                MessageBox.Show("Vui lòng chọn món cần ngừng bán.", "Chưa chọn món",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                    "Món sẽ được ẩn khỏi thực đơn nhưng vẫn giữ trong lịch sử đơn. Tiếp tục?",
                    "Xác nhận ngừng bán",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _monAnApiService.DeleteAsync(id);
                await LoadMonAnAsync();
                MessageBox.Show("Đã ngừng bán món ăn.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                ShowMonAnError(exception);
            }
        }

        private static void ShowMonAnError(Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                "Không thể xử lý món ăn",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private async void btnTaiKhuVuc_Click(object sender, EventArgs e)
        {
            await LoadKhuVucAsync();
        }

        private async void btnThemKhuVuc_Click(object sender, EventArgs e)
        {
            if (!ValidateKhuVucInput())
            {
                    return;
            }

            try
            {
                    await _khuVucApiService.CreateAsync(new CreateKhuVucRequest
                    {
                        TenKhuVuc = txtTenKhuVuc.Text.Trim(),
                        MoTa = txtMoTaKhuVuc.Text.Trim()
                    });
                    await LoadKhuVucAsync();
                    MessageBox.Show("Đã thêm khu vực.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                    ShowKhuVucError(ex);
            }
        }

        private async void btnSuaKhuVuc_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKhuVuc.Text, out var id))
            {
                    MessageBox.Show("Vui lòng chọn khu vực cần sửa.", "Chưa chọn khu vực",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            if (!ValidateKhuVucInput())
            {
                    return;
            }

            try
            {
                    await _khuVucApiService.UpdateAsync(id, new UpdateKhuVucRequest
                    {
                        TenKhuVuc = txtTenKhuVuc.Text.Trim(),
                        MoTa = txtMoTaKhuVuc.Text.Trim()
                    });
                    await LoadKhuVucAsync();
                    MessageBox.Show("Đã cập nhật khu vực.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                    ShowKhuVucError(ex);
            }
        }

        private async void btnXoaKhuVuc_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaKhuVuc.Text, out var id))
            {
                    MessageBox.Show("Vui lòng chọn khu vực cần xóa.", "Chưa chọn khu vực",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            if (MessageBox.Show(
                        "Bạn có chắc muốn xóa khu vực đã chọn?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                    return;
            }

            try
            {
                    await _khuVucApiService.DeleteAsync(id);
                    await LoadKhuVucAsync();
                    MessageBox.Show("Đã xóa khu vực.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                    ShowKhuVucError(ex);
            }
        }

        private async Task LoadKhuVucAsync()
        {
            try
            {
                    var areas = await _khuVucApiService.GetAllAsync();
                    dgvKhuVuc.DataSource = areas;
                    dgvKhuVuc.ClearSelection();
                    ResetKhuVucForm();
                    LoadBanAnAreas(areas);
            }
            catch (Exception ex)
            {
                    ShowKhuVucError(ex);
            }
        }

        private void ConfigureKhuVucGrid()
        {
            dgvKhuVuc.AutoGenerateColumns = false;
            dgvKhuVuc.Columns.Add(new DataGridViewTextBoxColumn
            {
                    DataPropertyName = nameof(KhuVucDto.MaKhuVuc),
                    HeaderText = "Mã khu vực",
                    Name = "MaKhuVuc",
                    Width = 120
            });
            dgvKhuVuc.Columns.Add(new DataGridViewTextBoxColumn
            {
                    DataPropertyName = nameof(KhuVucDto.TenKhuVuc),
                    HeaderText = "Tên khu vực",
                    Name = "TenKhuVuc",
                    Width = 220
            });
            dgvKhuVuc.Columns.Add(new DataGridViewTextBoxColumn
            {
                    DataPropertyName = nameof(KhuVucDto.MoTa),
                    HeaderText = "Mô tả",
                    Name = "MoTa",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvKhuVuc.SelectionChanged += dgvKhuVuc_SelectionChanged;
        }

        private void dgvKhuVuc_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvKhuVuc.SelectedRows.Count == 0 ||
                dgvKhuVuc.CurrentRow?.DataBoundItem is not KhuVucDto khuVuc)
            {
                    ResetKhuVucForm();
                    return;
            }

            txtMaKhuVuc.Text = khuVuc.MaKhuVuc.ToString();
            txtTenKhuVuc.Text = khuVuc.TenKhuVuc;
            txtMoTaKhuVuc.Text = khuVuc.MoTa ?? string.Empty;
            btnSuaKhuVuc.Enabled = ApiSession.IsManager;
            btnXoaKhuVuc.Enabled = ApiSession.IsManager;
        }

        private void ResetKhuVucForm()
        {
            txtMaKhuVuc.Clear();
            txtTenKhuVuc.Clear();
            txtMoTaKhuVuc.Clear();
            btnSuaKhuVuc.Enabled = false;
            btnXoaKhuVuc.Enabled = false;
        }

        private bool ValidateKhuVucInput()
        {
            if (string.IsNullOrWhiteSpace(txtTenKhuVuc.Text))
            {
                    MessageBox.Show("Tên khu vực không được để trống.", "Dữ liệu chưa hợp lệ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKhuVuc.Focus();
                    return false;
            }

            if (txtTenKhuVuc.Text.Trim().Length > 100)
            {
                    MessageBox.Show("Tên khu vực không được vượt quá 100 ký tự.",
                        "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKhuVuc.Focus();
                    return false;
            }

            if (txtMoTaKhuVuc.Text.Trim().Length > 255)
            {
                    MessageBox.Show("Mô tả không được vượt quá 255 ký tự.",
                        "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMoTaKhuVuc.Focus();
                    return false;
            }

            return true;
        }

        private static void ShowKhuVucError(Exception exception)
        {
            MessageBox.Show(
                    "Không thể thực hiện thao tác với khu vực.\n" + exception.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
        }

        private void InitializeBanAnTab()
        {
            var tabBanAn = new TabPage("Bàn ăn")
            {
                Padding = new Padding(12),
                UseVisualStyleBackColor = true
            };
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(0)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 6, 0, 6),
                Margin = new Padding(0)
            };
            var editor = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 8,
                RowCount = 2,
                Padding = new Padding(0, 4, 0, 4),
                Margin = new Padding(0)
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

            var lblTimBan = new Label
            {
                AutoSize = true,
                Text = "Tìm mã/tên bàn",
                Margin = new Padding(8, 8, 6, 0),
                Anchor = AnchorStyles.Left
            };
            txtTimBan.Width = 160;
            txtTimBan.Margin = new Padding(0, 4, 6, 0);
            txtTimBan.KeyDown += txtTimBan_KeyDown;

            var btnTimBan = new Button
            {
                AutoSize = true,
                Text = "Tìm",
                Margin = new Padding(0, 3, 14, 0)
            };
            btnTimBan.Click += async (_, _) => await LoadBanAnAsync();

            var lblLocKhuVuc = new Label
            {
                AutoSize = true,
                Text = "Khu vực",
                Margin = new Padding(0, 8, 6, 0),
                Anchor = AnchorStyles.Left
            };
            cmbLocKhuVucBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocKhuVucBan.Width = 180;
            cmbLocKhuVucBan.Margin = new Padding(0, 4, 14, 0);
            cmbLocKhuVucBan.SelectedIndexChanged += cmbLocBan_SelectedIndexChanged;

            var lblLocTrangThai = new Label
            {
                AutoSize = true,
                Text = "Trạng thái",
                Margin = new Padding(0, 8, 6, 0),
                Anchor = AnchorStyles.Left
            };
            cmbLocTrangThaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocTrangThaiBan.Width = 150;
            cmbLocTrangThaiBan.Margin = new Padding(0, 4, 14, 0);
            cmbLocTrangThaiBan.Items.AddRange(
                ["Tất cả", "Đang hoạt động", "Ngừng hoạt động"]);
            cmbLocTrangThaiBan.SelectedIndex = 0;
            cmbLocTrangThaiBan.SelectedIndexChanged += cmbLocBan_SelectedIndexChanged;

            var btnTaiLaiBan = new Button
            {
                AutoSize = true,
                Text = "Tải lại",
                Margin = new Padding(0, 3, 0, 0)
            };
            btnTaiLaiBan.Click += async (_, _) => await LoadBanAnAsync();

            filters.Controls.AddRange(
            [
                lblTimBan, txtTimBan, btnTimBan,
                lblLocKhuVuc, cmbLocKhuVucBan,
                lblLocTrangThai, cmbLocTrangThaiBan,
                btnTaiLaiBan
            ]);

            var lblMaBan = CreateBanEditorLabel("Mã bàn");
            var lblTenBan = CreateBanEditorLabel("Tên bàn");
            var lblSoCho = CreateBanEditorLabel("Số chỗ");
            var lblKhuVuc = CreateBanEditorLabel("Khu vực *");
            txtMaBan.Dock = DockStyle.Fill;
            txtTenBan.Dock = DockStyle.Fill;
            txtSoCho.Dock = DockStyle.Fill;
            cmbKhuVucBan.Dock = DockStyle.Fill;
            cmbKhuVucBan.DropDownStyle = ComboBoxStyle.DropDownList;
            chkBanHoatDong.AutoSize = true;
            chkBanHoatDong.Checked = true;
            chkBanHoatDong.Text = "Đang hoạt động";
            if (!ApiSession.IsManager)
            {
                txtTenBan.ReadOnly = true;
                txtSoCho.ReadOnly = true;
                cmbKhuVucBan.Enabled = false;
            }

            editor.Controls.Add(lblMaBan, 0, 0);
            editor.Controls.Add(txtMaBan, 1, 0);
            editor.Controls.Add(lblTenBan, 2, 0);
            editor.Controls.Add(txtTenBan, 3, 0);
            editor.Controls.Add(lblSoCho, 4, 0);
            editor.Controls.Add(txtSoCho, 5, 0);
            editor.Controls.Add(lblKhuVuc, 6, 0);
            editor.Controls.Add(cmbKhuVucBan, 7, 0);

            btnThemBan.Text = "Thêm bàn";
            btnThemBan.Location = new Point(8, 82);
            btnThemBan.Size = new Size(105, 32);
            btnThemBan.Click += btnThemBan_Click;
            btnSuaBan.Text = "Cập nhật";
            btnSuaBan.Location = new Point(120, 82);
            btnSuaBan.Size = new Size(105, 32);
            btnSuaBan.Enabled = false;
            btnSuaBan.Click += btnSuaBan_Click;
            btnXoaBan.Text = "Xóa";
            btnXoaBan.Location = new Point(232, 82);
            btnXoaBan.Size = new Size(90, 32);
            btnXoaBan.Enabled = false;
            btnXoaBan.Click += btnXoaBan_Click;
            btnCapNhatTrangThaiBan.Text = "Cập nhật trạng thái";
            btnCapNhatTrangThaiBan.Location = new Point(330, 82);
            btnCapNhatTrangThaiBan.Size = new Size(160, 32);
            btnCapNhatTrangThaiBan.Enabled = false;
            btnCapNhatTrangThaiBan.Click += btnCapNhatTrangThaiBan_Click;
            var btnBanMoi = new Button
            {
                AutoSize = true,
                Text = "Làm mới"
            };
            btnBanMoi.Click += (_, _) => ResetBanAnForm();
            var btnXemChiTietBan = new Button
            {
                AutoSize = true,
                Text = "Xem chi tiết"
            };
            btnXemChiTietBan.Click += btnXemChiTietBan_Click;

            var editorActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true,
                Margin = new Padding(0, 4, 0, 0),
                Padding = new Padding(0)
            };
            editorActions.Controls.AddRange(
            [
                chkBanHoatDong, btnThemBan, btnSuaBan, btnXoaBan,
                btnCapNhatTrangThaiBan, btnBanMoi, btnXemChiTietBan
            ]);
            editor.Controls.Add(editorActions, 0, 1);
            editor.SetColumnSpan(editorActions, 8);

            dgvBanAn.Dock = DockStyle.Fill;
            dgvBanAn.AutoGenerateColumns = false;
            dgvBanAn.AllowUserToAddRows = false;
            dgvBanAn.MultiSelect = false;
            dgvBanAn.ReadOnly = true;
            dgvBanAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBanAn.RowHeadersWidth = 51;
            dgvBanAn.Columns.AddRange(
            [
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(BanAnDto.MaBan),
                    HeaderText = "Mã bàn",
                    Width = 90
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(BanAnDto.TenBan),
                    HeaderText = "Tên bàn",
                    Width = 180
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(BanAnDto.TenKhuVuc),
                    HeaderText = "Khu vực",
                    Width = 230
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(BanAnDto.SoCho),
                    HeaderText = "Số chỗ",
                    Width = 100
                },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = nameof(BanAnDto.TrangThaiHoatDong),
                    HeaderText = "Trạng thái",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                }
            ]);
            dgvBanAn.CellFormatting += dgvBanAn_CellFormatting;
            dgvBanAn.SelectionChanged += dgvBanAn_SelectionChanged;
            pnlDanhSachBanAn.Dock = DockStyle.Fill;
            pnlDanhSachBanAn.Controls.Add(dgvBanAn);
            lblBanAnKhongCoKetQua.Dock = DockStyle.Fill;
            lblBanAnKhongCoKetQua.Text = "Không tìm thấy bàn ăn phù hợp.";
            lblBanAnKhongCoKetQua.TextAlign = ContentAlignment.MiddleCenter;
            lblBanAnKhongCoKetQua.Visible = false;
            pnlDanhSachBanAn.Controls.Add(lblBanAnKhongCoKetQua);
            lblBanAnKhongCoKetQua.BringToFront();

            layout.Controls.Add(filters, 0, 0);
            layout.Controls.Add(editor, 0, 1);
            layout.Controls.Add(pnlDanhSachBanAn, 0, 2);
            tabBanAn.Controls.Add(layout);
            tabQuanLy.Controls.Add(tabBanAn);
        }

        private static Label CreateBanEditorLabel(string text) => new()
        {
            AutoSize = true,
            Text = text,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(6, 0, 6, 0)
        };

        private static void AddEditorField(
            Control parent,
            string label,
            TextBox textBox,
            int x,
            int width,
            bool readOnly)
        {
            parent.Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(x, 10),
                Text = label
            });
            textBox.Location = new Point(x, 37);
            textBox.Size = new Size(width, 27);
            textBox.ReadOnly = readOnly;
            parent.Controls.Add(textBox);
        }

        private async Task LoadBanAnAsync()
        {
            try
            {
                var areaFilter = cmbLocKhuVucBan.SelectedItem as AreaFilterOption;
                bool? activeFilter = cmbLocTrangThaiBan.SelectedIndex switch
                {
                    1 => true,
                    2 => false,
                    _ => null
                };
                var tables = await _banAnApiService.GetAllAsync(
                    areaFilter?.MaKhuVuc,
                    activeFilter,
                    txtTimBan.Text);

                _loadingBanAn = true;
                dgvBanAn.DataSource = tables;
                dgvBanAn.ClearSelection();
                lblBanAnKhongCoKetQua.Visible = tables.Count == 0;
                ResetBanAnForm();
            }
            catch (Exception ex)
            {
                ShowBanAnError(ex);
            }
            finally
            {
                _loadingBanAn = false;
            }
        }

        private void LoadBanAnAreas(IReadOnlyList<KhuVucDto> areas)
        {
            _loadingBanFilters = true;
            try
            {
                cmbKhuVucBan.DataSource = null;
                cmbKhuVucBan.DisplayMember = nameof(KhuVucDto.TenKhuVuc);
                cmbKhuVucBan.ValueMember = nameof(KhuVucDto.MaKhuVuc);
                cmbKhuVucBan.DataSource = areas;
                cmbKhuVucBan.SelectedIndex = -1;
                btnThemBan.Enabled = ApiSession.IsManager && areas.Count > 0;

                cmbLocKhuVucBan.Items.Clear();
                cmbLocKhuVucBan.Items.Add(new AreaFilterOption(null, "Tất cả khu vực"));
                foreach (var area in areas)
                {
                    cmbLocKhuVucBan.Items.Add(
                        new AreaFilterOption(area.MaKhuVuc, area.TenKhuVuc));
                }

                cmbLocKhuVucBan.DisplayMember = nameof(AreaFilterOption.TenKhuVuc);
                cmbLocKhuVucBan.SelectedIndex = 0;
            }
            finally
            {
                _loadingBanFilters = false;
            }

        }

        private async void btnThemBan_Click(object? sender, EventArgs e)
        {
            if (!TryReadBanAnForm(out var areaId, out var name, out var seats))
            {
                return;
            }

            try
            {
                await _banAnApiService.CreateAsync(new CreateBanAnRequest
                {
                    MaKhuVuc = areaId,
                    TenBan = name,
                    SoCho = seats
                });
                await LoadBanAnAsync();
                MessageBox.Show("Đã thêm bàn ăn.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowBanAnError(ex);
            }
        }

        private async void btnSuaBan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBan.Text, out var id))
            {
                MessageBox.Show("Vui lòng chọn bàn cần sửa.", "Chưa chọn bàn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadBanAnForm(out var areaId, out var name, out var seats))
            {
                return;
            }

            try
            {
                await _banAnApiService.UpdateAsync(id, new UpdateBanAnRequest
                {
                    MaKhuVuc = areaId,
                    TenBan = name,
                    SoCho = seats
                });
                await LoadBanAnAsync();
                MessageBox.Show("Đã cập nhật bàn ăn.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowBanAnError(ex);
            }
        }

        private async void btnCapNhatTrangThaiBan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBan.Text, out var id))
            {
                MessageBox.Show("Vui lòng chọn bàn cần cập nhật trạng thái.", "Chưa chọn bàn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var updatedTable = await _banAnApiService.UpdateStatusAsync(id, new UpdateBanAnStatusRequest
                {
                    TrangThaiHoatDong = chkBanHoatDong.Checked
                });
                await LoadBanAnAsync();
                MessageBox.Show(
                    $"Đã cập nhật trạng thái bàn: {(updatedTable.TrangThaiHoatDong ? "Đang hoạt động" : "Ngừng hoạt động")}.",
                    "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowBanAnError(ex);
            }
        }

        private async void btnXemChiTietBan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBan.Text, out var id))
            {
                MessageBox.Show("Vui lòng chọn bàn cần xem.", "Chưa chọn bàn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var banAn = await _banAnApiService.GetByIdAsync(id);
                MessageBox.Show(
                    $"Mã bàn: {banAn.MaBan}\n" +
                    $"Tên bàn: {banAn.TenBan}\n" +
                    $"Khu vực: {banAn.TenKhuVuc}\n" +
                    $"Số chỗ: {banAn.SoCho}\n" +
                    $"Trạng thái: {(banAn.TrangThaiHoatDong ? "Đang hoạt động" : "Ngừng hoạt động")}",
                    "Chi tiết bàn ăn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowBanAnError(ex);
            }
        }

        private async void btnXoaBan_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBan.Text, out var id))
            {
                MessageBox.Show("Vui lòng chọn bàn cần xóa.", "Chưa chọn bàn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                    "Bạn có chắc muốn xóa bàn đã chọn?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _banAnApiService.DeleteAsync(id);
                await LoadBanAnAsync();
                MessageBox.Show("Đã xóa bàn ăn.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowBanAnError(ex);
            }
        }

        private bool TryReadBanAnForm(out int areaId, out string name, out int seats)
        {
            areaId = 0;
            name = txtTenBan.Text.Trim();
            seats = 0;

            if (cmbKhuVucBan.SelectedValue is not int selectedAreaId ||
                selectedAreaId <= 0)
            {
                MessageBox.Show(
                    "Chưa có khu vực nào. Hãy thêm khu vực trước khi thêm bàn.",
                    "Chưa chọn khu vực",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Tên bàn không được để trống.", "Dữ liệu chưa hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return false;
            }

            if (name.Length > 40)
            {
                MessageBox.Show("Tên bàn không được vượt quá 40 ký tự.",
                    "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return false;
            }

            if (!int.TryParse(txtSoCho.Text, out seats) || seats <= 0)
            {
                MessageBox.Show("Số chỗ phải là số nguyên lớn hơn 0.",
                    "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoCho.Focus();
                return false;
            }

            areaId = selectedAreaId;
            return true;
        }

        private void dgvBanAn_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loadingBanAn)
            {
                return;
            }

            if (dgvBanAn.CurrentRow?.DataBoundItem is not BanAnDto banAn)
            {
                ResetBanAnForm();
                return;
            }

            txtMaBan.Text = banAn.MaBan.ToString();
            txtTenBan.Text = banAn.TenBan;
            txtSoCho.Text = banAn.SoCho.ToString();
            cmbKhuVucBan.SelectedValue = banAn.MaKhuVuc;
            chkBanHoatDong.Checked = banAn.TrangThaiHoatDong;
            btnThemBan.Enabled = ApiSession.IsManager && cmbKhuVucBan.Items.Count > 0;
            btnSuaBan.Enabled = ApiSession.IsManager;
            btnXoaBan.Enabled = ApiSession.IsManager;
            btnCapNhatTrangThaiBan.Enabled = true;
        }

        private void ResetBanAnForm()
        {
            txtMaBan.Clear();
            txtTenBan.Clear();
            txtSoCho.Text = "4";
            chkBanHoatDong.Checked = true;
            cmbKhuVucBan.SelectedIndex = -1;

            btnThemBan.Enabled = ApiSession.IsManager && cmbKhuVucBan.Items.Count > 0;
            btnSuaBan.Enabled = false;
            btnXoaBan.Enabled = false;
            btnCapNhatTrangThaiBan.Enabled = false;
        }

        private void dgvBanAn_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBanAn.Columns[e.ColumnIndex].DataPropertyName ==
                nameof(BanAnDto.TrangThaiHoatDong) && e.Value is bool isActive)
            {
                e.Value = isActive ? "Đang hoạt động" : "Ngừng hoạt động";
                e.FormattingApplied = true;
            }
        }

        private async void cmbLocBan_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_loadingBanFilters)
            {
                await LoadBanAnAsync();
            }
        }

        private async void txtTimBan_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadBanAnAsync();
            }
        }

        private static void ShowBanAnError(Exception exception)
        {
            MessageBox.Show(
                "Không thể thực hiện thao tác với bàn ăn.\n" + exception.Message,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private sealed record AreaFilterOption(int? MaKhuVuc, string TenKhuVuc)
        {
            public override string ToString() => TenKhuVuc;
        }
    }
}
