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
    public partial class F_Sobre : Form
    {
        public F_Sobre()
        {
            InitializeComponent();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            F_Principal c1 = new F_Principal("Usuário", 1);
            c1.Show();
            this.Close();
        }
    }
}
