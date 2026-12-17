<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Báo Cáo Hóa Đơn - AT.206 Coffee</title>
        <style>
          body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #F7F3EE; color: #2C1E18; margin: 0; padding: 32px; }
          .container { max-width: 1000px; margin: 0 auto; background: #fff; border-radius: 12px; box-shadow: 0 10px 30px rgba(44,30,24,0.08); overflow: hidden; }
          .header { background: linear-gradient(135deg, #1F1612, #6F4E37); color: #FAF3E8; padding: 28px 36px; text-align: center; }
          .header h1 { margin: 0; font-size: 26px; letter-spacing: 1.5px; }
          .header p { margin: 6px 0 0; color: #E8C9A0; font-size: 14px; }
          .summary { display: flex; justify-content: space-between; padding: 18px 36px; background: #FAF7F3; border-bottom: 1px solid #ECE5DD; font-size: 14px; }
          .content { padding: 24px 36px; }
          table { width: 100%; border-collapse: collapse; }
          th { background: #3B2820; color: #fff; text-align: left; padding: 11px 12px; font-size: 12.5px; text-transform: uppercase; }
          td { padding: 10px 12px; border-bottom: 1px solid #ECE5DD; font-size: 13.5px; }
          tr:nth-child(even) { background: #FAF7F3; }
          .status { display: inline-block; padding: 3px 10px; border-radius: 99px; font-size: 12px; font-weight: 600; background: #E6F4EE; color: #2E7D5B; }
          .footer { text-align: center; padding: 16px; background: #FAF7F3; color: #78685E; font-size: 12px; border-top: 1px solid #ECE5DD; }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <h1>BÁO CÁO DANH SÁCH HÓA ĐƠN</h1>
            <p>AT.206 Coffee · CHUYỂN ĐỔI XML → HTML BẰNG XSLT</p>
          </div>
          <div class="summary">
            <div><strong>Tổng số hóa đơn:</strong> <xsl:value-of select="count(HoaDons/HoaDon)" /> đơn</div>
            <div><strong>Đơn hoàn thành:</strong> <xsl:value-of select="count(HoaDons/HoaDon[tinhTrang='Hoàn thành'])" /> đơn</div>
            <div><strong>Đang xử lý / giao:</strong> <xsl:value-of select="count(HoaDons/HoaDon[tinhTrang!='Hoàn thành'])" /> đơn</div>
          </div>
          <div class="content">
            <table>
              <thead>
                <tr>
                  <th>STT</th>
                  <th>Mã HĐ</th>
                  <th>Ngày tạo</th>
                  <th>Mã NV</th>
                  <th>Ghi chú</th>
                  <th>Trạng thái</th>
                  <th>Người lập</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="HoaDons/HoaDon">
                  <tr>
                    <td><xsl:value-of select="position()" /></td>
                    <td><strong><xsl:value-of select="maHD" /></strong></td>
                    <td><xsl:value-of select="substring(ngaytao, 1, 19)" /></td>
                    <td><xsl:value-of select="maUser" /></td>
                    <td><xsl:value-of select="ghiChu" /></td>
                    <td><span class="status"><xsl:value-of select="tinhTrang" /></span></td>
                    <td><xsl:value-of select="nguoiThem" /></td>
                  </tr>
                </xsl:for-each>
              </tbody>
            </table>
          </div>
          <div class="footer">
            48 Cao Thắng, Thanh Bình, Hải Châu, Đà Nẵng · Xuất từ HoaDon.xml bằng XslCompiledTransform
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
