using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml;

namespace QuanLyShopCF_XML
{
    public partial class ThongKe : Form
    {
        private string _currentMode = "doanhthu";
        private bool _isLoading = false;

        public ThongKe()
        {
            InitializeComponent();
            ThemeHelper.StyleCard(cardKpiRev);
            ThemeHelper.StyleCard(cardKpiOrders);
            ThemeHelper.StyleCard(cardKpiBest);
            ThemeHelper.StyleCard(panelFilter);
            ThemeHelper.StyleCard(panelChartCard);

            ThemeHelper.StyleButton(btn_doanhthu, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btn_douong, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btn_donhang, ThemeHelper.AccentBlue, Color.White);

            chart_Nam.GetToolTipText += Chart_GetToolTipText;
            chart_Nam.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(236, 229, 221);
            chart_Nam.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(236, 229, 221);
        }

        private void UpdatePeriodKpis(int year, int? month)
        {
            XMLFile xml = new XMLFile();
            XmlDocument tuDoc = xml.getXmlDocument("ThucUong.xml");
            XmlDocument hdDoc = xml.getXmlDocument("HoaDon.xml");
            XmlDocument ctDoc = xml.getXmlDocument("ChiTietHoaDon.xml");

            var priceMap = new Dictionary<string, decimal>();
            var nameMap = new Dictionary<string, string>();
            foreach (XmlNode n in tuDoc.SelectNodes("/ThucUongs/ThucUong"))
            {
                string ma = n["maTU"]?.InnerText ?? "";
                nameMap[ma] = n["tenTU"]?.InnerText ?? ma;
                decimal.TryParse(n["gia"]?.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal g);
                priceMap[ma] = g;
            }

            var validOrderIds = new HashSet<string>();
            foreach (XmlNode hd in hdDoc.SelectNodes("/HoaDons/HoaDon"))
            {
                if (XMLFile.TryParseXmlDate(hd["ngaytao"]?.InnerText, out DateTime dt))
                {
                    if (dt.Year == year && (!month.HasValue || dt.Month == month.Value))
                    {
                        validOrderIds.Add(hd["maHD"]?.InnerText ?? "");
                    }
                }
            }

            decimal totalRev = 0;
            var drinkCount = new Dictionary<string, int>();
            foreach (XmlNode ct in ctDoc.SelectNodes("/ChiTietHoaDons/ChiTietHoaDon"))
            {
                string maHD = ct["maHD"]?.InnerText ?? "";
                if (!validOrderIds.Contains(maHD)) continue;

                string maTU = ct["maTU"]?.InnerText ?? "";
                int.TryParse(ct["soluong"]?.InnerText, out int sl);
                decimal price = priceMap.ContainsKey(maTU) ? priceMap[maTU] : 0;
                totalRev += sl * price;

                string name = nameMap.ContainsKey(maTU) ? nameMap[maTU] : maTU;
                drinkCount[name] = (drinkCount.ContainsKey(name) ? drinkCount[name] : 0) + sl;
            }

            lblKpiRevVal.Text = XMLFile.FormatVnd(totalRev);
            lblKpiOrdersVal.Text = $"{validOrderIds.Count} đơn hàng";
            if (drinkCount.Count > 0)
            {
                var top = drinkCount.OrderByDescending(k => k.Value).First();
                lblKpiBestVal.Text = $"{top.Key} ({top.Value} ly)";
            }
            else
            {
                lblKpiBestVal.Text = "Chưa có dữ liệu";
            }
        }

        private void RefreshCurrentChart()
        {
            if (_isLoading || cbb_chonnam.SelectedItem == null) return;
            if (!int.TryParse(cbb_chonnam.SelectedItem.ToString(), out int year)) return;

            bool byMonth = cbb_kieuthongke.SelectedIndex == 1;
            int? month = null;
            if (byMonth && cbb_chonthang.SelectedItem != null && int.TryParse(cbb_chonthang.SelectedItem.ToString(), out int m))
                month = m;

            UpdatePeriodKpis(year, month);

            if (_currentMode == "doanhthu")
            {
                if (byMonth && month.HasValue) ThongKeDoanhThuTheoThang(year, month.Value);
                else ThongKeDoanhThuTheoNam(year);
            }
            else if (_currentMode == "douong")
            {
                if (byMonth && month.HasValue) ThongKeDoUongTheoThang(year, month.Value);
                else ThongKeDoUongTheoNam(year);
            }
            else
            {
                if (byMonth && month.HasValue) ThongKeDonHangTheoThang(year, month.Value);
                else ThongKeDonHangTheoNam(year);
            }
        }

        private void ThongKeDonHangTheoNam(int nam)
        {
            XMLFile XmlFile = new XMLFile();
            XmlDocument XDoc = XmlFile.getXmlDocument("HoaDon.xml");
            var monthlyGroups = new Dictionary<string, int>();
            foreach (XmlNode node in XDoc.SelectNodes("/HoaDons/HoaDon"))
            {
                if (XMLFile.TryParseXmlDate(node.SelectSingleNode("ngaytao")?.InnerText, out DateTime ngaytao) && ngaytao.Year == nam)
                {
                    string key = ngaytao.ToString("yyyy-MM");
                    monthlyGroups[key] = (monthlyGroups.ContainsKey(key) ? monthlyGroups[key] : 0) + 1;
                }
            }
            UpdatePieChartHoaDon(monthlyGroups);
        }

        public void ThongKeDoanhThuTheoNam(int year)
        {
            XMLFile XmlFile = new XMLFile();
            var giaThucUong = new Dictionary<string, decimal>();
            foreach (XmlNode node in XmlFile.getXmlDocument("ThucUong.xml").SelectNodes("/ThucUongs/ThucUong"))
            {
                decimal.TryParse(node["gia"]?.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal g);
                giaThucUong[node["maTU"]?.InnerText ?? ""] = g;
            }

            XmlNodeList hoaDonNodes = XmlFile.getXmlDocument("HoaDon.xml").SelectNodes("/HoaDons/HoaDon");
            XmlNodeList chiTietNodes = XmlFile.getXmlDocument("ChiTietHoaDon.xml").SelectNodes("/ChiTietHoaDons/ChiTietHoaDon");
            var doanhthu = new Dictionary<string, decimal>();

            foreach (XmlNode hoaDon in hoaDonNodes)
            {
                if (!XMLFile.TryParseXmlDate(hoaDon["ngaytao"]?.InnerText, out DateTime ngaytao) || ngaytao.Year != year) continue;
                string maHD = hoaDon["maHD"]?.InnerText ?? "";
                string key = ngaytao.ToString("yyyy-MM");

                foreach (XmlNode ct in chiTietNodes)
                {
                    if ((ct["maHD"]?.InnerText ?? "") == maHD)
                    {
                        string maTU = ct["maTU"]?.InnerText ?? "";
                        int.TryParse(ct["soluong"]?.InnerText, out int sl);
                        decimal gia = giaThucUong.ContainsKey(maTU) ? giaThucUong[maTU] : 0;
                        doanhthu[key] = (doanhthu.ContainsKey(key) ? doanhthu[key] : 0) + sl * gia;
                    }
                }
            }
            UpdatePieChartDoanhThu(doanhthu);
        }

        public void ThongKeDoUongTheoNam(int year)
        {
            XMLFile XmlFile = new XMLFile();
            var tenThucUong = new Dictionary<string, string>();
            foreach (XmlNode node in XmlFile.getXmlDocument("ThucUong.xml").SelectNodes("/ThucUongs/ThucUong"))
                tenThucUong[node["maTU"]?.InnerText ?? ""] = node["tenTU"]?.InnerText ?? "";

            XmlNodeList hoaDonNodes = XmlFile.getXmlDocument("HoaDon.xml").SelectNodes("/HoaDons/HoaDon");
            XmlNodeList chiTietNodes = XmlFile.getXmlDocument("ChiTietHoaDon.xml").SelectNodes("/ChiTietHoaDons/ChiTietHoaDon");
            var drinkStats = new Dictionary<string, int>();

            foreach (XmlNode hoaDon in hoaDonNodes)
            {
                if (!XMLFile.TryParseXmlDate(hoaDon["ngaytao"]?.InnerText, out DateTime ngaytao) || ngaytao.Year != year) continue;
                string maHD = hoaDon["maHD"]?.InnerText ?? "";
                foreach (XmlNode ct in chiTietNodes)
                {
                    if ((ct["maHD"]?.InnerText ?? "") == maHD)
                    {
                        string maTU = ct["maTU"]?.InnerText ?? "";
                        int.TryParse(ct["soluong"]?.InnerText, out int sl);
                        string ten = tenThucUong.ContainsKey(maTU) ? tenThucUong[maTU] : maTU;
                        drinkStats[ten] = (drinkStats.ContainsKey(ten) ? drinkStats[ten] : 0) + sl;
                    }
                }
            }
            UpdatePieChartThucUong(drinkStats);
        }

        private void ThongKeDonHangTheoThang(int nam, int thang)
        {
            XMLFile XmlFile = new XMLFile();
            var dailyGroups = new Dictionary<string, int>();
            foreach (XmlNode node in XmlFile.getXmlDocument("HoaDon.xml").SelectNodes("/HoaDons/HoaDon"))
            {
                if (XMLFile.TryParseXmlDate(node["ngaytao"]?.InnerText, out DateTime ngaytao) && ngaytao.Year == nam && ngaytao.Month == thang)
                {
                    string key = ngaytao.ToString("dd/MM");
                    dailyGroups[key] = (dailyGroups.ContainsKey(key) ? dailyGroups[key] : 0) + 1;
                }
            }
            UpdatePieChartHoaDon(dailyGroups);
        }

        public void ThongKeDoanhThuTheoThang(int year, int month)
        {
            XMLFile XmlFile = new XMLFile();
            var giaThucUong = new Dictionary<string, decimal>();
            foreach (XmlNode node in XmlFile.getXmlDocument("ThucUong.xml").SelectNodes("/ThucUongs/ThucUong"))
            {
                decimal.TryParse(node["gia"]?.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal g);
                giaThucUong[node["maTU"]?.InnerText ?? ""] = g;
            }

            XmlNodeList hoaDonNodes = XmlFile.getXmlDocument("HoaDon.xml").SelectNodes("/HoaDons/HoaDon");
            XmlNodeList chiTietNodes = XmlFile.getXmlDocument("ChiTietHoaDon.xml").SelectNodes("/ChiTietHoaDons/ChiTietHoaDon");
            var doanhthu = new Dictionary<string, decimal>();

            foreach (XmlNode hoaDon in hoaDonNodes)
            {
                if (!XMLFile.TryParseXmlDate(hoaDon["ngaytao"]?.InnerText, out DateTime ngaytao) || ngaytao.Year != year || ngaytao.Month != month) continue;
                string maHD = hoaDon["maHD"]?.InnerText ?? "";
                string key = ngaytao.ToString("dd/MM");

                foreach (XmlNode ct in chiTietNodes)
                {
                    if ((ct["maHD"]?.InnerText ?? "") == maHD)
                    {
                        string maTU = ct["maTU"]?.InnerText ?? "";
                        int.TryParse(ct["soluong"]?.InnerText, out int sl);
                        decimal gia = giaThucUong.ContainsKey(maTU) ? giaThucUong[maTU] : 0;
                        doanhthu[key] = (doanhthu.ContainsKey(key) ? doanhthu[key] : 0) + sl * gia;
                    }
                }
            }
            UpdatePieChartDoanhThu(doanhthu);
        }

        public void ThongKeDoUongTheoThang(int year, int month)
        {
            XMLFile XmlFile = new XMLFile();
            var tenThucUong = new Dictionary<string, string>();
            foreach (XmlNode node in XmlFile.getXmlDocument("ThucUong.xml").SelectNodes("/ThucUongs/ThucUong"))
                tenThucUong[node["maTU"]?.InnerText ?? ""] = node["tenTU"]?.InnerText ?? "";

            XmlNodeList hoaDonNodes = XmlFile.getXmlDocument("HoaDon.xml").SelectNodes("/HoaDons/HoaDon");
            XmlNodeList chiTietNodes = XmlFile.getXmlDocument("ChiTietHoaDon.xml").SelectNodes("/ChiTietHoaDons/ChiTietHoaDon");
            var drinkStats = new Dictionary<string, int>();

            foreach (XmlNode hoaDon in hoaDonNodes)
            {
                if (!XMLFile.TryParseXmlDate(hoaDon["ngaytao"]?.InnerText, out DateTime ngaytao) || ngaytao.Year != year || ngaytao.Month != month) continue;
                string maHD = hoaDon["maHD"]?.InnerText ?? "";
                foreach (XmlNode ct in chiTietNodes)
                {
                    if ((ct["maHD"]?.InnerText ?? "") == maHD)
                    {
                        string maTU = ct["maTU"]?.InnerText ?? "";
                        int.TryParse(ct["soluong"]?.InnerText, out int sl);
                        string ten = tenThucUong.ContainsKey(maTU) ? tenThucUong[maTU] : maTU;
                        drinkStats[ten] = (drinkStats.ContainsKey(ten) ? drinkStats[ten] : 0) + sl;
                    }
                }
            }
            UpdatePieChartThucUong(drinkStats);
        }

        private void UpdatePieChartHoaDon(Dictionary<string, int> groups)
        {
            chart_Nam.Series.Clear();
            Series series = new Series
            {
                Name = "Số đơn hàng",
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            foreach (var g in groups)
            {
                int idx = series.Points.AddXY(g.Key, g.Value);
                series.Points[idx].Label = $"{g.Key}: {g.Value} đơn";
                series.Points[idx].LegendText = g.Key;
            }
            chart_Nam.Series.Add(series);
        }

        private void UpdatePieChartThucUong(Dictionary<string, int> drinkStats)
        {
            chart_Nam.Series.Clear();
            Series series = new Series
            {
                Name = "Số ly bán ra",
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            foreach (var g in drinkStats)
            {
                int idx = series.Points.AddXY(g.Key, g.Value);
                series.Points[idx].LegendText = g.Key;
            }
            chart_Nam.Series.Add(series);
        }

        private void UpdatePieChartDoanhThu(Dictionary<string, decimal> groups)
        {
            chart_Nam.Series.Clear();
            Series series = new Series
            {
                Name = "Doanh thu (VNĐ)",
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = ThemeHelper.PrimaryCoffee,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            foreach (var g in groups)
            {
                int idx = series.Points.AddXY(g.Key, g.Value);
                series.Points[idx].Label = g.Value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));
            }
            chart_Nam.Series.Add(series);
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            cbb_kieuthongke.Items.Clear();
            cbb_kieuthongke.Items.Add("Thống kê theo năm");
            cbb_kieuthongke.Items.Add("Thống kê theo tháng");

            XMLFile XmlFile = new XMLFile();
            List<int> uniqueYears = new List<int>();
            foreach (XmlNode node in XmlFile.getXmlDocument("HoaDon.xml").SelectNodes("/HoaDons/HoaDon"))
            {
                if (XMLFile.TryParseXmlDate(node["ngaytao"]?.InnerText, out DateTime dt) && !uniqueYears.Contains(dt.Year))
                    uniqueYears.Add(dt.Year);
            }

            cbb_chonnam.Items.Clear();
            foreach (int year in uniqueYears.OrderBy(y => y))
                cbb_chonnam.Items.Add(year);

            if (cbb_chonnam.Items.Count > 0)
                cbb_chonnam.SelectedIndex = cbb_chonnam.Items.Count - 1;

            cbb_kieuthongke.SelectedIndex = 0;
            _isLoading = false;

            LoadMonthsForSelectedYear();
            RefreshCurrentChart();
        }

        private void LoadMonthsForSelectedYear()
        {
            if (cbb_chonnam.SelectedItem == null) return;
            int selectedYear = Convert.ToInt32(cbb_chonnam.SelectedItem.ToString());

            XMLFile XmlFile = new XMLFile();
            List<int> months = new List<int>();
            foreach (XmlNode node in XmlFile.getXmlDocument("HoaDon.xml").SelectNodes("/HoaDons/HoaDon"))
            {
                if (XMLFile.TryParseXmlDate(node["ngaytao"]?.InnerText, out DateTime dt) && dt.Year == selectedYear && !months.Contains(dt.Month))
                    months.Add(dt.Month);
            }

            _isLoading = true;
            cbb_chonthang.Items.Clear();
            foreach (int m in months.OrderBy(x => x))
                cbb_chonthang.Items.Add(m);
            if (cbb_chonthang.Items.Count > 0)
                cbb_chonthang.SelectedIndex = cbb_chonthang.Items.Count - 1;
            _isLoading = false;
        }

        private void Chart_GetToolTipText(object sender, ToolTipEventArgs e)
        {
            if (e.HitTestResult.ChartElementType == ChartElementType.DataPoint && e.HitTestResult.Object is DataPoint dp)
            {
                string label = string.IsNullOrEmpty(dp.AxisLabel) ? dp.LegendText : dp.AxisLabel;
                e.Text = $"{label}: {dp.YValues[0].ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))}";
            }
        }

        private void cbb_kieuthongke_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool byMonth = cbb_kieuthongke.SelectedIndex == 1;
            label3.Visible = byMonth;
            cbb_chonthang.Visible = byMonth;
            RefreshCurrentChart();
        }

        private void cbb_chonnam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;
            LoadMonthsForSelectedYear();
            RefreshCurrentChart();
        }

        private void cbb_chonthang_SelectedIndexChanged(object sender, EventArgs e) => RefreshCurrentChart();

        private void btn_doanhthu_Click(object sender, EventArgs e)
        {
            _currentMode = "doanhthu";
            RefreshCurrentChart();
        }

        private void btn_douong_Click(object sender, EventArgs e)
        {
            _currentMode = "douong";
            RefreshCurrentChart();
        }

        private void btn_donhang_Click(object sender, EventArgs e)
        {
            _currentMode = "donhang";
            RefreshCurrentChart();
        }
    }
}
