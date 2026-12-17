using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML
{
    public partial class Dashboard : Form
    {
        private readonly Home _home;
        private readonly XMLFile _xml = new XMLFile();

        public Dashboard() : this(null)
        {
        }

        public Dashboard(Home home)
        {
            InitializeComponent();
            _home = home;

            ThemeHelper.StyleCard(cardRevenue);
            ThemeHelper.StyleCard(cardOrders);
            ThemeHelper.StyleCard(cardMenu);
            ThemeHelper.StyleCard(cardStaff);
            ThemeHelper.StyleCard(panelTopDrinks);
            ThemeHelper.StyleCard(panelRecentOrders);
            ThemeHelper.StyleGrid(dgvTopDrinks);
            ThemeHelper.StyleGrid(dgvRecentOrders);

            ThemeHelper.StyleButton(btnQuickBanHang, ThemeHelper.AccentMatcha, System.Drawing.Color.White);
            ThemeHelper.StyleButton(btnQuickMenuHtml, ThemeHelper.PrimaryCoffee, System.Drawing.Color.White);
            ThemeHelper.StyleOutlineButton(btnQuickXml, ThemeHelper.AccentBlue);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Bạn";
            lblGreeting.Text = $"Xin chào, {userName}!";
            lblSubtitle.Text = $"Tổng quan hoạt động cửa hàng · {DateTime.Now:dd/MM/yyyy HH:mm}";

            if (_home != null && !_home.IsAdmin)
            {
                btnQuickXml.Visible = false;
            }

            LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            XmlDocument usersDoc = _xml.getXmlDocument("Users.xml");
            XmlDocument dmDoc = _xml.getXmlDocument("DanhMucThucUong.xml");
            XmlDocument tuDoc = _xml.getXmlDocument("ThucUong.xml");
            XmlDocument hdDoc = _xml.getXmlDocument("HoaDon.xml");
            XmlDocument ctDoc = _xml.getXmlDocument("ChiTietHoaDon.xml");

            XmlNodeList users = usersDoc.SelectNodes("/Userss/Users");
            XmlNodeList dms = dmDoc.SelectNodes("/DanhMucThucUongs/DanhMucThucUong");
            XmlNodeList tus = tuDoc.SelectNodes("/ThucUongs/ThucUong");
            XmlNodeList hds = hdDoc.SelectNodes("/HoaDons/HoaDon");
            XmlNodeList cts = ctDoc.SelectNodes("/ChiTietHoaDons/ChiTietHoaDon");

            // Map drinks
            var drinkPrice = new Dictionary<string, decimal>();
            var drinkName = new Dictionary<string, string>();
            if (tus != null)
            {
                foreach (XmlNode n in tus)
                {
                    string ma = n["maTU"]?.InnerText ?? "";
                    string ten = n["tenTU"]?.InnerText ?? "";
                    decimal.TryParse(n["gia"]?.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal gia);
                    drinkPrice[ma] = gia;
                    drinkName[ma] = ten;
                }
            }

            // Compute revenue by order & by drink
            var orderTotal = new Dictionary<string, decimal>();
            var drinkQty = new Dictionary<string, int>();
            var drinkRev = new Dictionary<string, decimal>();
            decimal totalRevenue = 0;

            if (cts != null)
            {
                foreach (XmlNode ct in cts)
                {
                    string maHD = ct["maHD"]?.InnerText ?? "";
                    string maTU = ct["maTU"]?.InnerText ?? "";
                    int.TryParse(ct["soluong"]?.InnerText, out int sl);
                    decimal gia = drinkPrice.ContainsKey(maTU) ? drinkPrice[maTU] : 0;
                    decimal line = sl * gia;

                    totalRevenue += line;
                    orderTotal[maHD] = (orderTotal.ContainsKey(maHD) ? orderTotal[maHD] : 0) + line;
                    drinkQty[maTU] = (drinkQty.ContainsKey(maTU) ? drinkQty[maTU] : 0) + sl;
                    drinkRev[maTU] = (drinkRev.ContainsKey(maTU) ? drinkRev[maTU] : 0) + line;
                }
            }

            int totalOrders = hds?.Count ?? 0;
            int completedOrders = 0;
            if (hds != null)
            {
                foreach (XmlNode hd in hds)
                {
                    if ((hd["tinhTrang"]?.InnerText ?? "").Equals("Hoàn thành", StringComparison.OrdinalIgnoreCase))
                        completedOrders++;
                }
            }

            int adminCount = 0;
            int staffTotal = users?.Count ?? 0;
            if (users != null)
            {
                foreach (XmlNode u in users)
                {
                    if ((u["LoaiUser"]?.InnerText ?? "").Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        adminCount++;
                }
            }

            lblRevenueVal.Text = XMLFile.FormatVnd(totalRevenue);
            lblRevenueSub.Text = $"Từ {totalOrders} hóa đơn đã ghi nhận";

            lblOrdersVal.Text = totalOrders.ToString();
            lblOrdersSub.Text = $"{completedOrders} hoàn thành · {totalOrders - completedOrders} đang xử lý";

            lblMenuVal.Text = (tus?.Count ?? 0).ToString();
            lblMenuSub.Text = $"Thuộc {dms?.Count ?? 0} danh mục đồ uống";

            lblStaffVal.Text = staffTotal.ToString();
            lblStaffSub.Text = $"{adminCount} quản trị · {staffTotal - adminCount} nhân viên";

            // Top Drinks Grid
            dgvTopDrinks.Columns.Clear();
            dgvTopDrinks.Columns.Add("hang", "#");
            dgvTopDrinks.Columns.Add("ten", "Thức uống");
            dgvTopDrinks.Columns.Add("sl", "Đã bán");
            dgvTopDrinks.Columns.Add("dt", "Doanh thu");
            dgvTopDrinks.Columns["hang"].FillWeight = 14;
            dgvTopDrinks.Columns["sl"].FillWeight = 22;

            var topDrinks = drinkQty.OrderByDescending(k => k.Value).Take(8).ToList();
            int rank = 0;
            foreach (var kv in topDrinks)
            {
                string ten = drinkName.ContainsKey(kv.Key) ? drinkName[kv.Key] : kv.Key;
                decimal rev = drinkRev.ContainsKey(kv.Key) ? drinkRev[kv.Key] : 0;
                dgvTopDrinks.Rows.Add(++rank, ten, kv.Value + " ly", XMLFile.FormatVnd(rev));
            }

            // Recent Orders Grid
            dgvRecentOrders.Columns.Clear();
            dgvRecentOrders.Columns.Add("maHD", "Mã HĐ");
            dgvRecentOrders.Columns.Add("ngay", "Ngày tạo");
            dgvRecentOrders.Columns.Add("tt", "Trạng thái");
            dgvRecentOrders.Columns.Add("tong", "Tổng tiền");

            if (hds != null)
            {
                var recentList = hds.Cast<XmlNode>().Reverse().Take(10).ToList();
                foreach (XmlNode hd in recentList)
                {
                    string maHD = hd["maHD"]?.InnerText ?? "";
                    string ngayRaw = hd["ngaytao"]?.InnerText ?? "";
                    string ngayStr = XMLFile.TryParseXmlDate(ngayRaw, out DateTime dt) ? dt.ToString("dd/MM/yyyy HH:mm") : ngayRaw;
                    string tt = hd["tinhTrang"]?.InnerText ?? "";
                    decimal tot = orderTotal.ContainsKey(maHD) ? orderTotal[maHD] : 0;
                    dgvRecentOrders.Rows.Add(maHD, ngayStr, tt, XMLFile.FormatVnd(tot));
                }
            }
        }

        private void btnQuickBanHang_Click(object sender, EventArgs e)
        {
            _home?.NavigateToBanHang();
        }

        private void btnQuickMenuHtml_Click(object sender, EventArgs e)
        {
            _home?.NavigateToCustomMix();
        }

        private void btnQuickXml_Click(object sender, EventArgs e)
        {
            _home?.NavigateToXmlTools();
        }
    }
}
