namespace Telas
{
    public partial class Form1 : Form
    {

        string[] emails = { "omar@email.com", "otsvio@email.com", "paulo@email.com", "luis@email.com", "gessi@email.com" };
        string[] senhas = { "12345678", "12345678", "12345678", "12345678", "12345678" };
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void verificar()
        {
            lblErroNome.Text = "";
            lblErroEmail.Text = "";
            lblErroSenha.Text = "";

            if (txtNomeUsuario.Text == String.Empty)
            {
                lblErroNome.Text = "Campo obrigatório";
                lblErroNome.ForeColor = Color.Red;
            }

            if (txtEmail.Text == String.Empty)
            {
                lblErroEmail.Text = "Campo obrigatório";
                lblErroEmail.ForeColor = Color.Red;
            }

            if (txtSenha.Text == String.Empty)
            {
                lblErroSenha.Text = "Campo obrigatório";
                lblErroSenha.ForeColor = Color.Red;
            }

            if (lblErroNome.Text != "" || lblErroEmail.Text != "" || lblErroSenha.Text != "")
            {
                return;
            }

            bool emailValido = false;
            bool senhaValida = false;

            for (int i = 0; i < emails.Length; i++)
            {
                if (txtEmail.Text == emails[i])
                {
                    emailValido = true;

                    if (txtSenha.Text == senhas[i])
                    {
                        senhaValida = true;

                        F_Principal a1 = new F_Principal(txtNomeUsuario.Text,1);
                        a1.Show();
                        this.Hide();
                        return;
                    }
                }
            }

            if (!emailValido)
            {
                MessageBox.Show("E-mail inválido", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (!senhaValida)
            {
                MessageBox.Show("Senha incorreta", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }



        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            verificar();
        }

        private void chkMostrarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !chkMostrarSenha.Checked;
        }
    }
}
