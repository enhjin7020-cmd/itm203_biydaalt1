using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace movie

{
    public partial class Form2 : Form
    {
        private readonly Panel pnlDetail = new Panel { Dock = DockStyle.Fill, Visible = false, BackColor = Color.FromArgb(64, 64, 64) };
        private readonly PictureBox picPoster = new PictureBox { Location = new Point(60, 40), Size = new Size(290, 355), SizeMode = PictureBoxSizeMode.Zoom };
        private readonly Label lblTitle = new Label { Location = new Point(390, 40), AutoSize = true, ForeColor = Color.White, Font = new Font("Times New Roman", 22) };
        private readonly Label lblInfo = new Label { Location = new Point(390, 100), AutoSize = true, ForeColor = Color.White, Font = new Font("Times New Roman", 14) };
        private readonly ComboBox cmbTime = new ComboBox { Location = new Point(390, 220), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button btnOrder = new Button { Text = "Захиалах", Location = new Point(390, 270), Size = new Size(120, 35), BackColor = Color.White };
        private readonly Button btnClose = new Button { Text = "Хаах", Location = new Point(520, 270), Size = new Size(100, 35), BackColor = Color.White };
        private void btnAvatar_Click(object sender, EventArgs e) { }
        private void btnAvengers_Click(object sender, EventArgs e) { }
        private void btnMaleficent_Click(object sender, EventArgs e) { }
        private void btnTitanic_Click(object sender, EventArgs e) { }
        private void btnClose_Click(object sender, EventArgs e) { }

        public Form2()
        {
            InitializeComponent();

            pnlDetail.Controls.AddRange(new Control[] { picPoster, lblTitle, lblInfo, cmbTime, btnOrder, btnClose });
            Controls.Add(pnlDetail);
            StyleDetail();
            StartSlider();
            SetupMenu();
            StyleMain();
            btnOrder.Click += btnOrder_Click;
            btnClose.Click += (s, e) => pnlDetail.Visible = false;

            // "Дэлгэрэнгүй" товчнуудыг зүүнээс баруун тийш 1-4 болгож холбоно
            var buttons = Controls.OfType<Button>()
                .Where(b => b.Text.StartsWith("Дэлгэрэнгүй"))
                .OrderBy(b => b.Left).ToList();

            for (int i = 0; i < buttons.Count; i++)
            {
                int id = i + 1;
                Button button = buttons[i];
                button.Click += (s, e) =>
                {
                    var pic = Controls.OfType<PictureBox>()
                        .OrderBy(p => Math.Abs(p.Left - button.Left) + Math.Abs(p.Bottom - button.Top))
                        .FirstOrDefault();
                    ShowMovie(id, pic?.Image ?? pic?.BackgroundImage);
                };
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.Show();
        }
        private void SetupMenu()
        {
            int top = 70;   // дээд цэсний өндөр

            // дэлгэрэнгүй нээгдсэн үед ч цэс харагдана
            pnlDetail.Dock = DockStyle.None;
            pnlDetail.Bounds = new Rectangle(0, top, ClientSize.Width, ClientSize.Height - top);
            pnlDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            FindButton(this, "Нүүр").Click += (s, e) => pnlDetail.Visible = false;

            FindButton(this, "Тасалбар").Click += (s, e) => ShowTable("Захиалсан тасалбарууд",
                "SELECT m.Title AS [Кино], FORMAT(s.StartTime,'MM/dd HH:mm') AS [Цаг], " +
                "b.SeatNo AS [Суудал], m.Price AS [Үнэ] FROM Bookings b " +
                "JOIN Shows s ON s.Id=b.ShowId JOIN Movies m ON m.Id=s.MovieId " +
                "ORDER BY s.StartTime, b.SeatNo");

            FindButton(this, "Үнэ урамшуулал").Click += (s, e) => ShowTable("Үнэ, урамшуулал",
                "SELECT Title AS [Кино], Price AS [Энгийн үнэ], " +
                "Price*80/100 AS [Оюутны үнэ (-20%)] FROM Movies");
        }

        private Button FindButton(Control parent, string text)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button b && b.Text.Trim() == text) return b;
                var found = FindButton(c, text);
                if (found != null) return found;
            }
            return null;
        }

    
        private void StartSlider()
        {
            string dir = System.IO.Path.Combine(Application.StartupPath, "Resources");
            Image[] images =
                        {
    Image.FromFile(System.IO.Path.Combine(dir, "banner1.png")),
    Image.FromFile(System.IO.Path.Combine(dir, "banner2.png")),
    Image.FromFile(System.IO.Path.Combine(dir, "banner3.png"))
    };

            // зөвхөн доод талын постеруудын байрлалыг авна
            int posterTop = Controls.OfType<PictureBox>()
                .Where(p => p.Top > 200)
                .Select(p => p.Top)
                .DefaultIfEmpty(370)
                .Min();

            var slider = new PictureBox
            {
                Bounds = new Rectangle(0, 70, ClientSize.Width, posterTop - 90),
                BackColor = Color.Black
            };

            int current = 0, offset = 0, wait = 0;

            slider.Paint += (s, e) =>
            {
                int next = (current + 1) % images.Length;
                e.Graphics.DrawImage(images[current], -offset, 0, slider.Width, slider.Height);
                e.Graphics.DrawImage(images[next], slider.Width - offset, 0, slider.Width, slider.Height);
            };

            var timer = new Timer { Interval = 15 };
            timer.Tick += (s, e) =>
            {
                if (wait < 200) { wait++; return; }   // зураг түр зогсоно

                offset += 25;                          // гүйх хурд
                if (offset >= slider.Width)
                {
                    offset = 0;
                    wait = 0;
                    current = (current + 1) % images.Length;
                }
                slider.Invalidate();
            };

            FormClosed += (s, e) => timer.Dispose();

            Controls.Add(slider);
            slider.BringToFront();
            timer.Start();
        }
        private readonly Color red = Color.FromArgb(220, 38, 55);
        private readonly Color dark = Color.FromArgb(18, 18, 22);

        private void StyleMain()
        {
            BackColor = dark;
            Text = "CINEMA MN";
            StartPosition = FormStartPosition.CenterScreen;

            // дээд цэс
            foreach (var name in new[] { "Нүүр", "Тасалбар", "Үнэ урамшуулал" })
                StyleButton(FindButton(this, name), dark);

            // "Дэлгэрэнгүй" товчнууд
            foreach (var b in Controls.OfType<Button>().Where(x => x.Text.StartsWith("Дэлгэрэнгүй")))
            {
                b.Text = "Дэлгэрэнгүй  ›";
                StyleButton(b, red);
            }
        }

        private void StyleButton(Button b, Color back)
        {
            if (b == null) return;

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 70, 85);
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            // дугуй булан
            int d = 18;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(b.Width - d, 0, d, d, 270, 90);
            path.AddArc(b.Width - d, b.Height - d, d, d, 0, 90);
            path.AddArc(0, b.Height - d, d, d, 90, 90);
            path.CloseFigure();
            b.Region = new Region(path);
        }
        private void StyleDetail()
        {
            var red = Color.FromArgb(200, 30, 45);
            pnlDetail.BackColor = Color.FromArgb(18, 18, 22);

            var card = new Panel { Size = new Size(860, 500), BackColor = Color.FromArgb(32, 32, 40) };
            pnlDetail.Controls.Add(card);

            EventHandler center = (s, e) => card.Location = new Point(
                Math.Max(0, (pnlDetail.Width - card.Width) / 2),
                Math.Max(0, (pnlDetail.Height - card.Height) / 2));
            pnlDetail.Resize += center;
            center(null, EventArgs.Empty);

            picPoster.SetBounds(30, 30, 310, 440);

            lblTitle.Location = new Point(375, 40);
            lblTitle.Font = new Font("Segoe UI", 28, FontStyle.Bold);

            var line = new Panel { BackColor = red, Bounds = new Rectangle(385, 110, 80, 4) };

            lblInfo.Location = new Point(380, 140);
            lblInfo.Font = new Font("Segoe UI", 14);
            lblInfo.ForeColor = Color.Gainsboro;

            var lblTime = new Label
            {
                Text = "ҮЗЭХ ЦАГ",
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(382, 285)
            };

            cmbTime.Location = new Point(385, 312);
            cmbTime.Width = 320;
            cmbTime.Font = new Font("Segoe UI", 14);
            cmbTime.FlatStyle = FlatStyle.Flat;

            foreach (var b in new[] { btnOrder, btnClose })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                b.ForeColor = Color.White;
                b.Cursor = Cursors.Hand;
            }

            btnOrder.SetBounds(385, 400, 200, 50);
            btnOrder.BackColor = red;
            btnOrder.FlatAppearance.BorderSize = 0;

            btnClose.SetBounds(600, 400, 105, 50);
            btnClose.BackColor = card.BackColor;
            btnClose.FlatAppearance.BorderColor = Color.Gray;

            card.Controls.AddRange(new Control[] { picPoster, lblTitle, line, lblInfo, lblTime, cmbTime, btnOrder, btnClose });
        }
        private void Form2_Load(object sender, EventArgs e)
        {
        }
        private void ShowTable(string title, string sql)
        {
            using (var f = new Form
            {
                Text = title,
                Size = new Size(700, 420),
                BackColor = dark,
                Padding = new Padding(20),
                StartPosition = FormStartPosition.CenterParent
            })
            {
                var grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    DataSource = Db.Query(sql, 0),
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    RowHeadersVisible = false,
                    BackgroundColor = dark,
                    BorderStyle = BorderStyle.None,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    EnableHeadersVisualStyles = false,
                    ColumnHeadersHeight = 40,
                    ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
                };
                grid.ColumnHeadersDefaultCellStyle.BackColor = red;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 40);
                grid.DefaultCellStyle.ForeColor = Color.White;
                grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 85);
                grid.DefaultCellStyle.Font = new Font("Segoe UI", 11);
                grid.RowTemplate.Height = 34;

                f.Controls.Add(grid);
                f.ShowDialog(this);
            }
        }
        private void ShowMovie(int id, Image poster)
        {
            var m = Db.Query("SELECT * FROM Movies WHERE Id=@id", id).Rows[0];
            lblTitle.Text = m["Title"].ToString();
            lblInfo.Text = $"Төрөл: {m["Genre"]}\nҮргэлжлэх: {m["Duration"]} мин\nҮнэ: {m["Price"]}₮";
            picPoster.Image = poster;

            pnlDetail.Visible = true;
            pnlDetail.BringToFront();

            cmbTime.DisplayMember = "T";
            cmbTime.ValueMember = "Id";
            cmbTime.DataSource = Db.Query(
                "SELECT Id, FORMAT(StartTime,'MM/dd HH:mm') AS T FROM Shows " +
                "WHERE MovieId=@id AND StartTime>GETDATE() ORDER BY StartTime", id);
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (cmbTime.SelectedValue == null) { MessageBox.Show("Цаг алга байна."); return; }
            using (var f = new SeatForm((int)cmbTime.SelectedValue)) f.ShowDialog();
        }
    }
}