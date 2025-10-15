using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Đồ_án_cơ_sở_ngành
{
    public partial class UcQuanLyKho : UserControl
    {
        private readonly List<StockItem> _items;
        private bool _isVI;

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnViewAll;

        private DataGridView dgv;

        public UcQuanLyKho(List<StockItem> items, bool isVI)
        {
            _items = items ?? new List<StockItem>();
            _isVI = isVI;

            BuildUi();
            BuildGrid();
            BindData();
            SetLanguage(_isVI);
        }

        private void BuildUi()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;

            // Header: "Danh sách tồn kho" + nút View all >>
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(12, 0, 12, 0),
                BackColor = Color.Transparent
            };
            Controls.Add(pnlHeader);

            lblTitle = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Left,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Text = "Stock list"
            };
            pnlHeader.Controls.Add(lblTitle);

            btnViewAll = new Button
            {
                AutoSize = true,
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                Text = "View all >>",
                Padding = new Padding(12, 6, 12, 6),
                ForeColor = Color.FromArgb(54, 65, 77),
                BackColor = Color.White
            };
            btnViewAll.FlatAppearance.BorderColor = Color.FromArgb(230, 235, 239);
            btnViewAll.FlatAppearance.BorderSize = 1;
            pnlHeader.Controls.Add(btnViewAll);

            // Grid
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false
            };
            Controls.Add(dgv);
        }

        private void BuildGrid()
        {
            // Xoá cột nếu đã build trước đó
            dgv.Columns.Clear();

            // Cột dữ liệu
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Product name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 220
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Code",
                Width = 160
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Unit",
                HeaderText = "Unit",
                Width = 180
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Qty",
                HeaderText = "Quantity",
                Width = 120
            });

            // Cột Action (kiểu link)
            var colAction = new DataGridViewButtonColumn
            {
                HeaderText = "Action",
                Text = "View Full Detail »",
                UseColumnTextForButtonValue = true,
                Width = 160,
                FlatStyle = FlatStyle.Flat
            };
            dgv.Columns.Add(colAction);

            // ---- Style giống bảng mẫu ----
            Color text = Color.FromArgb(38, 50, 56);
            Color headerText = Color.FromArgb(54, 65, 77);
            Color border = Color.FromArgb(235, 240, 245);
            Color altRow = Color.FromArgb(250, 253, 255);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = headerText;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 38;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = altRow;
            dgv.DefaultCellStyle.ForeColor = text;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 244, 252);
            dgv.DefaultCellStyle.SelectionForeColor = text;
            dgv.RowTemplate.Height = 36;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = border;

            // Vẽ cột Action như "link"
            dgv.CellPainting -= Dgv_CellPainting;
            dgv.CellPainting += Dgv_CellPainting;

            dgv.CellMouseMove -= Dgv_CellMouseMove;
            dgv.CellMouseMove += Dgv_CellMouseMove;

            dgv.CellContentClick -= Dgv_CellContentClick;
            dgv.CellContentClick += Dgv_CellContentClick;
        }

        private void BindData()
        {
            dgv.DataSource = null;
            dgv.DataSource = _items;
        }

        public void SetLanguage(bool isVI)
        {
            _isVI = isVI;

            lblTitle.Text = _isVI ? "Danh sách tồn kho" : "Stock list";
            btnViewAll.Text = _isVI ? "Xem tất cả >>" : "View all >>";

            if (dgv.Columns.Count >= 5)
            {
                dgv.Columns[0].HeaderText = _isVI ? "Tên sản phẩm" : "Product name";
                dgv.Columns[1].HeaderText = _isVI ? "Mã số" : "Code";
                dgv.Columns[2].HeaderText = _isVI ? "Đơn vị" : "Unit";
                dgv.Columns[3].HeaderText = _isVI ? "Số lượng tồn" : "Quantity";
                dgv.Columns[4].HeaderText = _isVI ? "Thao tác" : "Action";

                // Text cột Action
                var colAction = dgv.Columns[4] as DataGridViewButtonColumn;
                if (colAction != null)
                {
                    colAction.Text = _isVI ? "Xem chi tiết »" : "View Full Detail »";
                }
            }
        }

        // ======= “Link style” cho cột Action =======
        private void Dgv_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!(dgv.Columns[e.ColumnIndex] is DataGridViewButtonColumn)) return;

            e.Handled = true;
            e.PaintBackground(e.ClipBounds, false);

            string txt = Convert.ToString(dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].FormattedValue) ?? "";
            using (var f = new Font("Segoe UI", 9f, FontStyle.Regular))
            {
                // Màu "link"
                var link = Color.FromArgb(0, 160, 150);
                TextRenderer.DrawText(
                    e.Graphics, txt, f, e.CellBounds, link,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }

            // gạch chân nhạt phía dưới
            int y = e.CellBounds.Bottom - 8;
            using (var pen = new Pen(Color.FromArgb(205, 234, 229), 1))
            {
                e.Graphics.DrawLine(pen, e.CellBounds.Left, y, e.CellBounds.Right - 8, y);
            }
        }

        private void Dgv_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
                dgv.Cursor = Cursors.Hand;
            else
                dgv.Cursor = Cursors.Default;
        }

        private void Dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!(dgv.Columns[e.ColumnIndex] is DataGridViewButtonColumn)) return;

            var item = dgv.Rows[e.RowIndex].DataBoundItem as StockItem;
            string msg = _isVI
                ? $"Chi tiết:\n• Tên: {item?.Name}\n• Mã: {item?.Code}\n• Đơn vị: {item?.Unit}\n• Tồn: {item?.Qty}"
                : $"Detail:\n• Name: {item?.Name}\n• Code: {item?.Code}\n• Unit: {item?.Unit}\n• Qty: {item?.Qty}";
            MessageBox.Show(msg, _isVI ? "Xem chi tiết" : "Full detail",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
