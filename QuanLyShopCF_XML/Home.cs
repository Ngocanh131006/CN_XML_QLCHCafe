using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    public partial class Home : Form
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public bool IsLoggingOut { get; private set; }
        public bool IsAdmin { get; private set; }

        private Button _activeButton;
        private Button[] _navButtons;

        public Home()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            pictureBoxCafeLogo.Image = ThemeHelper.CreateCoffeeLogo(54);

            _navButtons = new[]
            {
                btnDashboard,
                banHang,
                btnCustomMix,
                button_quanLiHoaDon,
                buttonQuanLyThucUong,
                buttonQuanLyDanhMuc,
                buttonQuanLyNhanVien,
                buttonThongKe,
                btnSaoLuuDuLieu
            };

            foreach (Button btn in _navButtons)
            {
                btn.MouseEnter += NavButton_MouseEnter;
                btn.MouseLeave += NavButton_MouseLeave;
            }
        }

        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn && btn != _activeButton)
            {
                btn.BackColor = ThemeHelper.SidebarHover;
                btn.ForeColor = Color.White;
            }
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn && btn != _activeButton)
            {
                btn.BackColor = ThemeHelper.SidebarDark;
                btn.ForeColor = Color.FromArgb(222, 210, 198);
            }
        }

        private void SetActiveButton(Button active)
        {
            _activeButton = active;
            foreach (Button btn in _navButtons)
            {
                bool isCurrent = btn == active;
                btn.BackColor = isCurrent ? ThemeHelper.SidebarHover : ThemeHelper.SidebarDark;
                btn.ForeColor = isCurrent ? Color.White : Color.FromArgb(222, 210, 198);
                btn.Font = new Font("Segoe UI", 10f, isCurrent ? FontStyle.Bold : FontStyle.Regular);
            }

            if (active != null)
            {
                panelActiveBar.Top = active.Top;
                panelActiveBar.Height = active.Height;
                panelActiveBar.BringToFront();
            }
        }

        private void Home_Load(object sender, EventArgs e)
        {
            string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Người dùng";
            string role = Application.UserAppDataRegistry.GetValue("UserRole")?.ToString() ?? "Nhân viên";
            IsAdmin = string.Equals(role.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);

            labelTenDangNhap.Text = userName;
            lblRoleBadge.Text = IsAdmin ? "QUẢN TRỊ VIÊN" : "NHÂN VIÊN";
            lblRoleBadge.BackColor = IsAdmin ? ThemeHelper.SidebarActive : ThemeHelper.AccentMatcha;
            lblRoleBadge.ForeColor = IsAdmin ? ThemeHelper.SidebarDark : Color.White;

            // Phân quyền thực tế theo vai trò (Role-Based Access Control)
            // Chỉ Quản trị viên (Admin) được xem Tổng quan doanh thu, quản lý thực đơn/danh mục/nhân sự, thống kê và đồng bộ XML-SQL.
            // Nhân viên chỉ thao tác 3 phân hệ nghiệp vụ tại quầy: Bán hàng (POS), Pha chế theo yêu cầu và Quản lý hóa đơn.
            btnDashboard.Visible = IsAdmin;
            buttonQuanLyThucUong.Visible = IsAdmin;
            buttonQuanLyDanhMuc.Visible = IsAdmin;
            buttonQuanLyNhanVien.Visible = IsAdmin;
            buttonThongKe.Visible = IsAdmin;
            btnSaoLuuDuLieu.Visible = IsAdmin;

            // Sắp xếp lại vị trí các nút hiển thị liền mạch không bị khoảng trống
            int navTop = 188;
            foreach (Button btn in _navButtons)
            {
                if (btn.Visible)
                {
                    btn.Top = navTop;
                    navTop += btn.Height + 2;
                }
            }

            if (IsAdmin)
                NavigateToDashboard();
            else
                NavigateToBanHang();
        }

        public void NavigateToDashboard()
        {
            if (!IsAdmin) return;
            SetActiveButton(btnDashboard);
            OpenFormInPanel(new Dashboard(this));
        }

        public void NavigateToBanHang()
        {
            SetActiveButton(banHang);
            OpenFormInPanel(new BanHang(this));
        }

        public void NavigateToCustomMix()
        {
            SetActiveButton(btnCustomMix);
            OpenFormInPanel(new CustomDrinkBuilder(this));
        }

        public void NavigateToHoaDon()
        {
            SetActiveButton(button_quanLiHoaDon);
            OpenFormInPanel(new QuanLyHoaDon());
        }

        public void NavigateToThongKe()
        {
            if (!IsAdmin) return;
            SetActiveButton(buttonThongKe);
            OpenFormInPanel(new ThongKe());
        }

        public void NavigateToXmlTools()
        {
            if (!IsAdmin) return;
            SetActiveButton(btnSaoLuuDuLieu);
            OpenFormInPanel(new SaoLuuDuLieu());
        }

        private void btnDashboard_Click(object sender, EventArgs e) => NavigateToDashboard();
        private void BanHang_Click(object sender, EventArgs e) => NavigateToBanHang();
        private void btnCustomMix_Click(object sender, EventArgs e) => NavigateToCustomMix();
        private void button_quanLiHoaDon_Click(object sender, EventArgs e) => NavigateToHoaDon();

        private void quanLyThucUong_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;
            SetActiveButton(buttonQuanLyThucUong);
            OpenFormInPanel(new QuanlyThucUong());
        }

        private void quanlyDanhMuc_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;
            SetActiveButton(buttonQuanLyDanhMuc);
            OpenFormInPanel(new QuanLyDanhMuc());
        }

        private void quanLyNhanVien_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;
            SetActiveButton(buttonQuanLyNhanVien);
            OpenFormInPanel(new QuanLyNhanVien_2());
        }

        private void buttonThongKe_Click(object sender, EventArgs e) => NavigateToThongKe();
        private void SaoLuuDuLieu_Click(object sender, EventArgs e) => NavigateToXmlTools();

        public void ThanhToan()
        {
            OpenFormInPanel(new BillThanhToan());
        }

        private void OpenFormInPanel(Form form)
        {
            while (containerpanel.Controls.Count > 0)
            {
                Control ctrl = containerpanel.Controls[0];
                containerpanel.Controls.Remove(ctrl);
                ctrl.Dispose();
            }

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            containerpanel.Controls.Add(form);
            form.Show();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Bạn có muốn đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                IsLoggingOut = true;
                Login login = new Login();
                login.Show();
                this.Close();
            }
        }
    }
}
