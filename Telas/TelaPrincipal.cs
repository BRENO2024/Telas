using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Telas
{
    public partial class F_Principal : Form
    {
        public F_Principal(string login, int num)
        {
            InitializeComponent();
            lblExibirNome.Text = login;
            lblNum.Text = num.ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEncerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSobre_Click(object sender, EventArgs e)
        {
            F_Sobre b1 = new F_Sobre();
            b1.Show();
            this.Hide();
        }
    }
}
