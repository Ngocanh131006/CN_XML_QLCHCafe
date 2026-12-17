<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:template match="/">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Thực Đơn - AT.206 Coffee</title>
        <style>
          body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #F7F3EE; color: #2C1E18; margin: 0; padding: 32px; }
          .container { max-width: 900px; margin: 0 auto; background: #fff; border-radius: 12px; box-shadow: 0 10px 30px rgba(44,30,24,0.08); overflow: hidden; }
          .header { background: linear-gradient(135deg, #1F1612, #6F4E37); color: #FAF3E8; padding: 28px 36px; text-align: center; }
          .header h1 { margin: 0; font-size: 28px; letter-spacing: 2px; }
          .header p { margin: 6px 0 0; color: #E8C9A0; font-size: 14px; }
          .content { padding: 28px 36px; }
          table { width: 100%; border-collapse: collapse; margin-top: 12px; }
          th { background: #3B2820; color: #fff; text-align: left; padding: 12px 14px; font-size: 13px; text-transform: uppercase; letter-spacing: 0.5px; }
          td { padding: 11px 14px; border-bottom: 1px solid #ECE5DD; font-size: 14px; }
          tr:nth-child(even) { background: #FAF7F3; }
          .price { font-weight: 700; color: #6F4E37; text-align: right; }
          .badge { display: inline-block; background: #F2E6D8; color: #6F4E37; padding: 3px 10px; border-radius: 99px; font-size: 12px; font-weight: 600; }
          .status-ok { display: inline-block; background: #E6F4EE; color: #2E7D5B; padding: 3px 10px; border-radius: 99px; font-size: 12px; font-weight: 600; }
          .status-lock { display: inline-block; background: #FDE8E8; color: #B91C1C; padding: 3px 10px; border-radius: 99px; font-size: 12px; font-weight: 600; }
          tr.locked td { color: #9A8B82; }
          tr.locked td.price { text-decoration: line-through; color: #9A8B82; }
          .footer { text-align: center; padding: 18px; background: #FAF7F3; color: #78685E; font-size: 12px; border-top: 1px solid #ECE5DD; }
        </style>
      </head>
      <body>
        <div class="container">
          <div class="header">
            <h1>AT.206 Coffee</h1>
            <p>THỰC ĐƠN THỨC UỐNG CHÍNH THỨC · XUẤT TỰ ĐỘNG BẰNG XSLT</p>
          </div>
          <div class="content">
            <table>
              <thead>
                <tr>
                  <th>STT</th>
                  <th>Mã món</th>
                  <th>Tên thức uống</th>
                  <th>Mã danh mục</th>
                  <th>Trạng thái</th>
                  <th style="text-align:right;">Đơn giá</th>
                </tr>
              </thead>
              <tbody>
                <xsl:for-each select="ThucUongs/ThucUong">
                  <xsl:sort select="maDM" />
                  <tr>
                    <xsl:if test="trangThai='Hết nguyên liệu'">
                      <xsl:attribute name="class">locked</xsl:attribute>
                    </xsl:if>
                    <td><xsl:value-of select="position()" /></td>
                    <td><strong><xsl:value-of select="maTU" /></strong></td>
                    <td><xsl:value-of select="tenTU" /></td>
                    <td><span class="badge"><xsl:value-of select="maDM" /></span></td>
                    <td>
                      <xsl:choose>
                        <xsl:when test="trangThai='Hết nguyên liệu'">
                          <span class="status-lock">Hết nguyên liệu</span>
                        </xsl:when>
                        <xsl:otherwise>
                          <span class="status-ok">Còn hàng</span>
                        </xsl:otherwise>
                      </xsl:choose>
                    </td>
                    <td class="price"><xsl:value-of select="format-number(gia, '#,##0')" /> VNĐ</td>
                  </tr>
                </xsl:for-each>
              </tbody>
            </table>
          </div>
          <div class="footer">
            48 Cao Thắng, Thanh Bình, Hải Châu, Đà Nẵng · ĐT: 0836511567 · Chuyển đổi từ ThucUong.xml bằng XSLT 1.0
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
