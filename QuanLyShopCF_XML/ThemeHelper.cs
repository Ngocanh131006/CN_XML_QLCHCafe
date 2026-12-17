using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using iTextSharp.text.pdf.qrcode;

namespace QuanLyShopCF_XML
{
    internal static class ThemeHelper
    {
        // Modern Espresso & Latte Design Palette
        public static readonly Color CanvasBg = Color.FromArgb(247, 243, 238);       // #F7F3EE Warm Latte White
        public static readonly Color CardBg = Color.White;                           // #FFFFFF Crisp Card
        public static readonly Color CardBorder = Color.FromArgb(232, 223, 213);     // #E8DFD5 Subtle Warm Border
        public static readonly Color SidebarDark = Color.FromArgb(31, 22, 18);       // #1F1612 Deep Espresso
        public static readonly Color SidebarHover = Color.FromArgb(54, 39, 32);      // #362720 Soft Roast Hover
        public static readonly Color SidebarActive = Color.FromArgb(200, 138, 75);   // #C88A4B Caramel Gold Accent
        public static readonly Color TextPrimary = Color.FromArgb(44, 30, 24);       // #2C1E18 Dark Espresso Text
        public static readonly Color TextMuted = Color.FromArgb(120, 104, 94);       // #78685E Muted Mocha
        public static readonly Color PrimaryCoffee = Color.FromArgb(111, 78, 55);    // #6F4E37 Primary Coffee
        public static readonly Color AccentMatcha = Color.FromArgb(46, 125, 91);     // #2E7D5B Matcha Green
        public static readonly Color AccentBlue = Color.FromArgb(43, 108, 176);      // #2B6CB0 Steel Blue
        public static readonly Color AccentAmber = Color.FromArgb(217, 119, 6);      // #D97706 Warm Amber
        public static readonly Color DangerCoral = Color.FromArgb(214, 69, 69);      // #D64545 Modern Coral Red
        public static readonly Color SecondaryGray = Color.FromArgb(107, 114, 128);  // #6B7280 Neutral Slate
        public static readonly Color GridHeaderBg = Color.FromArgb(59, 40, 32);      // #3B2820 Espresso Header
        public static readonly Color GridAltRow = Color.FromArgb(250, 247, 243);     // #FAF7F3 Soft Cream Row
        public static readonly Color GridSelectBg = Color.FromArgb(235, 216, 195);   // #EBD8C3 Latte Selection

        public static void StyleButton(Button btn, Color backColor, Color foreColor)
        {
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(backColor, 0.08f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.16f);
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }

        public static void StyleOutlineButton(Button btn, Color accentColor)
        {
            btn.BackColor = Color.White;
            btn.ForeColor = accentColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = accentColor;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 243, 238);
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }

        public static void StyleCard(Panel panel)
        {
            panel.BackColor = CardBg;
            panel.BorderStyle = BorderStyle.None;
            panel.Paint -= CardPanel_Paint;
            panel.Paint += CardPanel_Paint;
        }

        private static void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            if (sender is Panel p)
            {
                using (Pen pen = new Pen(CardBorder, 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            }
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(236, 229, 221);
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            dgv.DefaultCellStyle.SelectionBackColor = GridSelectBg;
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.RowTemplate.Height = 32;
        }

        public static Bitmap CreateCoffeeBanner(int width, int height)
        {
            Bitmap bmp = new Bitmap(Math.Max(width, 1), Math.Max(height, 1));
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush bg = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.FromArgb(44, 30, 24),
                    Color.FromArgb(92, 58, 38),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(bg, 0, 0, width, height);
                }

                // Subtle modern geometric coffee accent lines
                using (Pen goldPen = new Pen(Color.FromArgb(55, 200, 138, 75), 1.5f))
                using (Brush dotBrush = new SolidBrush(Color.FromArgb(40, 255, 240, 220)))
                {
                    for (int x = width - 260; x < width + 60; x += 48)
                    {
                        g.DrawEllipse(goldPen, x, -18, 86, 86);
                    }
                    for (int x = 24; x < width; x += 120)
                    {
                        g.FillEllipse(dotBrush, x, height / 2 - 4, 8, 5);
                    }
                }

                // Bottom caramel accent bar
                using (Brush accent = new SolidBrush(SidebarActive))
                {
                    g.FillRectangle(accent, 0, height - 3, width, 3);
                }
            }
            return bmp;
        }

        public static Bitmap CreateLoginLeftImage(int width, int height)
        {
            Bitmap bmp = new Bitmap(Math.Max(width, 1), Math.Max(height, 1));
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush bg = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.FromArgb(31, 22, 18),
                    Color.FromArgb(88, 54, 34),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(bg, 0, 0, width, height);
                }

                // Decorative warm ambient circles
                using (Brush glow1 = new SolidBrush(Color.FromArgb(35, 200, 138, 75)))
                    g.FillEllipse(glow1, -60, -40, 260, 260);
                using (Brush glow2 = new SolidBrush(Color.FromArgb(28, 255, 235, 205)))
                    g.FillEllipse(glow2, width - 190, height - 190, 260, 260);

                // Minimalist floating coffee beans
                Random rnd = new Random(77);
                for (int i = 0; i < 32; i++)
                {
                    int bx = rnd.Next(25, width - 25);
                    int by = rnd.Next(25, height - 25);
                    float angle = rnd.Next(0, 180);
                    GraphicsState st = g.Save();
                    g.TranslateTransform(bx, by);
                    g.RotateTransform(angle);
                    using (Brush b = new SolidBrush(Color.FromArgb(45, 200, 138, 75)))
                        g.FillEllipse(b, -12, -7, 24, 14);
                    using (Pen p = new Pen(Color.FromArgb(55, 31, 22, 18), 1.4f))
                        g.DrawArc(p, -9, -4, 18, 8, 10, 160);
                    g.Restore(st);
                }

                // Center modern emblem
                using (Bitmap logo = CreateCoffeeLogo(104))
                {
                    g.DrawImage(logo, (width - 104) / 2, 95);
                }

                using (Font titleFont = new Font("Segoe UI", 21, FontStyle.Bold))
                using (Font subFont = new Font("Segoe UI", 10.5f, FontStyle.Regular))
                using (Font badgeFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (Brush cream = new SolidBrush(Color.FromArgb(250, 243, 232)))
                using (Brush gold = new SolidBrush(SidebarActive))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString("AT.206 Coffee", titleFont, cream, new RectangleF(20, 218, width - 40, 38), sf);
                    g.DrawString("SPECIALTY COFFEE & POS", badgeFont, gold, new RectangleF(20, 258, width - 40, 22), sf);
                    g.DrawString("Hệ thống Quản lý Cửa hàng Cà phê\nỨng dụng Công nghệ XML · XSD · XSLT · XPath",
                        subFont, new SolidBrush(Color.FromArgb(215, 200, 186)), new RectangleF(28, 305, width - 56, 60), sf);
                }

                // Bottom subtle divider & footer
                using (Pen linePen = new Pen(Color.FromArgb(80, 200, 138, 75), 1f))
                    g.DrawLine(linePen, 60, height - 58, width - 60, height - 58);
                using (Font footFont = new Font("Segoe UI", 8.5f))
                using (Brush muted = new SolidBrush(Color.FromArgb(180, 162, 148)))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString("48 Cao Thắng, Hải Châu, Đà Nẵng", footFont, muted, new RectangleF(20, height - 44, width - 40, 22), sf);
                }
            }
            return bmp;
        }

        public static Bitmap CreateCoffeeLogo(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                int pad = Math.Max(4, size / 12);
                using (LinearGradientBrush circle = new LinearGradientBrush(
                    new Rectangle(pad, pad, size - pad * 2, size - pad * 2),
                    Color.FromArgb(200, 138, 75),
                    Color.FromArgb(132, 78, 38),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(circle, pad, pad, size - pad * 2, size - pad * 2);
                }

                using (Pen ring = new Pen(Color.FromArgb(245, 232, 212), 2.2f))
                {
                    g.DrawEllipse(ring, pad + 3, pad + 3, size - pad * 2 - 6, size - pad * 2 - 6);
                }

                float scale = size / 80f;
                int cx = size / 2;
                int cy = size / 2 + (int)(4 * scale);

                using (Brush cup = new SolidBrush(Color.White))
                {
                    g.FillRectangle(cup, cx - 14 * scale, cy - 10 * scale, 26 * scale, 18 * scale);
                    g.FillPie(cup, cx - 14 * scale, cy + 1 * scale, 26 * scale, 14 * scale, 0, 180);
                    g.FillEllipse(cup, cx - 19 * scale, cy + 12 * scale, 38 * scale, 6 * scale);
                }
                using (Pen handle = new Pen(Color.White, 2.8f * scale))
                {
                    g.DrawArc(handle, cx + 8 * scale, cy - 7 * scale, 11 * scale, 13 * scale, -90, 180);
                }
                using (Pen steam = new Pen(Color.FromArgb(245, 240, 230), 2f * scale))
                {
                    g.DrawArc(steam, cx - 8 * scale, cy - 23 * scale, 6 * scale, 10 * scale, 90, 180);
                    g.DrawArc(steam, cx + 1 * scale, cy - 26 * scale, 6 * scale, 10 * scale, 90, 180);
                }
            }
            return bmp;
        }

        public static Bitmap CreateDatabaseSyncIcon(bool toSql, int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color bodyColor = toSql ? Color.FromArgb(230, 240, 252) : Color.FromArgb(228, 245, 236);
                Color topColor = toSql ? Color.FromArgb(43, 108, 176) : Color.FromArgb(46, 125, 91);
                Color borderColor = topColor;

                int left = 14, width = size - 32;
                int top = 12, height = size - 28;
                using (Brush b = new SolidBrush(bodyColor))
                using (Pen p = new Pen(borderColor, 2.2f))
                {
                    g.FillRectangle(b, left, top + 10, width, height - 10);
                    g.FillEllipse(b, left, top + height - 10, width, 20);
                    g.DrawLine(p, left, top + 10, left, top + height);
                    g.DrawLine(p, left + width, top + 10, left + width, top + height);
                    g.DrawArc(p, left, top + height - 10, width, 20, 0, 180);
                    g.DrawArc(p, left, top + height / 2 - 4, width, 18, 0, 180);
                }
                using (Brush topB = new SolidBrush(topColor))
                using (Pen p = new Pen(borderColor, 2.2f))
                {
                    g.FillEllipse(topB, left, top, width, 20);
                    g.DrawEllipse(p, left, top, width, 20);
                }

                int badgeSize = 32;
                int bx = size - badgeSize - 4;
                int by = size - badgeSize - 4;
                using (Brush badgeBg = new SolidBrush(Color.White))
                using (Pen arrowPen = new Pen(borderColor, 3f))
                {
                    g.FillEllipse(badgeBg, bx, by, badgeSize, badgeSize);
                    g.DrawArc(arrowPen, bx + 5, by + 5, badgeSize - 10, badgeSize - 10, 30, 270);
                    PointF[] tri =
                    {
                        new PointF(bx + badgeSize - 6, by + 10),
                        new PointF(bx + badgeSize - 14, by + 5),
                        new PointF(bx + badgeSize - 13, by + 15)
                    };
                    using (Brush ab = new SolidBrush(borderColor))
                        g.FillPolygon(ab, tri);
                }
            }
            return bmp;
        }

        public const string DefaultBankName = "Vietcombank";
        public const string DefaultBankBin = "970436";
        public const string DefaultBankAccount = "09867538395";
        public const string DefaultAccountHolder = "DO THI THUY TRANG";

        private static string Tlv(string id, string value)
        {
            if (value == null) value = string.Empty;
            return id + value.Length.ToString("D2", CultureInfo.InvariantCulture) + value;
        }

        private static string ComputeCrc16Ccitt(string input)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            ushort crc = 0xFFFF;
            foreach (byte b in bytes)
            {
                crc ^= (ushort)(b << 8);
                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x8000) != 0)
                        crc = (ushort)((crc << 1) ^ 0x1021);
                    else
                        crc <<= 1;
                }
            }
            return crc.ToString("X4", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Sinh chuỗi VietQR chuẩn EMVCo / NAPAS 247 theo đúng mã đơn hàng và số tiền thanh toán.
        /// Có thể quét trực tiếp bằng mọi ứng dụng ngân hàng Việt Nam mà không cần mạng Internet.
        /// </summary>
        public static string BuildVietQrPayload(string orderCode, decimal amount,
            string bankBin = DefaultBankBin, string accountNo = DefaultBankAccount)
        {
            string cleanOrder = Regex.Replace((orderCode ?? "HD").ToUpperInvariant(), @"[^A-Z0-9\s\-]", "").Trim();
            string addInfo = $"AT206 {cleanOrder}".Trim();
            if (addInfo.Length > 25) addInfo = addInfo.Substring(0, 25);

            long roundedAmount = (long)Math.Round(Math.Max(0m, amount), MidpointRounding.AwayFromZero);

            string beneficiary = Tlv("00", bankBin) + Tlv("01", accountNo);
            string merchantInfo = Tlv("00", "A000000727") + Tlv("01", beneficiary) + Tlv("02", "QRIBFTTA");

            StringBuilder sb = new StringBuilder();
            sb.Append(Tlv("00", "01"));                               // Payload Format Indicator
            sb.Append(Tlv("01", roundedAmount > 0 ? "12" : "11"));    // 12 = QR động theo từng đơn
            sb.Append(Tlv("38", merchantInfo));                       // VietQR NAPAS 247
            sb.Append(Tlv("53", "704"));                              // Tiền tệ VND (704)
            if (roundedAmount > 0)
                sb.Append(Tlv("54", roundedAmount.ToString(CultureInfo.InvariantCulture)));
            sb.Append(Tlv("58", "VN"));                               // Quốc gia VN
            sb.Append(Tlv("62", Tlv("08", addInfo)));                 // Nội dung chuyển khoản theo mã đơn
            sb.Append("6304");

            return sb.ToString() + ComputeCrc16Ccitt(sb.ToString());
        }

        /// <summary>
        /// Tạo ảnh QR thật (ISO/IEC 18004) từ chuỗi VietQR của từng đơn hàng.
        /// </summary>
        public static Bitmap CreateOrderVietQrBitmap(string orderCode, decimal amount, int size)
        {
            string payload = BuildVietQrPayload(orderCode, amount);
            return CreatePaymentQrBitmap(payload, size);
        }

        public static Bitmap CreatePaymentQrBitmap(string payload, int size)
        {
            string text = string.IsNullOrWhiteSpace(payload) ? "AT.206 Coffee" : payload;
            QRCodeWriter writer = new QRCodeWriter();
            ByteMatrix matrix = writer.Encode(text, 1, 1);
            int mw = matrix.GetWidth();
            int mh = matrix.GetHeight();

            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;

                int pad = 6;
                float cellW = (size - pad * 2f) / mw;
                float cellH = (size - pad * 2f) / mh;
                float cell = Math.Min(cellW, cellH);
                float offsetX = (size - cell * mw) / 2f;
                float offsetY = (size - cell * mh) / 2f;

                using (Brush dark = new SolidBrush(Color.FromArgb(24, 18, 15)))
                {
                    for (int y = 0; y < mh; y++)
                    {
                        for (int x = 0; x < mw; x++)
                        {
                            if (matrix.Get(x, y) == 0)
                            {
                                g.FillRectangle(dark, offsetX + x * cell, offsetY + y * cell, cell + 0.35f, cell + 0.35f);
                            }
                        }
                    }
                }

                using (Pen border = new Pen(CardBorder, 1f))
                    g.DrawRectangle(border, 0, 0, size - 1, size - 1);
            }
            return bmp;
        }

        /// <summary>
        /// Hiển thị cửa sổ quét mã VietQR riêng cho từng đơn hàng.
        /// Trả về DialogResult.OK nếu thu ngân bấm "Khách đã chuyển khoản -> Hoàn thành đơn".
        /// </summary>
        public static DialogResult ShowOrderQrDialog(IWin32Window owner, string orderCode, decimal amount, bool showConfirmComplete)
        {
            string cleanCode = string.IsNullOrWhiteSpace(orderCode) ? "DONMOI" : orderCode.Trim();
            string transferNote = $"AT206 {cleanCode}";

            using (Form dlg = new Form())
            {
                dlg.Text = $"Mã QR thanh toán đơn {cleanCode} - AT.206 Coffee";
                dlg.ClientSize = new Size(420, showConfirmComplete ? 545 : 495);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Color.White;

                Panel header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = SidebarDark };
                Label lblHead = new Label
                {
                    Text = $"QUÉT MÃ VIETQR · ĐƠN {cleanCode}",
                    Dock = DockStyle.Top,
                    Height = 36,
                    Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(250, 243, 232),
                    TextAlign = ContentAlignment.BottomCenter
                };
                Label lblSub = new Label
                {
                    Text = "AT.206 Coffee · Tự động điền đúng số tiền && mã đơn hàng",
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(232, 201, 160),
                    TextAlign = ContentAlignment.TopCenter
                };
                header.Controls.Add(lblSub);
                header.Controls.Add(lblHead);

                PictureBox pic = new PictureBox
                {
                    Size = new Size(240, 240),
                    Location = new Point(90, 78),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = CreateOrderVietQrBitmap(cleanCode, amount, 240)
                };

                Label lblAmount = new Label
                {
                    Text = XMLFile.FormatVnd(amount),
                    Location = new Point(20, 326),
                    Size = new Size(380, 34),
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    ForeColor = AccentMatcha,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Panel infoBox = new Panel
                {
                    Location = new Point(24, 366),
                    Size = new Size(372, 92),
                    BackColor = GridAltRow
                };
                Label lblInfo = new Label
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(12, 8, 12, 8),
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = TextPrimary,
                    Text =
                        $"Ngân hàng: {DefaultBankName}\n" +
                        $"Số tài khoản: {DefaultBankAccount} ({DefaultAccountHolder})\n" +
                        $"Nội dung CK: {transferNote}"
                };
                infoBox.Controls.Add(lblInfo);

                dlg.Controls.Add(infoBox);
                dlg.Controls.Add(lblAmount);
                dlg.Controls.Add(pic);
                dlg.Controls.Add(header);

                if (showConfirmComplete)
                {
                    Button btnConfirm = new Button
                    {
                        Text = "✓  Đã nhận chuyển khoản → Hoàn thành đơn",
                        Location = new Point(24, 470),
                        Size = new Size(372, 40)
                    };
                    StyleButton(btnConfirm, AccentMatcha, Color.White);
                    btnConfirm.Click += (s, e) => { dlg.DialogResult = DialogResult.OK; dlg.Close(); };

                    Button btnClose = new Button
                    {
                        Text = "Đóng",
                        Location = new Point(24, 514),
                        Size = new Size(372, 26),
                        FlatStyle = FlatStyle.Flat,
                        ForeColor = TextMuted,
                        BackColor = Color.White,
                        Font = new Font("Segoe UI", 8.75F),
                        Cursor = Cursors.Hand
                    };
                    btnClose.FlatAppearance.BorderSize = 0;
                    btnClose.Click += (s, e) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); };

                    dlg.Controls.Add(btnConfirm);
                    dlg.Controls.Add(btnClose);
                }
                else
                {
                    Button btnClose = new Button
                    {
                        Text = "Đóng",
                        Location = new Point(140, 464),
                        Size = new Size(140, 26)
                    };
                    StyleOutlineButton(btnClose, PrimaryCoffee);
                    btnClose.Height = 32;
                    btnClose.Location = new Point(140, 460);
                    dlg.ClientSize = new Size(420, 504);
                    btnClose.Click += (s, e) => dlg.Close();
                    dlg.Controls.Add(btnClose);
                }

                dlg.FormClosed += (s, e) => pic.Image?.Dispose();
                return dlg.ShowDialog(owner);
            }
        }
    }
}
