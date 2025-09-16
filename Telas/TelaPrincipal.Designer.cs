namespace Telas
{
    partial class F_Principal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnEncerrar = new Button();
            label2 = new Label();
            lblExibirNome = new Label();
            label1 = new Label();
            btnSobre = new Button();
            lblNum = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(btnEncerrar);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblExibirNome);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 114);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btnEncerrar
            // 
            btnEncerrar.BackColor = Color.Red;
            btnEncerrar.FlatStyle = FlatStyle.Popup;
            btnEncerrar.Font = new Font("Segoe UI Symbol", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEncerrar.ForeColor = Color.White;
            btnEncerrar.Location = new Point(668, 25);
            btnEncerrar.Name = "btnEncerrar";
            btnEncerrar.Size = new Size(109, 40);
            btnEncerrar.TabIndex = 3;
            btnEncerrar.Text = "Encerrar";
            btnEncerrar.UseVisualStyleBackColor = false;
            btnEncerrar.Click += btnEncerrar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(42, 78);
            label2.Name = "label2";
            label2.Size = new Size(41, 25);
            label2.TabIndex = 2;
            label2.Text = "Olá";
            // 
            // lblExibirNome
            // 
            lblExibirNome.AutoSize = true;
            lblExibirNome.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblExibirNome.ForeColor = Color.White;
            lblExibirNome.Location = new Point(93, 78);
            lblExibirNome.Name = "lblExibirNome";
            lblExibirNome.Size = new Size(0, 25);
            lblExibirNome.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(30, 20);
            label1.Name = "label1";
            label1.Size = new Size(271, 45);
            label1.TabIndex = 0;
            label1.Text = "Tela Principal";
            // 
            // btnSobre
            // 
            btnSobre.Font = new Font("Segoe UI Symbol", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSobre.Location = new Point(637, 393);
            btnSobre.Name = "btnSobre";
            btnSobre.Size = new Size(114, 45);
            btnSobre.TabIndex = 1;
            btnSobre.Text = "Sobre";
            btnSobre.UseVisualStyleBackColor = true;
            btnSobre.Click += btnSobre_Click;
            // 
            // lblNum
            // 
            lblNum.AutoSize = true;
            lblNum.Location = new Point(-6, 439);
            lblNum.Name = "lblNum";
            lblNum.Size = new Size(0, 15);
            lblNum.TabIndex = 2;
            // 
            // F_Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblNum);
            Controls.Add(btnSobre);
            Controls.Add(panel1);
            Name = "F_Principal";
            Text = "TelaPrincipal";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label lblExibirNome;
        private Button btnEncerrar;
        private Button btnSobre;
        private Label lblNum;
    }
}