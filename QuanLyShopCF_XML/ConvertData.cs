using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace QuanLyShopCF_XML
{
    internal class ConvertData
    {
        private string _connectionString;
        private static bool? _sqlAvailableCache;
        private static DateTime _lastCheckUtc = DateTime.MinValue;

        public string ConnectionString
        {
            get => _connectionString;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _connectionString = value;
                    _sqlAvailableCache = null;
                }
            }
        }

        public ConvertData(string customConnectionString = null)
        {
            string configured = ConfigurationManager.ConnectionStrings["QuanLiCafeDB"]?.ConnectionString;
            _connectionString = !string.IsNullOrWhiteSpace(customConnectionString)
                ? customConnectionString
                : string.IsNullOrWhiteSpace(configured)
                    ? @"Data Source=.;Initial Catalog=QUANLICAFE;Integrated Security=True;Connect Timeout=5"
                    : configured;
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public void RestoreData()
        {
            TryRestoreData(out _);
        }

        public bool TryRestoreData(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    RestoreData(conn, "SELECT * FROM Users", "Users");
                    RestoreData(conn, "SELECT * FROM DanhMucThucUong", "DanhMucThucUong");
                    RestoreData(conn, "SELECT * FROM ThucUong", "ThucUong");
                    RestoreData(conn, "SELECT * FROM HoaDon", "HoaDon");
                    RestoreData(conn, "SELECT * FROM ChiTietHoaDon", "ChiTietHoaDon");
                }
                _sqlAvailableCache = true;
                _lastCheckUtc = DateTime.UtcNow;
                return true;
            }
            catch (Exception ex)
            {
                _sqlAvailableCache = false;
                _lastCheckUtc = DateTime.UtcNow;
                errorMessage = ex.Message;
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        public void RestoreData(string query, string xmlName)
        {
            try
            {
                using (SqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    RestoreData(conn, query, xmlName);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        private void RestoreData(SqlConnection conn, string query, string xmlName)
        {
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataSet ds = new DataSet();
                da.Fill(ds, xmlName);
                ds.DataSetName = xmlName + "s";
                ds.WriteXml(XMLFile.GetPath(xmlName + ".xml"));
            }
        }

        public void BackUpData()
        {
            if (_sqlAvailableCache == false && (DateTime.UtcNow - _lastCheckUtc).TotalSeconds < 60)
            {
                return;
            }

            Task.Run(() => TryBackUpData(out _));
        }

        public bool TryBackUpData(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            DeleteData(conn, tran, "ChiTietHoaDon");
                            DeleteData(conn, tran, "HoaDon");
                            DeleteData(conn, tran, "ThucUong");
                            DeleteData(conn, tran, "DanhMucThucUong");
                            DeleteData(conn, tran, "Users");

                            InsertData(conn, tran, "Users");
                            InsertData(conn, tran, "DanhMucThucUong");
                            InsertData(conn, tran, "ThucUong");
                            InsertData(conn, tran, "HoaDon");
                            InsertData(conn, tran, "ChiTietHoaDon");

                            tran.Commit();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
                _sqlAvailableCache = true;
                _lastCheckUtc = DateTime.UtcNow;
                return true;
            }
            catch (Exception ex)
            {
                _sqlAvailableCache = false;
                _lastCheckUtc = DateTime.UtcNow;
                errorMessage = ex.Message;
                Console.WriteLine($"Lỗi sao lưu dữ liệu: {ex.Message}");
                return false;
            }
        }

        private void InsertData(SqlConnection conn, SqlTransaction tran, string tableName)
        {
            XDocument xDoc = XDocument.Load(XMLFile.GetPath(tableName + ".xml"));

            foreach (XElement row in xDoc.Descendants(tableName))
            {
                List<string> columns = new List<string>();
                List<string> paramNames = new List<string>();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.Transaction = tran;

                    int idx = 0;
                    foreach (XElement element in row.Elements())
                    {
                        string colName = element.Name.LocalName;
                        string paramName = "@p" + idx++;
                        columns.Add("[" + colName + "]");
                        paramNames.Add(paramName);

                        string raw = element.Value;
                        if (colName.ToLowerInvariant().Contains("ngay"))
                        {
                            if (!string.IsNullOrWhiteSpace(raw) && XMLFile.TryParseXmlDate(raw, out DateTime parsed))
                                cmd.Parameters.AddWithValue(paramName, parsed);
                            else
                                cmd.Parameters.AddWithValue(paramName, DBNull.Value);
                        }
                        else if (colName.Equals("gia", StringComparison.OrdinalIgnoreCase))
                        {
                            if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal giaVal))
                                cmd.Parameters.AddWithValue(paramName, giaVal);
                            else
                                cmd.Parameters.AddWithValue(paramName, 0m);
                        }
                        else if (colName.Equals("soluong", StringComparison.OrdinalIgnoreCase))
                        {
                            if (int.TryParse(raw, out int slVal))
                                cmd.Parameters.AddWithValue(paramName, slVal);
                            else
                                cmd.Parameters.AddWithValue(paramName, 0);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue(paramName, raw ?? string.Empty);
                        }
                    }

                    if (columns.Count > 0)
                    {
                        cmd.CommandText = $"INSERT INTO [{tableName}] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", paramNames)})";
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void DeleteData(SqlConnection conn, SqlTransaction tran, string tableName)
        {
            using (SqlCommand deleteCommand = new SqlCommand("DELETE FROM [" + tableName + "]", conn, tran))
            {
                deleteCommand.ExecuteNonQuery();
            }
        }
    }
}
