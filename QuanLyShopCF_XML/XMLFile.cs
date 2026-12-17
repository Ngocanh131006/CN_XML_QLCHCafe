using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace QuanLyShopCF_XML
{
    internal class XMLFile
    {
        public static string GetPath(string fileName)
        {
            if (Path.IsPathRooted(fileName))
                return fileName;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        internal XmlDocument getXmlDocument(string v)
        {
            XmlDocument Xd = new XmlDocument();
            Xd.Load(GetPath(v));
            return Xd;
        }

        internal void SaveXmlDocument(XmlDocument doc, string v)
        {
            doc.Save(GetPath(v));
        }

        public static bool TryParseXmlDate(string text, out DateTime result)
        {
            result = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string[] formats = new[]
            {
                "yyyy-MM-ddTHH:mm:ss.fffzzz",
                "yyyy-MM-ddTHH:mm:sszzz",
                "yyyy-MM-ddTHH:mm:ss.fffK",
                "yyyy-MM-ddTHH:mm:ssK",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-dd",
                "dd/MM/yyyy HH:mm:ss",
                "dd/MM/yyyy h:mm:ss tt",
                "dd/MM/yyyy",
                "M/d/yyyy h:mm:ss tt",
                "M/d/yyyy HH:mm:ss",
                "M/d/yyyy"
            };

            if (DateTime.TryParseExact(text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
                return true;

            if (DateTime.TryParse(text.Trim(), CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.None, out result))
                return true;

            return DateTime.TryParse(text.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.None, out result);
        }

        public static string FormatVnd(double amount)
        {
            return ((long)Math.Round(amount)).ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " VNĐ";
        }

        public static string FormatVnd(decimal amount)
        {
            return ((long)Math.Round(amount)).ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " VNĐ";
        }
    }
}
