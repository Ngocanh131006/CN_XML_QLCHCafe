using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Xsl;

namespace QuanLyShopCF_XML
{
    internal class XsdValidationResult
    {
        public string XmlFile { get; set; }
        public string XsdFile { get; set; }
        public bool IsValid { get; set; }
        public int RecordCount { get; set; }
        public List<string> Errors { get; } = new List<string>();
    }

    internal class XmlToolsService
    {
        public static readonly (string XmlName, string XsdName, string RecordXPath)[] XmlEntities =
        {
            ("Users.xml", "Schemas\\Users.xsd", "/Userss/Users"),
            ("DanhMucThucUong.xml", "Schemas\\DanhMucThucUong.xsd", "/DanhMucThucUongs/DanhMucThucUong"),
            ("ThucUong.xml", "Schemas\\ThucUong.xsd", "/ThucUongs/ThucUong"),
            ("HoaDon.xml", "Schemas\\HoaDon.xsd", "/HoaDons/HoaDon"),
            ("ChiTietHoaDon.xml", "Schemas\\ChiTietHoaDon.xsd", "/ChiTietHoaDons/ChiTietHoaDon"),
            ("CustomDrinks.xml", "Schemas\\CustomDrinks.xsd", "/CustomDrinks/CustomDrink")
        };

        public List<XsdValidationResult> ValidateAllXmlFiles()
        {
            List<XsdValidationResult> results = new List<XsdValidationResult>();
            foreach (var item in XmlEntities)
            {
                results.Add(ValidateXmlAgainstXsd(item.XmlName, item.XsdName, item.RecordXPath));
            }
            return results;
        }

        public XsdValidationResult ValidateXmlAgainstXsd(string xmlFileName, string xsdRelativePath, string recordXPath)
        {
            XsdValidationResult result = new XsdValidationResult
            {
                XmlFile = xmlFileName,
                XsdFile = xsdRelativePath,
                IsValid = true
            };

            string xmlPath = XMLFile.GetPath(xmlFileName);
            string xsdPath = XMLFile.GetPath(xsdRelativePath);

            if (!File.Exists(xmlPath))
            {
                result.IsValid = false;
                result.Errors.Add("Không tìm thấy file XML: " + xmlPath);
                return result;
            }

            if (!File.Exists(xsdPath))
            {
                result.IsValid = false;
                result.Errors.Add("Không tìm thấy file XSD: " + xsdPath);
                return result;
            }

            try
            {
                XmlSchemaSet schemas = new XmlSchemaSet();
                schemas.Add("", xsdPath);

                XmlDocument doc = new XmlDocument();
                doc.Schemas = schemas;
                doc.Load(xmlPath);

                doc.Validate((sender, e) =>
                {
                    result.IsValid = false;
                    result.Errors.Add($"{e.Severity}: {e.Message}");
                });

                XmlNodeList nodes = doc.SelectNodes(recordXPath);
                result.RecordCount = nodes?.Count ?? 0;
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Errors.Add("Lỗi phân tích XML/XSD: " + ex.Message);
            }

            return result;
        }

        public string TransformXmlToHtml(string xmlFileName, string xsltRelativePath, string outputHtmlPath)
        {
            string xmlPath = XMLFile.GetPath(xmlFileName);
            string xsltPath = XMLFile.GetPath(xsltRelativePath);

            if (!File.Exists(xmlPath))
                throw new FileNotFoundException("Không tìm thấy file XML.", xmlPath);
            if (!File.Exists(xsltPath))
                throw new FileNotFoundException("Không tìm thấy file XSLT.", xsltPath);

            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);
            xslt.Transform(xmlPath, outputHtmlPath);
            return outputHtmlPath;
        }

        public DataTable ExecuteXPathQuery(string xmlFileName, string xpathExpression, out int matchCount)
        {
            DataTable dt = new DataTable();
            matchCount = 0;

            XmlDocument doc = new XmlDocument();
            doc.Load(XMLFile.GetPath(xmlFileName));

            XmlNodeList nodes = doc.SelectNodes(xpathExpression);
            if (nodes == null || nodes.Count == 0)
                return dt;

            matchCount = nodes.Count;
            bool hasChildElements = false;
            foreach (XmlNode n in nodes)
            {
                foreach (XmlNode child in n.ChildNodes)
                {
                    if (child.NodeType == XmlNodeType.Element)
                    {
                        hasChildElements = true;
                        if (!dt.Columns.Contains(child.Name))
                            dt.Columns.Add(child.Name);
                    }
                }
            }

            if (hasChildElements)
            {
                foreach (XmlNode n in nodes)
                {
                    DataRow row = dt.NewRow();
                    foreach (DataColumn col in dt.Columns)
                    {
                        row[col.ColumnName] = n.SelectSingleNode(col.ColumnName)?.InnerText ?? "";
                    }
                    dt.Rows.Add(row);
                }
            }
            else
            {
                dt.Columns.Add("NodeName");
                dt.Columns.Add("Value");
                foreach (XmlNode n in nodes)
                {
                    dt.Rows.Add(n.Name, n.InnerText);
                }
            }

            return dt;
        }
    }
}
