using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace Đồ_án_cơ_sở_ngành
{

    public partial class HomeForm : Form
    {
        string chuoiKetNoi = @"Data Source=NAM\MSSQLSERVER01;Initial Catalog=QuanLy_KhoHangMini;Integrated Security=True;Trust Server Certificate=True";
        private ContextMenuStrip menuAvatar;
        private ToolStripMenuItem menuAccount;
        private ToolStripMenuItem menuLogout;
        // ====== từ LoginForm ======
        private readonly string _displayName;
        private readonly string _roleName;
        private readonly int _initialLangIndex; // 0 EN, 1 VI

        // ====== dữ liệu mẫu ======
        private readonly IDataService _dataService = new MockDataService();
        private List<StockItem> _stock = new List<StockItem>();

        // ====== màu ======
        private readonly Color colGood = Color.FromArgb(0, 160, 150);
        private readonly Color colCount = Color.FromArgb(46, 167, 232);
        private readonly Color colError = Color.FromArgb(235, 87, 87);
        private readonly Color bgError = Color.FromArgb(254, 241, 241);

        // ====== placeholder search top ======
        private readonly string _phSearchEN = "Search for anything here..";
        private readonly string _phSearchVI = "Tìm kiếm bất kỳ nội dung nào..";

        // ctor chính
        public HomeForm(string displayName, string roleName, int langIndex)
        {
            _displayName = displayName;
            _roleName = roleName;
            _initialLangIndex = (langIndex == 1) ? 1 : 0;

            InitializeComponent();

            // Tạo menu dropdown cho avatar
            menuAvatar = new ContextMenuStrip();
            menuAccount = new ToolStripMenuItem();
            menuLogout = new ToolStripMenuItem();
            menuAvatar.Items.AddRange(new ToolStripItem[] { menuAccount, menuLogout });

            // Gắn sự kiện click vào pictureBox1
            pictureBox1.Click += pictureBox1_Click;

            // Gắn chức năng cho menu
            menuAccount.Click += (s, e) =>
            {
                MessageBox.Show((cboLanguage.SelectedIndex == 1)
                    ? $"Thông tin tài khoản: {_displayName}"
                    : $"Account Info: {_displayName}");
            };

            menuLogout.Click += (s, e) =>
            {
                var confirm = MessageBox.Show(
                    (cboLanguage.SelectedIndex == 1)
                    ? "Bạn có chắc muốn đăng xuất không?"
                    : "Are you sure you want to log out?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    this.Close();
                    new LoginForm().Show(); // hoặc Application.Exit();
                }
            };


            Shown += (s, e) => ActiveControl = null;

            if (lblName != null) lblName.Text = _displayName;
            if (lblAdmin != null) lblAdmin.Text = _roleName;

            // ngôn ngữ
            cboLanguage.Items.Clear();
            cboLanguage.Items.Add("English (US)");
            cboLanguage.Items.Add("Vietnamese (VIE)");
            cboLanguage.SelectedIndex = _initialLangIndex;
            cboLanguage.SelectedIndexChanged += (s, e) =>
            {
                bool vi = (cboLanguage.SelectedIndex == 1);
                UpdateDateTime(vi);
                UpdateLanguageUI(vi);      // menu trái + search placeholder + đẩy vào UC con
                UpdateCards();             // text trên 3 card
                // nếu có DataGridView trên form chính thì set lại header/Action theo ngôn ngữ
                if (dtgTonKho != null && dtgTonKho.Columns.Count > 0)
                    SetupStockGrid(dtgTonKho, vi);
            };

            // đồng hồ + lời chào
            UpdateDateTime(cboLanguage.SelectedIndex == 1);
            var timer = new Timer { Interval = 1000 };
            timer.Tick += (s, e) => UpdateDateTime(cboLanguage.SelectedIndex == 1);
            timer.Start();

            // bo góc 3 card
            pnlGood.Resize += (s, e) => RoundPanel(pnlGood, 12);
            pnlCount.Resize += (s, e) => RoundPanel(pnlCount, 12);
            pnlError.Resize += (s, e) => RoundPanel(pnlError, 12);

            // vẽ viền 3 card
            pnlGood.Paint += Card_Paint;
            pnlCount.Paint += Card_Paint;
            pnlError.Paint += Card_Paint;

            // grid “Stock list” trên form (nếu bạn vẫn dùng)
            SetupStockGrid(dtgTonKho, cboLanguage.SelectedIndex == 1);

            // dữ liệu
            _stock = _dataService.GetStockList();
            if (dtgTonKho != null) dtgTonKho.DataSource = _stock;

            // search top placeholder
            ApplySearchPlaceholder();
            txtSearch.Enter += (s, e) => RemoveSearchPlaceholder();
            txtSearch.Leave += (s, e) => ApplySearchPlaceholder();

            // cập nhật UI lần đầu
            UpdateLanguageUI(cboLanguage.SelectedIndex == 1);
            UpdateCards();

            // mở mặc định: Dashboard (UcQuanLyKho)
            LoadDefaultControl();
        }

        // ctor mặc định
        public HomeForm() : this("Guest", "User", 0) { }

        // ===================== i18n Menu + truyền xuống UC =====================
        private void UpdateLanguageUI(bool vi)
        {
            menuAccount.Text = vi ? "Tài khoản của tôi" : "My Account";
            menuLogout.Text = vi ? "Đăng xuất" : "Log Out";

            // top search placeholder
            ApplySearchPlaceholder(true);

            if (btnDashboard != null) btnDashboard.Text = vi ? "Bảng điều khiển" : "Dashboard";
            if (btnNhapXuat != null) btnNhapXuat.Text = vi ? "Thêm phiếu" : "Create voucher";
            if (btnHoaDon != null) btnHoaDon.Text = vi ? "Hóa đơn" : "Invoice";
            if (btnTonKho != null) btnTonKho.Text = vi ? "Danh sách tồn kho" : "Stock list";
            if (btnQuanLy != null) btnQuanLy.Text = vi ? "Liên hệ quản lý" : "Contact manager";
            if (btnViewAll != null) btnViewAll.Text = vi ? "Xem tất cả >>" : "View all >>";

            // đẩy thay đổi xuống UC hiện tại
            if (pnlMainContent.Controls.Count > 0)
            {
                var uc = pnlMainContent.Controls[0];
                if (uc is UcQuanLyKho kho) kho.SetLanguage(vi);
                else if (uc is UcQuanLy chat) chat.SetLanguage(vi);
            }
        }

        // ===================== search placeholder (textbox trên top) =====================
        private void ApplySearchPlaceholder() => ApplySearchPlaceholder(false);

        private void ApplySearchPlaceholder(bool forceByLanguage)
        {
            if (txtSearch == null) return;
            string ph = (cboLanguage.SelectedIndex == 1) ? _phSearchVI : _phSearchEN;

            if (forceByLanguage)
            {
                txtSearch.Tag = "ph";
                txtSearch.Text = ph;
                txtSearch.ForeColor = Color.Gray;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSearch.Text) || (txtSearch.Tag as string) == "ph")
            {
                txtSearch.Tag = "ph";
                txtSearch.Text = ph;
                txtSearch.ForeColor = Color.Gray;
            }
        }
        private void RemoveSearchPlaceholder()
        {
            if (txtSearch == null) return;
            if ((txtSearch.Tag as string) == "ph")
            {
                txtSearch.Tag = null;
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        // ===================== DateTime + Greeting =====================
        private void UpdateDateTime(bool isVi)
        {
            if (isVi)
            {
                lblTime.Text = DateTime.Now.ToString("dd 'Tháng' M yyyy    HH:mm:ss",
                    new CultureInfo("vi-VN"));
                int h = DateTime.Now.Hour;
                if (h >= 5 && h < 12) lblGreet.Text = "Chào buổi sáng";
                else if (h < 18) lblGreet.Text = "Chào buổi chiều";
                else if (h < 22) lblGreet.Text = "Chào buổi tối";
                else lblGreet.Text = "Chúc ngủ ngon";
            }
            else
            {
                lblTime.Text = DateTime.Now.ToString("dd MMMM yyyy    HH:mm:ss",
                    new CultureInfo("en-US"));
                int h = DateTime.Now.Hour;
                if (h >= 5 && h < 12) lblGreet.Text = "Good Morning";
                else if (h < 18) lblGreet.Text = "Good Afternoon";
                else if (h < 22) lblGreet.Text = "Good Evening";
                else lblGreet.Text = "Good Night";
            }
        }

        // ===================== Card UI =====================
        private void RoundPanel(Panel p, int radius)
        {
            if (p.Width <= 0 || p.Height <= 0) return;
            using (var gp = new GraphicsPath())
            {
                int r = radius, d = r * 2;
                gp.AddArc(0, 0, d, d, 180, 90);
                gp.AddArc(p.Width - d, 0, d, d, 270, 90);
                gp.AddArc(p.Width - d, p.Height - d, d, d, 0, 90);
                gp.AddArc(0, p.Height - d, d, d, 90, 90);
                gp.CloseAllFigures();
                p.Region = new Region(gp);
            }
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            var p = (Panel)sender;
            if (!(p.Tag is Color)) return;
            var borderColor = (Color)p.Tag;

            using (var pen = new Pen(borderColor, 2) { Alignment = PenAlignment.Inset })
            using (var path = new GraphicsPath())
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(1, 1, p.ClientSize.Width - 2, p.ClientSize.Height - 2);
                int r = 12, d = r * 2;
                path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void UpdateCards()
        {
            int totalItems = _stock.Count;
            int errorItems = _stock.Count(x => x.Qty <= 0);
            bool isGood = errorItems == 0;
            bool vi = (cboLanguage.SelectedIndex == 1);

            // GOOD
            lblGood.Text = isGood ? (vi ? "Tốt" : "Good")
                                   : (vi ? "Cần chú ý" : "Attention");
            lblGood2.Text = vi ? "Trạng thái hàng hóa" : "Inventory status";
            pnlGood.BackColor = Color.White;
            pnlGood.Tag = isGood ? (object)colGood : (object)colError;
            pnlGood.Invalidate();

            // COUNT
            lblCount.Text = totalItems.ToString();
            lblCount2.Text = vi ? "Số sản phẩm tồn" : "Items in stock";
            pnlCount.BackColor = Color.White;
            pnlCount.Tag = (object)colCount;
            pnlCount.Invalidate();

            // ERROR
            lblError.Text = errorItems.ToString();
            lblError2.Text = vi ? "Sai lệch" : "Discrepancies";
            pnlError.BackColor = errorItems > 0 ? bgError : Color.White;
            pnlError.Tag = (object)colError;
            pnlError.Invalidate();
        }

        // ===================== Grid style giống ảnh mẫu + cột Action =====================
        private void SetupStockGrid(DataGridView g, bool isVI)
        {
            if (g == null) return;

            g.AutoGenerateColumns = false;
            g.Columns.Clear();

            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.ReadOnly = true;

            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = isVI ? "Tên sản phẩm" : "Product name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 220
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = isVI ? "Mã số" : "Code",
                Width = 160
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Unit",
                HeaderText = isVI ? "Đơn vị" : "Unit",
                Width = 180
            });
            g.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Qty",
                HeaderText = isVI ? "Số lượng tồn" : "Quantity",
                Width = 120
            });

            var colAction = new DataGridViewButtonColumn
            {
                HeaderText = isVI ? "Thao tác" : "Action",
                Text = isVI ? "Xem chi tiết »" : "View Full Detail »",
                UseColumnTextForButtonValue = true,
                Width = 160,
                FlatStyle = FlatStyle.Flat
            };
            g.Columns.Add(colAction);

            // style
            Color text = Color.FromArgb(38, 50, 56);
            Color border = Color.FromArgb(235, 240, 245);
            Color headerText = Color.FromArgb(54, 65, 77);
            Color link = Color.FromArgb(0, 160, 150);

            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = border;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.ForeColor = headerText;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            g.ColumnHeadersHeight = 38;

            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = text;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 252);
            g.DefaultCellStyle.SelectionForeColor = text;
            g.RowTemplate.Height = 36;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // “link” action
            g.CellPainting -= StockGrid_CellPainting;
            g.CellPainting += StockGrid_CellPainting;
            g.CellMouseMove -= StockGrid_CellMouseMove;
            g.CellMouseMove += StockGrid_CellMouseMove;
            g.CellContentClick -= StockGrid_CellContentClick;
            g.CellContentClick += StockGrid_CellContentClick;

            void StockGrid_CellPainting(object s, DataGridViewCellPaintingEventArgs e)
            {
                if (e.RowIndex < 0) return;
                if (!(dtgTonKho.Columns[e.ColumnIndex] is DataGridViewButtonColumn)) return;

                e.Handled = true;
                e.PaintBackground(e.ClipBounds, false);

                string txt = Convert.ToString(
                    dtgTonKho.Rows[e.RowIndex].Cells[e.ColumnIndex].FormattedValue) ?? string.Empty;

                // using declaration -> using statement (C# 7.3 compatible)
                using (var f = new Font("Segoe UI", 9f, FontStyle.Regular))
                {
                    TextRenderer.DrawText(
                        e.Graphics, txt, f, e.CellBounds,
                        Color.FromArgb(0, 160, 150),                               // link color
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }

                int y = e.CellBounds.Bottom - 8;

                // using declaration -> using statement (C# 7.3 compatible)
                using (var pen = new Pen(Color.FromArgb(205, 234, 229), 1))
                {
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, y, e.CellBounds.Right - 8, y);
                }
            }
            void StockGrid_CellMouseMove(object s, DataGridViewCellMouseEventArgs e)
            {
                g.Cursor = (e.RowIndex >= 0 && g.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
                    ? Cursors.Hand : Cursors.Default;
            }
            void StockGrid_CellContentClick(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && g.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
                {
                    var item = g.Rows[e.RowIndex].DataBoundItem as StockItem;
                    string msg = (cboLanguage.SelectedIndex == 1)
                        ? $"Chi tiết:\n• Tên: {item?.Name}\n• Mã: {item?.Code}\n• Đơn vị: {item?.Unit}\n• Tồn: {item?.Qty}"
                        : $"Detail:\n• Name: {item?.Name}\n• Code: {item?.Code}\n• Unit: {item?.Unit}\n• Qty: {item?.Qty}";
                    MessageBox.Show(msg, (cboLanguage.SelectedIndex == 1) ? "Xem chi tiết" : "Full detail",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ===================== Search icon (top) =====================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // ví dụ filter theo top-search nếu bạn muốn sau này
            string keyword = ((txtSearch.Tag as string) == "ph") ? "" : txtSearch.Text.Trim();
            // TODO: filter _stock theo 'keyword' nếu cần
        }

        // ===================== Nút / demo =====================
        private void btnGood_Click(object sender, EventArgs e)
        {
            bool vi = (cboLanguage.SelectedIndex == 1);
            if (_stock.All(x => x.Qty > 0))
                MessageBox.Show(vi ? "Tất cả hàng hóa đều còn tồn." : "All items are in stock.",
                    "Good", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(vi ? "Có sản phẩm đã hết hoặc sai lệch." : "Some items are out of stock or have issues.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            if (dtgTonKho == null) return;
            dtgTonKho.DataSource = null;
            dtgTonKho.DataSource = _stock;
            bool vi = (cboLanguage.SelectedIndex == 1);
            MessageBox.Show((vi ? "Tổng số sản phẩm: " : "Total items: ") + _stock.Count,
                "Count", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnError_Click(object sender, EventArgs e)
        {
            if (dtgTonKho == null) return;
            var errors = _stock.Where(x => x.Qty <= 0).ToList();
            dtgTonKho.DataSource = null;
            dtgTonKho.DataSource = errors;

            bool vi = (cboLanguage.SelectedIndex == 1);
            if (errors.Count == 0)
                MessageBox.Show(vi ? "Không có sản phẩm nào sai lệch." : "No discrepancies found.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show((vi ? "Có " : "Found ") + errors.Count + (vi ? " sản phẩm sai lệch." : " discrepancy items."),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ===================== Nạp UC vào panel trung tâm =====================
        private void LoadContent(UserControl uc)
        {
            pnlMainContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(uc);
        }

        private void btnQuanLy_Click(object sender, EventArgs e)
        {
            // mở UC chat
            bool vi = (cboLanguage.SelectedIndex == 1);
            LoadContent(new UcQuanLy(vi));
        }

        // Load Dashboard (UcQuanLyKho) mặc định & khi quay lại
        private void LoadDefaultControl()
        {
            pnlMainContent.Controls.Clear();
            var uc = new UcQuanLyKho(_stock, cboLanguage.SelectedIndex == 1);
            uc.Dock = DockStyle.Fill;
            // LƯU Ý: UcQuanLyKho KHÔNG có ô tìm kiếm riêng nữa (đã bỏ), chỉ hiển thị danh sách + i18n
            pnlMainContent.Controls.Add(uc);
        }


        private void btnDashboard_Click(object sender, EventArgs e) => LoadDefaultControl();

        private void btnTonKho_Click(object sender, EventArgs e) => LoadDefaultControl();

        // ===================== sự kiện mẫu trống =====================
        private void pictureBox1_Click(object sender, EventArgs e) {
            menuAvatar.Show(pictureBox1, new Point(0, pictureBox1.Height));
        }
        private void lblTitle_Click(object sender, EventArgs e) { }
    }
}
