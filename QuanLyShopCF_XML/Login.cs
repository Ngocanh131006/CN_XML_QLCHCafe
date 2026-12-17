using System;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            pictureBoxBanner.Image = ThemeHelper.CreateLoginLeftImage(410, 520);
            ThemeHelper.StyleButton(button_login, ThemeHelper.PrimaryCoffee, System.Drawing.Color.White);
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoginXuLy DN = new LoginXuLy();
            XmlNode userNode = DN.DangNhap(userName, password);
            if (userNode != null)
            {
                string maUser = userNode["maUser"]?.InnerText ?? "";
                string tenUser = userNode["tenUser"]?.InnerText ?? "";
                string loaiUser = userNode["LoaiUser"]?.InnerText ?? "Nhân viên";

                if (!string.IsNullOrEmpty(maUser))
                {
                    Application.UserAppDataRegistry.SetValue("UserId", maUser);
                    Application.UserAppDataRegistry.SetValue("UserName", tenUser);
                    Application.UserAppDataRegistry.SetValue("UserRole", loaiUser);

                    Home home = new Home();
                    home.FormClosed += (s, args) =>
                    {
                        if (!home.IsLoggingOut)
                        {
                            Application.Exit();
                        }
                    };
                    home.Show();
                    this.Hide();
                    return;
                }
            }

            MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Đăng Nhập Thất Bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button_login_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }
    }
}
