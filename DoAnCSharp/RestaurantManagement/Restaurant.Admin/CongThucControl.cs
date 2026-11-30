using Restaurant.Admin.Services;
using Restaurant.Application.DTOs;
using Restaurant.Admin.Controls;

namespace Restaurant.Admin;

// Giao diện quản lý công thức và định lượng nguyên liệu của món ăn.
public sealed class CongThucControl : UserControl
{
    private readonly MonAnApiService _monAnApiService = new();
    private readonly KhoApiService _khoApiService = new();
    private readonly CongThucApiService _congThucApiService = new();
    private readonly ComboBox _cmbMon = new();
    private readonly ComboBox _cmbNguyenLieu = new();
    private readonly CompactNumericUpDown _nudDinhLuong = new();
    private readonly DataGridView _grid = new();
    private readonly Button _btnThem = new();
    private readonly Button _btnSua = new();
    private readonly Button _btnXoa = new();
    private readonly Button _btnTaiLai = new();

    public CongThucControl()
    {
        Dock = DockStyle.Fill;
        BuildLayout();
        Load += async (_, _) => await LoadDataAsync();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(8)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var foodToolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(4, 4, 4, 0)
        };
        foodToolbar.Controls.Add(new Label { Text = "Món ăn:", AutoSize = true, Padding = new Padding(0, 8, 4, 0) });
        _cmbMon.Width = 280;
        _cmbMon.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbMon.SelectedIndexChanged += async (_, _) => await LoadRecipesAsync();
        foodToolbar.Controls.Add(_cmbMon);
        _btnTaiLai.Text = "Tải lại";
        _btnTaiLai.Click += async (_, _) => await LoadDataAsync();
        foodToolbar.Controls.Add(_btnTaiLai);
        root.Controls.Add(foodToolbar, 0, 0);

        var recipeToolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(4, 4, 4, 0)
        };
        recipeToolbar.Controls.Add(new Label { Text = "Nguyên liệu:", AutoSize = true, Padding = new Padding(0, 8, 4, 0) });
        _cmbNguyenLieu.Width = 240;
        _cmbNguyenLieu.DropDownStyle = ComboBoxStyle.DropDownList;
        recipeToolbar.Controls.Add(_cmbNguyenLieu);
        recipeToolbar.Controls.Add(new Label { Text = "Định lượng:", AutoSize = true, Padding = new Padding(12, 8, 4, 0) });
        _nudDinhLuong.DecimalPlaces = 3;
        _nudDinhLuong.Minimum = 0.001m;
        _nudDinhLuong.Maximum = 999999999m;
        _nudDinhLuong.Width = 120;
        ConfigureCompactNumericDisplay(_nudDinhLuong);
        recipeToolbar.Controls.Add(_nudDinhLuong);
        _btnThem.Text = "Thêm";
        _btnThem.Click += async (_, _) => await AddRecipeAsync();
        recipeToolbar.Controls.Add(_btnThem);
        _btnSua.Text = "Sửa";
        _btnSua.Click += async (_, _) => await UpdateRecipeAsync();
        recipeToolbar.Controls.Add(_btnSua);
        _btnXoa.Text = "Xóa";
        _btnXoa.Click += async (_, _) => await DeleteRecipeAsync();
        recipeToolbar.Controls.Add(_btnXoa);
        root.Controls.Add(recipeToolbar, 0, 1);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoGenerateColumns = true;
        _grid.SelectionChanged += (_, _) => SelectRecipe();
        root.Controls.Add(_grid, 0, 2);
        Controls.Add(root);
    }

    private async Task LoadDataAsync()
    {
        try
        {
            _cmbMon.DataSource = await _monAnApiService.GetAllAsync();
            _cmbMon.DisplayMember = nameof(MonAnDto.TenMon);
            _cmbMon.ValueMember = nameof(MonAnDto.MaMon);
            _cmbNguyenLieu.DataSource = await _khoApiService.GetIngredientsAsync();
            _cmbNguyenLieu.DisplayMember = nameof(NguyenLieuDto.TenNguyenLieu);
            _cmbNguyenLieu.ValueMember = nameof(NguyenLieuDto.MaNguyenLieu);
            await LoadRecipesAsync();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private async Task LoadRecipesAsync()
    {
        if (_cmbMon.SelectedValue is not int maMon)
        {
            _grid.DataSource = null;
            return;
        }

        try
        {
            _grid.DataSource = await _congThucApiService.GetByFoodAsync(maMon);
            ConfigureGrid();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private async Task AddRecipeAsync()
    {
        if (_cmbMon.SelectedValue is not int maMon ||
            _cmbNguyenLieu.SelectedValue is not int maNguyenLieu)
        {
            MessageBox.Show("Vui lòng chọn món và nguyên liệu.");
            return;
        }

        try
        {
            await _congThucApiService.CreateAsync(new CreateCongThucMonRequest
            {
                MaMon = maMon,
                MaNguyenLieu = maNguyenLieu,
                DinhLuong = _nudDinhLuong.Value
            });
            await LoadRecipesAsync();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private async Task UpdateRecipeAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not CongThucMonDto recipe)
        {
            MessageBox.Show("Vui lòng chọn công thức cần sửa.");
            return;
        }

        try
        {
            await _congThucApiService.UpdateAsync(
                recipe.MaMon,
                recipe.MaNguyenLieu,
                new UpdateCongThucMonRequest { DinhLuong = _nudDinhLuong.Value });
            await LoadRecipesAsync();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private async Task DeleteRecipeAsync()
    {
        if (_grid.CurrentRow?.DataBoundItem is not CongThucMonDto recipe)
        {
            MessageBox.Show("Vui lòng chọn công thức cần xóa.");
            return;
        }

        if (MessageBox.Show("Xóa nguyên liệu khỏi công thức này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            await _congThucApiService.DeleteAsync(recipe.MaMon, recipe.MaNguyenLieu);
            await LoadRecipesAsync();
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private void SelectRecipe()
    {
        if (_grid.CurrentRow?.DataBoundItem is CongThucMonDto recipe)
        {
            _cmbNguyenLieu.SelectedValue = recipe.MaNguyenLieu;
            _nudDinhLuong.Value = Math.Min(_nudDinhLuong.Maximum, recipe.DinhLuong);
        }
    }

    private void ConfigureGrid()
    {
        if (_grid.Columns[nameof(CongThucMonDto.MaMon)] is not null)
        {
            _grid.Columns[nameof(CongThucMonDto.MaMon)].HeaderText = "Mã món";
            _grid.Columns[nameof(CongThucMonDto.TenMon)].HeaderText = "Tên món";
            _grid.Columns[nameof(CongThucMonDto.MaNguyenLieu)].HeaderText = "Mã nguyên liệu";
            _grid.Columns[nameof(CongThucMonDto.TenNguyenLieu)].HeaderText = "Nguyên liệu";
            _grid.Columns[nameof(CongThucMonDto.DonViTinh)].HeaderText = "Đơn vị";
            _grid.Columns[nameof(CongThucMonDto.DinhLuong)].HeaderText = "Định lượng";
            _grid.Columns[nameof(CongThucMonDto.DinhLuong)].DefaultCellStyle.Format = "0.###";
        }
    }

    private static void ConfigureCompactNumericDisplay(NumericUpDown numericInput)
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

        numericInput.ValueChanged += (_, _) => RefreshCompactText();
        RefreshCompactText();
    }

    private void ShowError(Exception exception)
    {
        MessageBox.Show(this, exception.Message, "Không thể xử lý công thức", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
