<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:template match="/CustomDrink">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Phiếu Pha Chế Barista - <xsl:value-of select="@maDNA" /></title>
        <style>
          body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #F7F3EE; color: #2C1E18; margin: 0; padding: 28px; display: flex; justify-content: center; }
          .ticket { width: 460px; background: #fff; border-radius: 14px; box-shadow: 0 12px 32px rgba(31,22,18,0.14); overflow: hidden; border: 2px dashed #C88A4B; }
          .head { background: linear-gradient(135deg, #1F1612, #6F4E37); color: #FAF3E8; padding: 22px 24px; text-align: center; }
          .head .badge { display: inline-block; background: #C88A4B; color: #1F1612; padding: 4px 12px; border-radius: 99px; font-weight: 800; font-size: 12px; letter-spacing: 1px; }
          .head h1 { margin: 10px 0 4px; font-size: 20px; }
          .head p { margin: 0; color: #E8C9A0; font-size: 13px; }
          .body { padding: 20px 24px; }
          .meta { display: flex; justify-content: space-between; font-size: 13px; color: #78685E; border-bottom: 1px dashed #E8DFD5; padding-bottom: 12px; margin-bottom: 14px; }
          .step { background: #FAF7F3; border-left: 4px solid #6F4E37; padding: 10px 14px; margin-bottom: 10px; border-radius: 6px; }
          .step h3 { margin: 0 0 6px; font-size: 13px; color: #6F4E37; text-transform: uppercase; }
          .pill-row { display: flex; gap: 8px; flex-wrap: wrap; }
          .pill { background: #fff; border: 1px solid #DFD3C5; padding: 4px 10px; border-radius: 99px; font-size: 13px; font-weight: 600; }
          ul.toppings { list-style: none; padding: 0; margin: 4px 0 0; }
          ul.toppings li { padding: 5px 0; border-bottom: 1px dotted #E8DFD5; display: flex; justify-content: space-between; font-size: 13.5px; }
          .nutrition { display: flex; gap: 12px; margin-top: 12px; }
          .nut-box { flex: 1; background: #F7F3EE; padding: 10px; border-radius: 8px; text-align: center; }
          .nut-box .val { font-size: 18px; font-weight: 800; color: #2C1E18; }
          .nut-box .lbl { font-size: 11px; color: #78685E; text-transform: uppercase; }
          .warn { margin-top: 10px; background: #FFF4E5; border: 1px solid #F5C26B; color: #9A5B13; padding: 8px 12px; border-radius: 8px; font-size: 12.5px; font-weight: 600; }
          .price-bar { margin-top: 16px; background: #2E7D5B; color: #fff; padding: 12px 16px; border-radius: 8px; display: flex; justify-content: space-between; align-items: center; font-weight: 700; font-size: 16px; }
          .foot { text-align: center; padding: 12px; background: #FAF7F3; font-size: 11.5px; color: #78685E; border-top: 1px solid #ECE5DD; }
        </style>
      </head>
      <body>
        <div class="ticket">
          <div class="head">
            <span class="badge">PHIẾU PHA CHẾ · <xsl:value-of select="@maDNA" /></span>
            <h1><xsl:value-of select="TenCongThuc" /></h1>
            <p>Khách hàng: <xsl:value-of select="KhachHang" /></p>
          </div>
          <div class="body">
            <div class="meta">
              <span><strong>Quán:</strong> AT.206 Coffee</span>
              <span><strong>Lúc:</strong> <xsl:value-of select="substring(NgayTao, 1, 19)" /></span>
            </div>

            <div class="step">
              <h3>Bước 1 · Món gốc</h3>
              <div><strong><xsl:value-of select="Nen/TenBase" /></strong> (Mã: <xsl:value-of select="Nen/@maBase" />)</div>
            </div>

            <div class="step">
              <h3>Bước 2 · Kích cỡ · Đường · Đá</h3>
              <div class="pill-row">
                <span class="pill">Size: <xsl:value-of select="TuyChinh/Size" /></span>
                <span class="pill">Đường: <xsl:value-of select="TuyChinh/MucDuong" /></span>
                <span class="pill">Đá: <xsl:value-of select="TuyChinh/MucDa" /></span>
              </div>
            </div>

            <div class="step">
              <h3>Bước 3 · Danh sách Topping</h3>
              <xsl:choose>
                <xsl:when test="count(Toppings/Topping) &gt; 0">
                  <ul class="toppings">
                    <xsl:for-each select="Toppings/Topping">
                      <li>
                        <span>☑ <xsl:value-of select="." /></span>
                        <span>+<xsl:value-of select="format-number(@gia, '#,##0')" />đ</span>
                      </li>
                    </xsl:for-each>
                  </ul>
                </xsl:when>
                <xsl:otherwise>
                  <div><em>Không thêm topping</em></div>
                </xsl:otherwise>
              </xsl:choose>
            </div>

            <div class="nutrition">
              <div class="nut-box">
                <div class="val"><xsl:value-of select="DinhDuong/TongCalo" /> kcal</div>
                <div class="lbl">Năng lượng</div>
              </div>
              <div class="nut-box">
                <div class="val"><xsl:value-of select="DinhDuong/TongCaffeine" /> mg</div>
                <div class="lbl">Caffeine</div>
              </div>
            </div>

            <div class="warn">
              ⚡ <xsl:value-of select="DinhDuong/CanhBao" />
            </div>

            <div class="price-bar">
              <span>GIÁ BÁN NIÊM YẾT</span>
              <span><xsl:value-of select="format-number(GiaBan, '#,##0')" /> VNĐ</span>
            </div>
          </div>
          <div class="foot">
            Phiếu pha chế xuất tự động từ tệp CustomDrinks.xml bằng XSLT
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
