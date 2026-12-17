using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace QuanLyShopCF_XML.Model
{
    public class DrinkBaseOption
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int BaseCalories { get; set; }
        public int BaseCaffeine { get; set; }
        public Color TopColor { get; set; }
        public Color BottomColor { get; set; }

        public override string ToString() => $"{Name} ({XMLFile.FormatVnd(Price)})";
    }

    public class DrinkToppingOption
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Calories { get; set; }
        public int Caffeine { get; set; }

        public override string ToString() => $"{Name} (+{XMLFile.FormatVnd(Price)})";
    }

    public class DrinkDnaRecipe
    {
        public string MaDNA { get; set; } = "DNA001";
        public string TenCongThuc { get; set; } = "";
        public string KhachHang { get; set; } = "Khách lẻ";
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DrinkBaseOption Base { get; set; }
        public string Size { get; set; } = "M";
        public string MucDuong { get; set; } = "50%";
        public string MucDa { get; set; } = "Vừa đá";
        public List<DrinkToppingOption> Toppings { get; set; } = new List<DrinkToppingOption>();
        public int TongCalo { get; set; }
        public int TongCaffeine { get; set; }
        public string CanhBao { get; set; } = "";
        public decimal GiaBan { get; set; }
    }

    internal class CustomDrinkModel
    {
        private readonly XMLFile _xml = new XMLFile();
        private readonly ConvertData _convertData = new ConvertData();

        public static readonly List<DrinkBaseOption> BaseCatalog = new List<DrinkBaseOption>
        {
            new DrinkBaseOption { Code = "ESP", Name = "Espresso", Price = 28000, BaseCalories = 15, BaseCaffeine = 95, TopColor = Color.FromArgb(132, 74, 38), BottomColor = Color.FromArgb(52, 26, 12) },
            new DrinkBaseOption { Code = "MAT", Name = "Matcha Nhật Bản", Price = 32000, BaseCalories = 65, BaseCaffeine = 60, TopColor = Color.FromArgb(148, 198, 114), BottomColor = Color.FromArgb(62, 118, 52) },
            new DrinkBaseOption { Code = "OLO", Name = "Trà Ô Long ủ lạnh", Price = 26000, BaseCalories = 20, BaseCaffeine = 40, TopColor = Color.FromArgb(228, 174, 88), BottomColor = Color.FromArgb(164, 96, 30) },
            new DrinkBaseOption { Code = "SIN", Name = "Sinh tố Trái cây tươi", Price = 30000, BaseCalories = 130, BaseCaffeine = 0, TopColor = Color.FromArgb(245, 134, 152), BottomColor = Color.FromArgb(204, 66, 94) },
            new DrinkBaseOption { Code = "SUA", Name = "Sữa tươi thanh trùng", Price = 24000, BaseCalories = 120, BaseCaffeine = 0, TopColor = Color.FromArgb(254, 250, 240), BottomColor = Color.FromArgb(236, 224, 198) }
        };

        public static readonly List<DrinkToppingOption> ToppingCatalog = new List<DrinkToppingOption>
        {
            new DrinkToppingOption { Code = "TCD", Name = "Trân châu đen", Price = 7000, Calories = 110, Caffeine = 0 },
            new DrinkToppingOption { Code = "KEM", Name = "Kem cheese muối biển", Price = 10000, Calories = 145, Caffeine = 0 },
            new DrinkToppingOption { Code = "TDG", Name = "Thạch dừa giòn", Price = 6000, Calories = 45, Caffeine = 0 },
            new DrinkToppingOption { Code = "SHOT", Name = "Thêm 1 Shot Espresso", Price = 12000, Calories = 10, Caffeine = 75 },
            new DrinkToppingOption { Code = "OAT", Name = "Sữa yến mạch", Price = 10000, Calories = 75, Caffeine = 0 },
            new DrinkToppingOption { Code = "TC3Q", Name = "Trân châu trắng 3Q", Price = 8000, Calories = 85, Caffeine = 0 },
            new DrinkToppingOption { Code = "HNH", Name = "Hạnh nhân lát rang", Price = 9000, Calories = 70, Caffeine = 0 }
        };

        public static readonly string[] SizeOptions = { "S", "M", "L" };
        public static readonly string[] SugarOptions = { "0%", "30%", "50%", "70%", "100%" };
        public static readonly string[] IceOptions = { "Không đá", "Ít đá", "Vừa đá", "Nhiều đá" };

        public static void CalculateMetrics(DrinkDnaRecipe recipe, int? overrideHour = null)
        {
            if (recipe.Base == null) recipe.Base = BaseCatalog[0];

            decimal sizeExtra = recipe.Size == "L" ? 12000 : recipe.Size == "M" ? 6000 : 0;
            double sizeCalFactor = recipe.Size == "L" ? 1.25 : recipe.Size == "S" ? 0.9 : 1.0;

            int sugarCal;
            switch (recipe.MucDuong)
            {
                case "0%": sugarCal = 0; break;
                case "30%": sugarCal = 35; break;
                case "50%": sugarCal = 60; break;
                case "70%": sugarCal = 85; break;
                default: sugarCal = 120; break;
            }

            decimal toppingPrice = recipe.Toppings.Sum(t => t.Price);
            int toppingCal = recipe.Toppings.Sum(t => t.Calories);
            int toppingCaff = recipe.Toppings.Sum(t => t.Caffeine);

            recipe.GiaBan = recipe.Base.Price + sizeExtra + toppingPrice;
            recipe.TongCalo = (int)Math.Round(recipe.Base.BaseCalories * sizeCalFactor) + sugarCal + toppingCal;
            recipe.TongCaffeine = recipe.Base.BaseCaffeine + toppingCaff;

            int currentHour = overrideHour ?? DateTime.Now.Hour;
            bool isEvening = currentHour >= 17 || currentHour < 5;

            if (recipe.TongCaffeine >= 120 && isEvening)
            {
                recipe.CanhBao = $"Cảnh báo buổi tối ({currentHour}h): Caffeine rất cao ({recipe.TongCaffeine} mg), dễ gây mất ngủ!";
            }
            else if (recipe.TongCaffeine >= 120)
            {
                recipe.CanhBao = $"Caffeine cao ({recipe.TongCaffeine} mg) - Giúp tỉnh táo mạnh, hạn chế uống quá muộn";
            }
            else if (recipe.TongCalo >= 360)
            {
                recipe.CanhBao = $"Năng lượng cao ({recipe.TongCalo} kcal) - Có thể giảm mức đường để nhẹ nhàng hơn";
            }
            else if (recipe.TongCaffeine == 0)
            {
                recipe.CanhBao = $"Không chứa caffeine (0 mg) - An toàn uống mọi thời điểm kể cả buổi tối";
            }
            else
            {
                recipe.CanhBao = $"Cân bằng lành mạnh ({recipe.TongCalo} kcal · {recipe.TongCaffeine} mg caffeine)";
            }
        }

        public static XElement BuildDrinkDnaElement(DrinkDnaRecipe r)
        {
            return new XElement("CustomDrink",
                new XAttribute("maDNA", r.MaDNA),
                new XElement("TenCongThuc", string.IsNullOrWhiteSpace(r.TenCongThuc) ? $"{r.Base.Name} Custom" : r.TenCongThuc.Trim()),
                new XElement("KhachHang", string.IsNullOrWhiteSpace(r.KhachHang) ? "Khách lẻ" : r.KhachHang.Trim()),
                new XElement("NgayTao", r.NgayTao.ToString("yyyy-MM-ddTHH:mm:ss+07:00")),
                new XElement("Nen",
                    new XAttribute("maBase", r.Base.Code),
                    new XElement("TenBase", r.Base.Name),
                    new XElement("GiaBase", r.Base.Price.ToString(CultureInfo.InvariantCulture))
                ),
                new XElement("TuyChinh",
                    new XElement("Size", r.Size),
                    new XElement("MucDuong", r.MucDuong),
                    new XElement("MucDa", r.MucDa)
                ),
                new XElement("Toppings",
                    r.Toppings.Select(t => new XElement("Topping",
                        new XAttribute("ma", t.Code),
                        new XAttribute("gia", t.Price.ToString(CultureInfo.InvariantCulture)),
                        new XAttribute("calo", t.Calories),
                        new XAttribute("caffeine", t.Caffeine),
                        t.Name))
                ),
                new XElement("DinhDuong",
                    new XElement("TongCalo", r.TongCalo),
                    new XElement("TongCaffeine", r.TongCaffeine),
                    new XElement("CanhBao", r.CanhBao)
                ),
                new XElement("GiaBan", r.GiaBan.ToString(CultureInfo.InvariantCulture))
            );
        }

        private XDocument EnsureXmlDocument()
        {
            string path = XMLFile.GetPath("CustomDrinks.xml");
            if (!File.Exists(path))
            {
                XDocument created = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement("CustomDrinks"));
                created.Save(path);
                return created;
            }
            return XDocument.Load(path);
        }

        public string GenerateNextDnaId()
        {
            XDocument doc = EnsureXmlDocument();
            List<int> ids = new List<int>();
            foreach (XElement el in doc.Descendants("CustomDrink"))
            {
                string ma = el.Attribute("maDNA")?.Value ?? "";
                if (ma.StartsWith("DNA") && int.TryParse(ma.Substring(3), out int num))
                    ids.Add(num);
            }
            int next = ids.Count > 0 ? ids.Max() + 1 : 1;
            return "DNA" + next.ToString("D3");
        }

        public List<DrinkDnaRecipe> LoadSecretMenu(string keyword = "")
        {
            XDocument doc = EnsureXmlDocument();
            var list = new List<DrinkDnaRecipe>();
            string kw = (keyword ?? "").Trim().ToLowerInvariant();

            foreach (XElement el in doc.Descendants("CustomDrink"))
            {
                string maDNA = el.Attribute("maDNA")?.Value ?? "";
                string ten = el.Element("TenCongThuc")?.Value ?? "";
                string khach = el.Element("KhachHang")?.Value ?? "";
                string maBase = el.Element("Nen")?.Attribute("maBase")?.Value ?? "ESP";

                if (!string.IsNullOrEmpty(kw) &&
                    !maDNA.ToLowerInvariant().Contains(kw) &&
                    !ten.ToLowerInvariant().Contains(kw) &&
                    !khach.ToLowerInvariant().Contains(kw))
                {
                    continue;
                }

                DrinkBaseOption baseOpt = BaseCatalog.FirstOrDefault(b => b.Code == maBase) ?? BaseCatalog[0];
                var toppings = new List<DrinkToppingOption>();
                XElement topRoot = el.Element("Toppings");
                if (topRoot != null)
                {
                    foreach (XElement tEl in topRoot.Elements("Topping"))
                    {
                        string code = tEl.Attribute("ma")?.Value ?? "";
                        DrinkToppingOption match = ToppingCatalog.FirstOrDefault(x => x.Code == code);
                        if (match != null) toppings.Add(match);
                    }
                }

                XMLFile.TryParseXmlDate(el.Element("NgayTao")?.Value, out DateTime dt);
                decimal.TryParse(el.Element("GiaBan")?.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal gia);
                int.TryParse(el.Element("DinhDuong")?.Element("TongCalo")?.Value, out int calo);
                int.TryParse(el.Element("DinhDuong")?.Element("TongCaffeine")?.Value, out int caff);

                list.Add(new DrinkDnaRecipe
                {
                    MaDNA = maDNA,
                    TenCongThuc = ten,
                    KhachHang = khach,
                    NgayTao = dt == DateTime.MinValue ? DateTime.Now : dt,
                    Base = baseOpt,
                    Size = el.Element("TuyChinh")?.Element("Size")?.Value ?? "M",
                    MucDuong = el.Element("TuyChinh")?.Element("MucDuong")?.Value ?? "50%",
                    MucDa = el.Element("TuyChinh")?.Element("MucDa")?.Value ?? "Vừa đá",
                    Toppings = toppings,
                    TongCalo = calo,
                    TongCaffeine = caff,
                    CanhBao = el.Element("DinhDuong")?.Element("CanhBao")?.Value ?? "",
                    GiaBan = gia
                });
            }

            return list;
        }

        public bool SaveToSecretMenu(DrinkDnaRecipe recipe, bool overwriteExisting = false)
        {
            XDocument doc = EnsureXmlDocument();
            XElement existing = doc.Root?.Elements("CustomDrink")
                .FirstOrDefault(x => string.Equals(x.Attribute("maDNA")?.Value, recipe.MaDNA, StringComparison.OrdinalIgnoreCase));

            if (existing != null && overwriteExisting)
            {
                existing.ReplaceWith(BuildDrinkDnaElement(recipe));
            }
            else
            {
                if (existing != null || string.IsNullOrWhiteSpace(recipe.MaDNA))
                    recipe.MaDNA = GenerateNextDnaId();

                doc.Root?.Add(BuildDrinkDnaElement(recipe));
            }

            doc.Save(XMLFile.GetPath("CustomDrinks.xml"));
            return true;
        }

        public bool DeleteFromSecretMenu(string maDNA)
        {
            XDocument doc = EnsureXmlDocument();
            XElement existing = doc.Root?.Elements("CustomDrink")
                .FirstOrDefault(x => string.Equals(x.Attribute("maDNA")?.Value, maDNA, StringComparison.OrdinalIgnoreCase));
            if (existing == null) return false;
            existing.Remove();
            doc.Save(XMLFile.GetPath("CustomDrinks.xml"));
            return true;
        }

        public string PushRecipeToPosOrder(DrinkDnaRecipe recipe, int quantity = 1)
        {
            // 1. Đảm bảo công thức có mặt trong ThucUong.xml để đồng bộ hoàn toàn với hóa đơn & thống kê
            string maTU = string.IsNullOrWhiteSpace(recipe.MaDNA) ? GenerateNextDnaId() : recipe.MaDNA;
            if (maTU.Length > 10) maTU = maTU.Substring(0, 10);

            string tenHienThi = $"[Mix] {(string.IsNullOrWhiteSpace(recipe.TenCongThuc) ? recipe.Base.Name : recipe.TenCongThuc.Trim())} ({recipe.Size})";
            if (tenHienThi.Length > 98) tenHienThi = tenHienThi.Substring(0, 98);

            XmlDocument tuDoc = _xml.getXmlDocument("ThucUong.xml");
            XmlNode existingDrink = tuDoc.SelectSingleNode($"/ThucUongs/ThucUong[maTU='{maTU}']");
            string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Đỗ Thị Thùy Trang";

            if (existingDrink != null)
            {
                existingDrink["tenTU"].InnerText = tenHienThi;
                existingDrink["gia"].InnerText = recipe.GiaBan.ToString(CultureInfo.InvariantCulture);
                existingDrink["ngaySua"].InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
                existingDrink["nguoiSua"].InnerText = userName;
            }
            else
            {
                XmlElement node = tuDoc.CreateElement("ThucUong");
                node.AppendChild(CreateEl(tuDoc, "maTU", maTU));
                node.AppendChild(CreateEl(tuDoc, "tenTU", tenHienThi));
                node.AppendChild(CreateEl(tuDoc, "gia", recipe.GiaBan.ToString(CultureInfo.InvariantCulture)));
                node.AppendChild(CreateEl(tuDoc, "maDM", "DM010"));
                node.AppendChild(CreateEl(tuDoc, "ngayThem", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00")));
                node.AppendChild(CreateEl(tuDoc, "nguoiThem", userName));
                node.AppendChild(CreateEl(tuDoc, "ngaySua", "1900-01-01T00:00:00+07:00"));
                node.AppendChild(CreateEl(tuDoc, "nguoiSua", ""));
                node.AppendChild(CreateEl(tuDoc, "trangThai", ThucUong.TrangThaiConHang));
                tuDoc.DocumentElement.AppendChild(node);
            }
            _xml.SaveXmlDocument(tuDoc, "ThucUong.xml");
            _convertData.BackUpData();

            // 2. Lấy đơn hàng đang xử lý hoặc tạo đơn mới
            XDocument hdXDoc = XDocument.Load(XMLFile.GetPath("HoaDon.xml"));
            string latestMaHD = (string)hdXDoc.Descendants("maHD").LastOrDefault();
            HoaDon hdModel = new HoaDon();
            if (string.IsNullOrEmpty(latestMaHD) || !string.Equals(hdModel.GetTinhTrang(latestMaHD), "Đang xử lý", StringComparison.OrdinalIgnoreCase))
            {
                hdModel.Them();
                hdXDoc = XDocument.Load(XMLFile.GetPath("HoaDon.xml"));
                latestMaHD = (string)hdXDoc.Descendants("maHD").LastOrDefault();
            }

            // 3. Thêm vào ChiTietHoaDon.xml
            ChiTietHoaDon cthd = new ChiTietHoaDon();
            cthd.Them(maTU, Math.Max(1, quantity), latestMaHD);
            return latestMaHD;
        }

        public string ExportBaristaTicketHtml(DrinkDnaRecipe recipe, string outputHtmlPath)
        {
            string tempXml = Path.Combine(Path.GetTempPath(), $"DrinkDNA_{recipe.MaDNA}_{Guid.NewGuid():N}.xml");
            try
            {
                XDocument singleDoc = new XDocument(new XDeclaration("1.0", "utf-8", null), BuildDrinkDnaElement(recipe));
                singleDoc.Save(tempXml);

                string xsltPath = XMLFile.GetPath("Templates\\BaristaTicket.xslt");
                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xsltPath);
                xslt.Transform(tempXml, outputHtmlPath);
                return outputHtmlPath;
            }
            finally
            {
                if (File.Exists(tempXml))
                {
                    try { File.Delete(tempXml); } catch { }
                }
            }
        }

        public static Bitmap RenderLiveCupBitmap(DrinkDnaRecipe recipe, int width, int height)
        {
            Bitmap bmp = new Bitmap(Math.Max(width, 1), Math.Max(height, 1));
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(250, 247, 243));

                if (recipe.Base == null) recipe.Base = BaseCatalog[0];

                float scale = recipe.Size == "L" ? 1.08f : recipe.Size == "S" ? 0.84f : 0.96f;
                float cx = width / 2f;
                float cupTopY = height * 0.27f + (1f - scale) * 28f;
                float cupBottomY = height * 0.87f;
                float topHalfW = 54f * scale;
                float botHalfW = 38f * scale;

                // Soft shadow under cup
                using (Brush shadow = new SolidBrush(Color.FromArgb(30, 44, 30, 24)))
                {
                    g.FillEllipse(shadow, cx - botHalfW - 8, cupBottomY - 6, (botHalfW + 8) * 2, 16);
                }

                // Straw angled behind lid
                using (Pen strawPen = new Pen(Color.FromArgb(46, 125, 91), 7f))
                {
                    strawPen.StartCap = LineCap.Round;
                    strawPen.EndCap = LineCap.Round;
                    g.DrawLine(strawPen, cx + 12, cupTopY - 36, cx - 2, cupTopY + 35);
                }

                // Clip interior of cup
                PointF[] cupPoly =
                {
                    new PointF(cx - topHalfW, cupTopY),
                    new PointF(cx + topHalfW, cupTopY),
                    new PointF(cx + botHalfW, cupBottomY),
                    new PointF(cx - botHalfW, cupBottomY)
                };

                using (GraphicsPath cupPath = new GraphicsPath())
                {
                    cupPath.AddPolygon(cupPoly);
                    GraphicsState clipState = g.Save();
                    g.SetClip(cupPath);

                    // Liquid fill
                    bool hasCheese = recipe.Toppings.Any(t => t.Code == "KEM");
                    bool hasShot = recipe.Toppings.Any(t => t.Code == "SHOT");
                    bool hasOat = recipe.Toppings.Any(t => t.Code == "OAT");
                    bool hasDarkPearls = recipe.Toppings.Any(t => t.Code == "TCD");
                    bool hasWhitePearls = recipe.Toppings.Any(t => t.Code == "TC3Q");
                    bool hasCoconut = recipe.Toppings.Any(t => t.Code == "TDG");
                    bool hasAlmond = recipe.Toppings.Any(t => t.Code == "HNH");

                    float liquidTop = cupTopY + 12;
                    RectangleF liqRect = new RectangleF(cx - topHalfW - 4, liquidTop, (topHalfW + 4) * 2, cupBottomY - liquidTop + 4);
                    using (LinearGradientBrush liqBrush = new LinearGradientBrush(liqRect, recipe.Base.TopColor, recipe.Base.BottomColor, LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(liqBrush, liqRect);
                    }

                    // Oat milk creamy swirl layer
                    if (hasOat)
                    {
                        using (Brush oatBrush = new SolidBrush(Color.FromArgb(145, 248, 238, 218)))
                        {
                            g.FillEllipse(oatBrush, cx - topHalfW * 0.7f, cupTopY + (cupBottomY - cupTopY) * 0.42f, topHalfW * 1.4f, 28);
                        }
                    }

                    // Extra espresso dark float
                    if (hasShot)
                    {
                        using (Brush shotBrush = new SolidBrush(Color.FromArgb(185, 58, 28, 12)))
                        {
                            g.FillRectangle(shotBrush, cx - topHalfW, liquidTop + (hasCheese ? 16 : 0), topHalfW * 2, 18);
                        }
                    }

                    // Floating translucent ice cubes
                    int iceCount = recipe.MucDa == "Không đá" ? 0 : recipe.MucDa == "Ít đá" ? 2 : recipe.MucDa == "Nhiều đá" ? 6 : 4;
                    using (Brush iceFill = new SolidBrush(Color.FromArgb(120, 255, 255, 255)))
                    using (Pen icePen = new Pen(Color.FromArgb(175, 255, 255, 255), 1.2f))
                    {
                        for (int i = 0; i < iceCount; i++)
                        {
                            float ix = cx - 32 + (i % 3) * 24;
                            float iy = liquidTop + 20 + (i / 3) * 20;
                            g.FillRectangle(iceFill, ix, iy, 16, 15);
                            g.DrawRectangle(icePen, ix, iy, 16, 15);
                        }
                    }

                    // Bottom pearls / jellies
                    if (hasDarkPearls)
                    {
                        using (Brush pearl = new SolidBrush(Color.FromArgb(35, 22, 16)))
                        {
                            for (int i = 0; i < 8; i++)
                                g.FillEllipse(pearl, cx - botHalfW + 6 + (i % 4) * 16, cupBottomY - 14 - (i / 4) * 11, 11, 11);
                        }
                    }
                    if (hasWhitePearls)
                    {
                        using (Brush pearlW = new SolidBrush(Color.FromArgb(225, 255, 250, 238)))
                        {
                            for (int i = 0; i < 6; i++)
                                g.FillEllipse(pearlW, cx - botHalfW + 10 + (i % 3) * 18, cupBottomY - 22 - (i / 3) * 11, 10, 10);
                        }
                    }
                    if (hasCoconut)
                    {
                        using (Brush coco = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
                        {
                            for (int i = 0; i < 5; i++)
                                g.FillRectangle(coco, cx - botHalfW + 12 + i * 12, cupBottomY - 26, 9, 9);
                        }
                    }

                    // Cheese foam crown
                    if (hasCheese)
                    {
                        using (Brush foam = new SolidBrush(Color.FromArgb(252, 246, 228)))
                        {
                            g.FillRectangle(foam, cx - topHalfW, cupTopY, topHalfW * 2, 26);
                        }
                    }

                    // Almond flakes
                    if (hasAlmond)
                    {
                        using (Brush alm = new SolidBrush(Color.FromArgb(196, 140, 74)))
                        {
                            for (int i = 0; i < 6; i++)
                                g.FillEllipse(alm, cx - 30 + i * 11, cupTopY + 6 + (i % 2) * 5, 9, 4);
                        }
                    }

                    g.Restore(clipState);

                    // Cup glass border & specular highlight
                    using (Pen cupBorder = new Pen(Color.FromArgb(180, 140, 110), 2f))
                        g.DrawPath(cupBorder, cupPath);
                    using (Pen gloss = new Pen(Color.FromArgb(110, 255, 255, 255), 3f))
                        g.DrawLine(gloss, cx - topHalfW + 10, cupTopY + 12, cx - botHalfW + 8, cupBottomY - 14);
                }

                // Dome lid rim
                using (Brush lid = new SolidBrush(Color.FromArgb(235, 226, 214)))
                using (Pen lidPen = new Pen(Color.FromArgb(165, 130, 105), 1.6f))
                {
                    g.FillRectangle(lid, cx - topHalfW - 6, cupTopY - 8, (topHalfW + 6) * 2, 10);
                    g.DrawRectangle(lidPen, cx - topHalfW - 6, cupTopY - 8, (topHalfW + 6) * 2, 10);
                }

                // Size & DNA badge in top corners
                using (Brush badgeBg = new SolidBrush(ThemeHelper.SidebarDark))
                using (Font badgeFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (Brush gold = new SolidBrush(ThemeHelper.SidebarActive))
                {
                    g.FillRectangle(badgeBg, 10, 10, 56, 22);
                    g.DrawString($"SIZE {recipe.Size}", badgeFont, gold, 15, 13);
                }

                using (Font footFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (Brush muted = new SolidBrush(ThemeHelper.TextMuted))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString($"{recipe.Base.Name} · Đường {recipe.MucDuong} · {recipe.MucDa}",
                        footFont, muted, new RectangleF(4, height - 22, width - 8, 18), sf);
                }
            }
            return bmp;
        }

        private static XmlElement CreateEl(XmlDocument doc, string name, string value)
        {
            XmlElement el = doc.CreateElement(name);
            el.InnerText = value ?? "";
            return el;
        }
    }
}
