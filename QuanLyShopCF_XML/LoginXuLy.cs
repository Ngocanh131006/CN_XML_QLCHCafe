using System.Xml;

namespace QuanLyShopCF_XML
{
    internal class LoginXuLy
    {
        private readonly XMLFile XmlFile = new XMLFile();

        public XmlNode DangNhap(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            string safeUser = userName.Replace("'", "");
            XmlDocument XDoc = XmlFile.getXmlDocument("Users.xml");
            XmlNode userNode = XDoc.SelectSingleNode("/Userss/Users[tenDN='" + safeUser + "']");

            if (userNode != null)
            {
                if (userNode["matkhau"] != null && userNode["matkhau"].InnerText.Equals(password))
                {
                    return userNode;
                }
            }

            return null;
        }
    }
}
