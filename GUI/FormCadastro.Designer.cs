namespace GestaoTarefas.GUI
{
	partial class FormCadastro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCadastro));
            txtNome = new TextBox();
            txtUsuario = new TextBox();
            btnConfirmar = new Button();
            btnLimpar = new Button();
            lblUsuario = new Label();
            lblSenha = new Label();
            lblError = new Label();
            pictureBox1 = new PictureBox();
            btnCancelar = new Button();
            txtSenha = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtConfSenha = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(34, 112);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(329, 25);
            txtNome.TabIndex = 0;
            txtNome.KeyUp += txtNome_KeyUp;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(34, 160);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(329, 25);
            txtUsuario.TabIndex = 1;
            txtUsuario.KeyUp += txtUsuario_KeyUp;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(53, 325);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 26);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(157, 325);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 26);
            btnLimpar.TabIndex = 3;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(34, 140);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(53, 17);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Usuario";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(34, 188);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(43, 17);
            lblSenha.TabIndex = 5;
            lblSenha.Text = "Senha";
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(34, 295);
            lblError.Name = "lblError";
            lblError.Size = new Size(277, 17);
            lblError.TabIndex = 6;
            lblError.Text = "Usuario indisponivel tente outra combinação!!";
            lblError.Visible = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(20, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 69);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(266, 325);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 26);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(34, 208);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '•';
            txtSenha.Size = new Size(329, 25);
            txtSenha.TabIndex = 9;
            txtSenha.KeyUp += txtSenha_KeyUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 92);
            label1.Name = "label1";
            label1.Size = new Size(44, 17);
            label1.TabIndex = 10;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 236);
            label2.Name = "label2";
            label2.Size = new Size(104, 17);
            label2.TabIndex = 11;
            label2.Text = "Confirmar senha";
            // 
            // txtConfSenha
            // 
            txtConfSenha.Location = new Point(34, 256);
            txtConfSenha.Name = "txtConfSenha";
            txtConfSenha.PasswordChar = '•';
            txtConfSenha.Size = new Size(329, 25);
            txtConfSenha.TabIndex = 12;
            txtConfSenha.KeyUp += txtConfSenha_KeyUp;
            // 
            // FormCadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 380);
            Controls.Add(txtConfSenha);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSenha);
            Controls.Add(btnCancelar);
            Controls.Add(pictureBox1);
            Controls.Add(lblError);
            Controls.Add(lblSenha);
            Controls.Add(lblUsuario);
            Controls.Add(btnLimpar);
            Controls.Add(btnConfirmar);
            Controls.Add(txtUsuario);
            Controls.Add(txtNome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(528, 419);
            Name = "FormCadastro";
            Text = "Cadastro";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
		private TextBox txtUsuario;
		private Button btnConfirmar;
		private Button btnLimpar;
		private Label lblUsuario;
		private Label lblSenha;
		private Label lblError;
		private PictureBox pictureBox1;
		private Button btnCancelar;
        private TextBox txtSenha;
        private Label label1;
        private Label label2;
        private TextBox txtConfSenha;
    }
}