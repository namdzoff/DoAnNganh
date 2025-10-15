using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Đồ_án_cơ_sở_ngành
{
    public class UcQuanLy : UserControl
    {
        // ===== Theme màu =====
        private readonly Color Bg = Color.FromArgb(246, 250, 253);
        private readonly Color Card = Color.White;
        private readonly Color Text = Color.FromArgb(38, 50, 56);
        private readonly Color Subtle = Color.FromArgb(117, 130, 139);
        private readonly Color Primary = Color.FromArgb(0, 160, 150);
        private readonly Color PrimarySoft = Color.FromArgb(229, 245, 242);
        private readonly Color Divider = Color.FromArgb(230, 235, 239);

        // ===== UI =====
        private Panel header;
        private Label lblTitle;

        private SplitContainer split;       // trái: thread; phải: khung chat
        private ListBox lstThreads;         // danh sách manager / phòng ban

        private Panel chatCard;             // thẻ trắng chứa chat
        private FlowLayoutPanel flowMsgs;   // bong bóng chat (trên)
        private Panel inputBar;             // thanh nhập (dưới)
        private TextBox txtMessage;
        private Button btnAttach;
        private Button btnSend;

        private bool isVI;                  // ngôn ngữ hiện tại

        public UcQuanLy(bool vietnamese = true)
        {
            isVI = vietnamese;
            DoubleBuffered = true;
            BackColor = Bg;
            Dock = DockStyle.Fill;

            BuildHeader();
            BuildBody();
            BuildInputBar();

            // dữ liệu giả cho threads
            lstThreads.Items.AddRange(new object[]
            {
                "Quản lý kho",
                "Phòng mua hàng",
                "Phòng kế toán"
            });
            if (lstThreads.Items.Count > 0) lstThreads.SelectedIndex = 0;

            // tin nhắn mẫu
            AddIncoming(isVI ? "Chào bạn, cần tôi hỗ trợ gì không?" : "Hi! How can I help?");
            AddOutgoing(isVI ? "Em muốn xin báo cáo tồn kho hôm nay ạ." : "I'd like today’s stock report.");
            AddIncoming(isVI ? "Ok, tôi sẽ gửi trong 5 phút nữa." : "Okay, I’ll send it in 5 minutes.");

            ApplyLanguage();
            ApplyPlaceholder();

            // chia tỉ lệ khung
            split.SplitterDistance = 240;
        }

        // ================== LAYOUT ==================

        private void BuildHeader()
        {
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Card,
                Padding = new Padding(16, 10, 16, 10)
            };
            Controls.Add(header);

            lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Text,
                Text = "Liên hệ quản lý",
                Dock = DockStyle.Left
            };
            header.Controls.Add(lblTitle);
        }

        private void BuildBody()
        {
            split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                BackColor = Bg,
                SplitterWidth = 4,
                IsSplitterFixed = false,
                FixedPanel = FixedPanel.Panel1
            };
            Controls.Add(split);

            // trái: danh sách / thread
            lstThreads = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10f),
                BackColor = Card
            };
            split.Panel1.Padding = new Padding(8, 0, 0, 8);
            split.Panel1MinSize = 200;
            split.Panel1.Controls.Add(RoundedWrap(lstThreads));

            // phải: card chat
            chatCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Card,
                Padding = new Padding(16),
                Margin = new Padding(0)
            };
            split.Panel2.Padding = new Padding(0, 0, 8, 72); // chừa chỗ cho input bar phía dưới
            split.Panel2.Controls.Add(RoundedWrap(chatCard));

            // panel messages (trên)
            flowMsgs = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown
            };
            chatCard.Controls.Add(flowMsgs);

            // tinh chỉnh vạch phân cách
            split.Paint += (s, e) =>
            {
                using (var p = new Pen(Divider, 1))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    // vẽ dải mảnh làm cảm giác nội bộ
                    var x = split.SplitterDistance + split.SplitterWidth / 2;
                    e.Graphics.DrawLine(p, x, 6, x, Height - 6);
                }
            };
        }

        // ====== BuildInputBar (đoạn thay thế) ======
        private void BuildInputBar()
        {
            inputBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 68, // cao hơn chút
                BackColor = Bg,
                Padding = new Padding(16, 4, 16, 12) // nâng lên 1 chút
            };
            Controls.Add(inputBar);

            var inner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Card,
                Padding = new Padding(10)
            };
            inputBar.Controls.Add(RoundedWrap(inner));

            // panel ngang chứa textbox + nút
            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f)); // ô nhập chiếm hết
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inner.Controls.Add(row);

            // TextBox nhập
            txtMessage = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Text,
                BackColor = Card,
                Dock = DockStyle.Fill,
                Multiline = true,
                Height = 36
            };
            txtMessage.Enter += (s, e) => RemovePlaceholder();
            txtMessage.Leave += (s, e) => ApplyPlaceholder();
            row.Controls.Add(txtMessage, 0, 0);

            // khu vực nút
            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(8, 0, 0, 0)
            };

            btnAttach = MakeChipButton("Đính kèm");
            btnAttach.Click += (s, e) => MessageBox.Show("Chức năng đính kèm (demo).");

            btnSend = MakePrimaryButton("Gửi");
            btnSend.Click += BtnSend_Click;

            actions.Controls.Add(btnAttach);
            actions.Controls.Add(btnSend);

            row.Controls.Add(actions, 1, 0);
        }


        // ================== HÀNH VI ==================

        private void BtnSend_Click(object sender, EventArgs e)
        {
            var text = txtMessage.Text.Trim();
            if ((string)txtMessage.Tag == "ph") text = string.Empty;

            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show(isVI ? "Vui lòng nhập nội dung." : "Please enter a message.");
                return;
            }

            AddOutgoing(text);
            txtMessage.Clear();
            ApplyPlaceholder();

            // giả lập phản hồi sau 0.9s
            var t = new Timer { Interval = 900 };
            t.Tick += (s2, ev) =>
            {
                t.Stop();
                AddIncoming(isVI ? "Đã nhận. Tôi sẽ phản hồi sớm." : "Received. I’ll get back shortly.");
                t.Dispose();
            };
            t.Start();
        }

        private void AddIncoming(string text) { flowMsgs.Controls.Add(MakeBubble(text, false)); ScrollToBottom(); }
        private void AddOutgoing(string text) { flowMsgs.Controls.Add(MakeBubble(text, true)); ScrollToBottom(); }

        private void ScrollToBottom()
        {
            if (flowMsgs.Controls.Count > 0)
            {
                var ctl = flowMsgs.Controls[flowMsgs.Controls.Count - 1];
                flowMsgs.ScrollControlIntoView(ctl);
            }
        }

        private Control MakeBubble(string text, bool mine)
        {
            var bubble = new Panel
            {
                BackColor = mine ? Primary : PrimarySoft,
                ForeColor = mine ? Color.White : Text,
                Padding = new Padding(12, 8, 12, 8),
                AutoSize = true,
                MaximumSize = new Size(520, 0),
                Margin = new Padding(mine ? 60 : 10, 6, mine ? 10 : 60, 6)
            };

            var lbl = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(500, 0),
                Font = new Font("Segoe UI", 10f),
                Text = text,
                ForeColor = bubble.ForeColor
            };
            bubble.Controls.Add(lbl);

            // bo góc theo kích thước thực
            bubble.Resize += (s, e) =>
            {
                using (var gp = new GraphicsPath())
                {
                    int r = 12, d = r * 2;
                    var rc = bubble.ClientRectangle;
                    if (rc.Width < 2 || rc.Height < 2) return;
                    rc.Width -= 1; rc.Height -= 1;

                    gp.AddArc(rc.Left, rc.Top, d, d, 180, 90);
                    gp.AddArc(rc.Right - d, rc.Top, d, d, 270, 90);
                    gp.AddArc(rc.Right - d, rc.Bottom - d, d, d, 0, 90);
                    gp.AddArc(rc.Left, rc.Bottom - d, d, d, 90, 90);
                    gp.CloseAllFigures();
                    bubble.Region = new Region(gp);
                }
            };

            return bubble;
        }

        private Button MakeChipButton(string text)
        {
            var b = new Button
            {
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                Text = text,
                Font = new Font("Segoe UI", 9f),
                ForeColor = Subtle,
                BackColor = Color.White,
                Margin = new Padding(8, 0, 0, 0),
                Padding = new Padding(12, 6, 12, 6),
                TabStop = false
            };
            b.FlatAppearance.BorderColor = Divider;
            b.FlatAppearance.BorderSize = 1;
            return b;
        }

        private Button MakePrimaryButton(string text)
        {
            var b = new Button
            {
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                Text = text,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Primary,
                Margin = new Padding(8, 0, 0, 0),
                Padding = new Padding(16, 6, 16, 6),
                TabStop = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private Control RoundedWrap(Control inner)
        {
            var wrap = new Panel
            {
                Dock = inner.Dock,
                BackColor = Color.Transparent,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            inner.Dock = DockStyle.Fill;
            wrap.Controls.Add(inner);

            wrap.Resize += (s, e) =>
            {
                using (var gp = new GraphicsPath())
                {
                    int r = 12, d = r * 2;
                    var rc = wrap.ClientRectangle;
                    if (rc.Width < 2 || rc.Height < 2) return;
                    rc.Width -= 1; rc.Height -= 1;

                    gp.AddArc(rc.Left, rc.Top, d, d, 180, 90);
                    gp.AddArc(rc.Right - d, rc.Top, d, d, 270, 90);
                    gp.AddArc(rc.Right - d, rc.Bottom - d, d, d, 0, 90);
                    gp.AddArc(rc.Left, rc.Bottom - d, d, d, 90, 90);
                    gp.CloseAllFigures();
                    wrap.Region = new Region(gp);
                }
            };

            return wrap;
        }

        // ================== i18n ==================

        public void SetLanguage(bool vietnamese)
        {
            isVI = vietnamese;
            ApplyLanguage();
            ApplyPlaceholder(); // cập nhật placeholder theo ngôn ngữ
        }

        private void ApplyLanguage()
        {
            lblTitle.Text = isVI ? "Liên hệ quản lý" : "Contact manager";
            if (btnAttach != null) btnAttach.Text = isVI ? "Đính kèm" : "Attach";
            if (btnSend != null) btnSend.Text = isVI ? "Gửi" : "Send";
        }

        // Placeholder tự chế (tương thích .NET Framework)
        private void ApplyPlaceholder()
        {
            if (txtMessage == null) return;

            if (string.IsNullOrWhiteSpace(txtMessage.Text) || (string)txtMessage.Tag == "ph")
            {
                txtMessage.Tag = "ph";
                txtMessage.ForeColor = Color.Gray;
                txtMessage.Text = isVI ? "Nhập tin nhắn..." : "Enter your message...";
            }
        }

        private void RemovePlaceholder()
        {
            if (txtMessage == null) return;

            if ((string)txtMessage.Tag == "ph")
            {
                txtMessage.Tag = null;
                txtMessage.Text = "";
                txtMessage.ForeColor = Text;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // UcQuanLy
            // 
            this.Name = "UcQuanLy";
            this.Load += new System.EventHandler(this.UcQuanLy_Load);
            this.ResumeLayout(false);

        }

        private void UcQuanLy_Load(object sender, EventArgs e)
        {

        }
    }
}
