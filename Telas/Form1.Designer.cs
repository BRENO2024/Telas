namespace Telas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtNomeUsuario = new TextBox();
            txtEmail = new TextBox();
            txtSenha = new TextBox();
            chkMostrarSenha = new CheckBox();
            btnLogar = new Button();
            lblErroNome = new Label();
            lblErroEmail = new Label();
            lblErroSenha = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(220, 102);
            label1.Name = "label1";
            label1.Size = new Size(102, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome de Usuário:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(220, 173);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 1;
            label2.Text = "Email:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(220, 248);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 2;
            label3.Text = "Senha:";
            // 
            // txtNomeUsuario
            // 
            txtNomeUsuario.Location = new Point(234, 126);
            txtNomeUsuario.Name = "txtNomeUsuario";
            txtNomeUsuario.PlaceholderText = "Digite seu Nome de Usuário";
            txtNomeUsuario.Size = new Size(205, 23);
            txtNomeUsuario.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(234, 200);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Digite seu Email";
            txtEmail.Size = new Size(205, 23);
            txtEmail.TabIndex = 4;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(234, 275);
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Digite sua Senha";
            txtSenha.Size = new Size(205, 23);
            txtSenha.TabIndex = 5;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // chkMostrarSenha
            // 
            chkMostrarSenha.AutoSize = true;
            chkMostrarSenha.Location = new Point(234, 313);
            chkMostrarSenha.Name = "chkMostrarSenha";
            chkMostrarSenha.Size = new Size(102, 19);
            chkMostrarSenha.TabIndex = 6;
            chkMostrarSenha.Text = "Mostrar Senha";
            chkMostrarSenha.UseVisualStyleBackColor = true;
            chkMostrarSenha.CheckedChanged += chkMostrarSenha_CheckedChanged;
            // 
            // btnLogar
            // 
            btnLogar.Location = new Point(298, 359);
            btnLogar.Name = "btnLogar";
            btnLogar.Size = new Size(75, 23);
            btnLogar.TabIndex = 7;
            btnLogar.Text = "Logar";
            btnLogar.UseVisualStyleBackColor = true;
            btnLogar.Click += btnLogar_Click;
            // 
            // lblErroNome
            // 
            lblErroNome.AutoSize = true;
            lblErroNome.Location = new Point(320, 103);
            lblErroNome.Name = "lblErroNome";
            lblErroNome.Size = new Size(38, 15);
            lblErroNome.TabIndex = 8;
            lblErroNome.Text = "label4";
            // 
            // lblErroEmail
            // 
            lblErroEmail.AutoSize = true;
            lblErroEmail.Location = new Point(257, 174);
            lblErroEmail.Name = "lblErroEmail";
            lblErroEmail.Size = new Size(38, 15);
            lblErroEmail.TabIndex = 9;
            lblErroEmail.Text = "label5";
            // 
            // lblErroSenha
            // 
            lblErroSenha.AutoSize = true;
            lblErroSenha.Location = new Point(259, 249);
            lblErroSenha.Name = "lblErroSenha";
            lblErroSenha.Size = new Size(38, 15);
            lblErroSenha.TabIndex = 10;
            lblErroSenha.Text = "label6";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(785, 425);
            Controls.Add(lblErroSenha);
            Controls.Add(lblErroEmail);
            Controls.Add(lblErroNome);
            Controls.Add(btnLogar);
            Controls.Add(chkMostrarSenha);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            Controls.Add(txtNomeUsuario);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNomeUsuario;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private CheckBox chkMostrarSenha;
        private Button btnLogar;
        private Label lblErroNome;
        private Label lblErroEmail;
        private Label lblErroSenha;
    }
}
