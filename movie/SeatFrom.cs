using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace movie
{
    public class SeatForm : Form
    {
        readonly int showId;
        readonly List<CheckBox> seats = new List<CheckBox>();

        public SeatForm(int showId)
        {
            this.showId = showId;
            Text = "Суудал сонгох";
            ClientSize = new Size(500, 400);
            BackColor = Color.FromArgb(18, 22, 38);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var taken = Db.Query("SELECT SeatNo FROM Bookings WHERE ShowId=@id", showId)
                .Rows.Cast<DataRow>().Select(r => r["SeatNo"].ToString()).ToList();

            // Дэлгэц
            Controls.Add(new Label
            {
                Text = "Дэлгэц",
                ForeColor = Color.FromArgb(150, 160, 190),
                BackColor = Color.FromArgb(32, 40, 66),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(60, 15, 380, 28)
            });

            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 8; col++)
                {
                    string no = $"{(char)('A' + row)}{col + 1}";
                    bool isTaken = taken.Contains(no);

                    var seat = new CheckBox
                    {
                        Text = no,
                        Appearance = Appearance.Button,
                        TextAlign = ContentAlignment.MiddleCenter,
                        FlatStyle = FlatStyle.Flat,
                        Size = new Size(44, 40),
                        Location = new Point(30 + col * 52 + (col >= 4 ? 28 : 0), 65 + row * 50),
                        Enabled = !isTaken,
                        Cursor = isTaken ? Cursors.No : Cursors.Hand,
                        BackColor = isTaken ? Color.FromArgb(120, 40, 50) : Color.FromArgb(48, 58, 90),
                        ForeColor = isTaken ? Color.FromArgb(200, 150, 150) : Color.White
                    };
                    seat.FlatAppearance.BorderSize = 0;
                    seat.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 190, 60);
                    seat.CheckedChanged += (s, e) =>
                    {
                        var c = (CheckBox)s;
                        c.ForeColor = c.Checked ? Color.FromArgb(18, 22, 38) : Color.White;
                    };

                    seats.Add(seat);
                    Controls.Add(seat);
                }

            Controls.Add(new Label
            {
                Text = "Шар: таны сонголт     Улаан: захиалагдсан",
                ForeColor = Color.FromArgb(150, 160, 190),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 320, 460, 24)
            });

            var btn = new Button
            {
                Text = "Баталгаажуулах",
                Size = new Size(220, 42),
                Location = new Point(140, 345),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 190, 60),
                ForeColor = Color.FromArgb(18, 22, 38),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += Book;
            Controls.Add(btn);
        }

        void Book(object sender, EventArgs e)
        {
            var chosen = seats.Where(s => s.Checked).Select(s => s.Text).ToList();
            if (chosen.Count == 0)
            {
                MessageBox.Show("Суудлаа сонгоно уу.");
                return;
            }

            string code = NewCode();

            try
            {
                Db.BookSeats(showId, chosen, code);
            }
            catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Уучлаарай, сонгосон суудлын аль нэгийг өөр хүн дөнгөж захиалчихлаа. Дахин сонгоно уу.");
                DialogResult = DialogResult.Retry;
                Close();
                return;
            }

            MessageBox.Show(
                $"Таны код: {code}\nСуудал: {string.Join(", ", chosen)}\n\n" +
                "Та энэ кодыг ажилтанд харуулна уу. Баярлалаа!",
                "Баталгаажлаа",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        static string NewCode()
        {
            var bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(bytes);
            return (BitConverter.ToUInt32(bytes, 0) % 1000000).ToString("D6");
        }
    }
}