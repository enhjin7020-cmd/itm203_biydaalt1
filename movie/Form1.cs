using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace movie
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "admin" && txtPass.Text == "1234")
            {
                Form2 f2 = new Form2();
                f2.FormClosed += (s, args) => Close();
                f2.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Нэр эсвэл нууц үг буруу байна.");
            }
        }
    }
}
