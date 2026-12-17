using QuanLyShopCF_XML.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    public partial class CustomDrinkBuilder : Form
    {
        private readonly Home _home;
        private readonly CustomDrinkModel _model = new CustomDrinkModel();
        private List<DrinkDnaRecipe> _secretList = new List<DrinkDnaRecipe>();
        private string _currentDnaId;
        private string _latestXmlText = "";
        private bool _suppressUpdate = false;

        public CustomDrinkBuilder() : this(null)
        {
        }

        public CustomDrinkBuilder(Home home)
        {
            InitializeComponent();
            _home = home;

            ThemeHelper.StyleCard(panelBuilderCard);
            ThemeHelper.StyleCard(panelPreviewCard);
            ThemeHelper.StyleCard(panelSecretCard);
            ThemeHelper.StyleGrid(dgvSecretMenu);

            ThemeHelper.StyleOutlineButton(btnViewXml, ThemeHelper.AccentBlue);
            ThemeHelper.StyleOutlineButton(btnResetDna, ThemeHelper.PrimaryCoffee);
            ThemeHelper.StyleButton(btnPushToPos, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btnSaveSecret, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleOutlineButton(btnExportTicket, ThemeHelper.AccentBlue);
            ThemeHelper.StyleButton(btnLoadSecret, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btnDeleteSecret, ThemeHelper.DangerCoral, Color.White);
        }

        private void CustomDrinkBuilder_Load(object sender, EventArgs e)
        {
            _suppressUpdate = true;

            cbbBase.Items.Clear();
            foreach (var b in CustomDrinkModel.BaseCatalog)
                cbbBase.Items.Add(b);
            cbbBase.SelectedIndex = 0;

            cbbSize.Items.Clear();
            cbbSize.Items.AddRange(CustomDrinkModel.SizeOptions);
            cbbSize.SelectedIndex = 1; // M

            cbbDuong.Items.Clear();
            cbbDuong.Items.AddRange(CustomDrinkModel.SugarOptions);
            cbbDuong.SelectedIndex = 2; // 50%

            cbbDa.Items.Clear();
            cbbDa.Items.AddRange(CustomDrinkModel.IceOptions);
            cbbDa.SelectedIndex = 2; // Vừa đá

            clbToppings.Items.Clear();
            foreach (var t in CustomDrinkModel.ToppingCatalog)
                clbToppings.Items.Add(t);

            ResetForNewRecipe();
            _suppressUpdate = false;

            LoadSecretMenuGrid();
            RefreshLivePreview();
        }

        private void ResetForNewRecipe()
        {
            _suppressUpdate = true;
            _currentDnaId = _model.GenerateNextDnaId();
            lblDnaBadge.Text = "Mã: " + _currentDnaId;
            txtTenCongThuc.Text = "Espresso vị riêng";
            txtKhachHang.Text = "Khách lẻ";
            if (cbbBase.Items.Count > 0) cbbBase.SelectedIndex = 0;
            if (cbbSize.Items.Count > 1) cbbSize.SelectedIndex = 1;
            if (cbbDuong.Items.Count > 2) cbbDuong.SelectedIndex = 2;
            if (cbbDa.Items.Count > 2) cbbDa.SelectedIndex = 2;
            for (int i = 0; i < clbToppings.Items.Count; i++)
                clbToppings.SetItemChecked(i, false);
            _suppressUpdate = false;
        }

        private DrinkDnaRecipe BuildCurrentRecipe(int? toggleIndex = null, CheckState? toggleNewState = null)
        {
            DrinkBaseOption selectedBase = cbbBase.SelectedItem as DrinkBaseOption ?? CustomDrinkModel.BaseCatalog[0];
            var toppings = new List<DrinkToppingOption>();
            for (int i = 0; i < clbToppings.Items.Count; i++)
            {
                bool isChecked = toggleIndex.HasValue && i == toggleIndex.Value
                    ? toggleNewState == CheckState.Checked
                    : clbToppings.GetItemChecked(i);

                if (isChecked && clbToppings.Items[i] is DrinkToppingOption opt)
                    toppings.Add(opt);
            }

            DrinkDnaRecipe recipe = new DrinkDnaRecipe
            {
                MaDNA = string.IsNullOrEmpty(_currentDnaId) ? _model.GenerateNextDnaId() : _currentDnaId,
                TenCongThuc = string.IsNullOrWhiteSpace(txtTenCongThuc.Text) ? $"{selectedBase.Name} tự chọn" : txtTenCongThuc.Text.Trim(),
                KhachHang = string.IsNullOrWhiteSpace(txtKhachHang.Text) ? "Khách lẻ" : txtKhachHang.Text.Trim(),
                NgayTao = DateTime.Now,
                Base = selectedBase,
                Size = cbbSize.SelectedItem?.ToString() ?? "M",
                MucDuong = cbbDuong.SelectedItem?.ToString() ?? "50%",
                MucDa = cbbDa.SelectedItem?.ToString() ?? "Vừa đá",
                Toppings = toppings
            };

            CustomDrinkModel.CalculateMetrics(recipe);
            return recipe;
        }

        private void RefreshLivePreview(int? toggleIndex = null, CheckState? toggleNewState = null)
        {
            if (_suppressUpdate) return;

            DrinkDnaRecipe recipe = BuildCurrentRecipe(toggleIndex, toggleNewState);

            // 1. Hình minh họa ly nước
            Image oldImg = picCupPreview.Image;
            picCupPreview.Image = CustomDrinkModel.RenderLiveCupBitmap(recipe, 284, 178);
            oldImg?.Dispose();

            // 2. Giá bán
            lblLivePrice.Text = XMLFile.FormatVnd(recipe.GiaBan);

            // 3. Tóm tắt dễ hiểu bằng tiếng Việt
            string toppingText = recipe.Toppings.Count > 0
                ? string.Join(", ", recipe.Toppings.Select(t => t.Name))
                : "Không thêm";
            lblSummaryText.Text =
                $"Món gốc: {recipe.Base.Name}  ·  Cỡ {recipe.Size}\n" +
                $"Đường: {recipe.MucDuong}  ·  Đá: {recipe.MucDa}\n" +
                $"Topping: {toppingText}";

            // 4. Thanh Calo (thang tối đa 500 kcal)
            lblCaloVal.Text = $"Năng lượng (Calo): {recipe.TongCalo} kcal";
            int caloWidth = Math.Min(panelCaloTrack.Width, Math.Max(8, (int)(panelCaloTrack.Width * Math.Min(1.0, recipe.TongCalo / 500.0))));
            panelCaloFill.Width = caloWidth;
            panelCaloFill.BackColor = recipe.TongCalo < 220
                ? ThemeHelper.AccentMatcha
                : recipe.TongCalo < 350 ? ThemeHelper.AccentAmber : ThemeHelper.DangerCoral;

            // 5. Thanh Caffeine (thang tối đa 200 mg)
            lblCaffVal.Text = $"Lượng Caffeine: {recipe.TongCaffeine} mg";
            int caffWidth = recipe.TongCaffeine == 0
                ? 6
                : Math.Min(panelCaffTrack.Width, Math.Max(12, (int)(panelCaffTrack.Width * Math.Min(1.0, recipe.TongCaffeine / 200.0))));
            panelCaffFill.Width = caffWidth;
            panelCaffFill.BackColor = recipe.TongCaffeine < 80
                ? ThemeHelper.AccentMatcha
                : recipe.TongCaffeine < 120 ? ThemeHelper.AccentAmber : ThemeHelper.DangerCoral;

            // 6. Ghi chú sức khỏe
            lblWarning.Text = recipe.CanhBao;
            if (recipe.TongCaffeine >= 120)
            {
                lblWarning.BackColor = Color.FromArgb(253, 232, 232);
                lblWarning.ForeColor = Color.FromArgb(166, 30, 30);
            }
            else if (recipe.TongCalo >= 360)
            {
                lblWarning.BackColor = Color.FromArgb(255, 244, 229);
                lblWarning.ForeColor = Color.FromArgb(154, 91, 19);
            }
            else
            {
                lblWarning.BackColor = Color.FromArgb(230, 244, 238);
                lblWarning.ForeColor = Color.FromArgb(30, 96, 68);
            }

            // 7. Cập nhật sẵn chuỗi XML để mở xem khi cần
            _latestXmlText = CustomDrinkModel.BuildDrinkDnaElement(recipe).ToString();
        }

        private void LoadSecretMenuGrid(string keyword = "")
        {
            _secretList = _model.LoadSecretMenu(keyword);
            dgvSecretMenu.Rows.Clear();
            dgvSecretMenu.Columns.Clear();
            dgvSecretMenu.Columns.Add("maDNA", "Mã");
            dgvSecretMenu.Columns.Add("ten", "Tên món");
            dgvSecretMenu.Columns.Add("khach", "Khách");
            dgvSecretMenu.Columns.Add("gia", "Giá");
            dgvSecretMenu.Columns["maDNA"].FillWeight = 48;
            dgvSecretMenu.Columns["maDNA"].MinimumWidth = 60;
            dgvSecretMenu.Columns["ten"].FillWeight = 118;
            dgvSecretMenu.Columns["khach"].FillWeight = 76;
            dgvSecretMenu.Columns["gia"].FillWeight = 66;

            foreach (var r in _secretList)
            {
                dgvSecretMenu.Rows.Add(r.MaDNA, r.TenCongThuc, r.KhachHang, XMLFile.FormatVnd(r.GiaBan));
            }
        }

        private void ApplyRecipeToControls(DrinkDnaRecipe r)
        {
            if (r == null) return;
            _suppressUpdate = true;

            _currentDnaId = r.MaDNA;
            lblDnaBadge.Text = "Mã: " + _currentDnaId;
            txtTenCongThuc.Text = r.TenCongThuc;
            txtKhachHang.Text = r.KhachHang;

            for (int i = 0; i < cbbBase.Items.Count; i++)
            {
                if ((cbbBase.Items[i] as DrinkBaseOption)?.Code == r.Base?.Code)
                {
                    cbbBase.SelectedIndex = i;
                    break;
                }
            }

            cbbSize.SelectedItem = r.Size;
            cbbDuong.SelectedItem = r.MucDuong;
            cbbDa.SelectedItem = r.MucDa;

            var codes = new HashSet<string>(r.Toppings.Select(t => t.Code));
            for (int i = 0; i < clbToppings.Items.Count; i++)
            {
                string code = (clbToppings.Items[i] as DrinkToppingOption)?.Code ?? "";
                clbToppings.SetItemChecked(i, codes.Contains(code));
            }

            _suppressUpdate = false;
            RefreshLivePreview();
        }

        private void RecipeOption_Changed(object sender, EventArgs e) => RefreshLivePreview();

        private void clbToppings_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            RefreshLivePreview(e.Index, e.NewValue);
        }

        private void btnResetDna_Click(object sender, EventArgs e)
        {
            ResetForNewRecipe();
            RefreshLivePreview();
        }

        private void btnViewXml_Click(object sender, EventArgs e)
        {
            DrinkDnaRecipe recipe = BuildCurrentRecipe();
            _latestXmlText = CustomDrinkModel.BuildDrinkDnaElement(recipe).ToString();

            using (Form dlg = new Form())
            {
                dlg.Text = $"Dữ liệu XML công thức {recipe.MaDNA} (CustomDrinks.xml)";
                dlg.Size = new Size(640, 480);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.BackColor = ThemeHelper.CanvasBg;
                dlg.MinimizeBox = false;

                Label lblExplain = new Label
                {
                    Text = "Đây là cấu trúc dữ liệu XML lưu công thức đồ uống này vào tệp CustomDrinks.xml (dùng để kiểm tra XSD, truy vấn XPath và in phiếu pha chế bằng XSLT).",
                    Dock = DockStyle.Top,
                    Height = 46,
                    Padding = new Padding(14, 10, 14, 6),
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = ThemeHelper.TextMuted,
                    BackColor = Color.White
                };

                RichTextBox rtb = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    BackColor = Color.FromArgb(31, 22, 18),
                    ForeColor = Color.FromArgb(245, 222, 190),
                    Font = new Font("Consolas", 10F),
                    BorderStyle = BorderStyle.None,
                    Text = _latestXmlText,
                    WordWrap = false
                };

                Panel footer = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 52,
                    BackColor = Color.White,
                    Padding = new Padding(14, 8, 14, 8)
                };

                Button btnCopy = new Button { Text = "Sao chép XML", Size = new Size(124, 34), Location = new Point(14, 9) };
                ThemeHelper.StyleButton(btnCopy, ThemeHelper.PrimaryCoffee, Color.White);
                btnCopy.Click += (s, ev) =>
                {
                    Clipboard.SetText(_latestXmlText);
                    MessageBox.Show("Đã sao chép đoạn mã XML!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                Button btnClose = new Button { Text = "Đóng", Size = new Size(92, 34), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(518, 9) };
                ThemeHelper.StyleOutlineButton(btnClose, ThemeHelper.PrimaryCoffee);
                btnClose.Click += (s, ev) => dlg.Close();

                footer.Controls.Add(btnCopy);
                footer.Controls.Add(btnClose);

                dlg.Controls.Add(rtb);
                dlg.Controls.Add(lblExplain);
                dlg.Controls.Add(footer);
                dlg.ShowDialog(this);
            }
        }

        private void btnSaveSecret_Click(object sender, EventArgs e)
        {
            try
            {
                DrinkDnaRecipe recipe = BuildCurrentRecipe();
                bool exists = _secretList.Any(x => x.MaDNA.Equals(recipe.MaDNA, StringComparison.OrdinalIgnoreCase));
                bool overwrite = false;
                if (exists)
                {
                    DialogResult dr = MessageBox.Show(
                        $"Công thức mã {recipe.MaDNA} đã có trong danh sách.\nChọn [Yes] để cập nhật lại, hoặc [No] để lưu thành công thức mới.",
                        "Lưu công thức khách quen", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (dr == DialogResult.Cancel) return;
                    overwrite = dr == DialogResult.Yes;
                }

                _model.SaveToSecretMenu(recipe, overwrite);
                _currentDnaId = recipe.MaDNA;
                lblDnaBadge.Text = "Mã: " + _currentDnaId;
                LoadSecretMenuGrid(txtSearchSecret.Text);
                RefreshLivePreview();

                MessageBox.Show($"Đã lưu công thức \"{recipe.TenCongThuc}\" (Mã: {recipe.MaDNA}) cho khách quen!",
                    "Lưu thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu công thức: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPushToPos_Click(object sender, EventArgs e)
        {
            try
            {
                DrinkDnaRecipe recipe = BuildCurrentRecipe();
                // Tự động lưu vào danh sách công thức nếu chưa lưu
                if (!_secretList.Any(x => x.MaDNA.Equals(recipe.MaDNA, StringComparison.OrdinalIgnoreCase)))
                {
                    _model.SaveToSecretMenu(recipe, false);
                    _currentDnaId = recipe.MaDNA;
                    lblDnaBadge.Text = "Mã: " + _currentDnaId;
                    LoadSecretMenuGrid(txtSearchSecret.Text);
                }

                string maHD = _model.PushRecipeToPosOrder(recipe, 1);
                DialogResult goPos = MessageBox.Show(
                    $"Đã thêm ly \"{recipe.TenCongThuc}\" ({XMLFile.FormatVnd(recipe.GiaBan)}) vào đơn hàng {maHD}!\n\nBạn có muốn chuyển sang màn hình Bán hàng để thanh toán ngay không?",
                    "Thêm vào đơn hàng thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (goPos == DialogResult.Yes)
                {
                    _home?.NavigateToBanHang();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm món vào đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportTicket_Click(object sender, EventArgs e)
        {
            try
            {
                DrinkDnaRecipe recipe = BuildCurrentRecipe();
                string outFile = Path.Combine(Path.GetTempPath(), $"PhieuPhaChe_{recipe.MaDNA}_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                _model.ExportBaristaTicketHtml(recipe, outFile);
                Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in phiếu pha chế: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSecretMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maDNA = dgvSecretMenu.Rows[e.RowIndex].Cells["maDNA"].Value?.ToString();
                var found = _secretList.FirstOrDefault(x => x.MaDNA == maDNA);
                if (found != null) ApplyRecipeToControls(found);
            }
        }

        private void btnLoadSecret_Click(object sender, EventArgs e)
        {
            if (dgvSecretMenu.CurrentRow == null) return;
            string maDNA = dgvSecretMenu.CurrentRow.Cells["maDNA"].Value?.ToString();
            var found = _secretList.FirstOrDefault(x => x.MaDNA == maDNA);
            if (found != null) ApplyRecipeToControls(found);
        }

        private void btnDeleteSecret_Click(object sender, EventArgs e)
        {
            if (dgvSecretMenu.CurrentRow == null) return;
            string maDNA = dgvSecretMenu.CurrentRow.Cells["maDNA"].Value?.ToString();
            if (MessageBox.Show($"Xóa công thức {maDNA} khỏi danh sách khách quen?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_model.DeleteFromSecretMenu(maDNA))
                {
                    LoadSecretMenuGrid(txtSearchSecret.Text);
                    ResetForNewRecipe();
                    RefreshLivePreview();
                }
            }
        }

        private void txtSearchSecret_TextChanged(object sender, EventArgs e)
        {
            LoadSecretMenuGrid(txtSearchSecret.Text);
        }
    }
}
