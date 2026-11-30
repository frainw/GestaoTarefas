namespace GestaoTarefas.GUI
{
    partial class FormPrincipal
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
			flowLayoutPanel1 = new FlowLayoutPanel();
			btnGestao = new Button();
			pnlGestao = new Panel();
			btnProjetos = new Button();
			btnTarefas = new Button();
			btnSobre = new Button();
			pnlSobre = new Panel();
			btnSobreNos = new Button();
			btnSair = new Button();
			pnlSair = new Panel();
			btnSairWindowns = new Button();
			btnSairLogin = new Button();
			pnlPrincipal = new Panel();
			flowLayoutPanel1.SuspendLayout();
			pnlGestao.SuspendLayout();
			pnlSobre.SuspendLayout();
			pnlSair.SuspendLayout();
			SuspendLayout();
			// 
			// flowLayoutPanel1
			// 
			flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			flowLayoutPanel1.BackColor = Color.Silver;
			flowLayoutPanel1.BackgroundImageLayout = ImageLayout.None;
			flowLayoutPanel1.Controls.Add(btnGestao);
			flowLayoutPanel1.Controls.Add(pnlGestao);
			flowLayoutPanel1.Controls.Add(btnSobre);
			flowLayoutPanel1.Controls.Add(pnlSobre);
			flowLayoutPanel1.Controls.Add(btnSair);
			flowLayoutPanel1.Controls.Add(pnlSair);
			flowLayoutPanel1.Location = new Point(-6, -1);
			flowLayoutPanel1.Margin = new Padding(3, 3, 3, 0);
			flowLayoutPanel1.Name = "flowLayoutPanel1";
			flowLayoutPanel1.Size = new Size(246, 487);
			flowLayoutPanel1.TabIndex = 0;
			// 
			// btnGestao
			// 
			btnGestao.BackColor = Color.Silver;
			btnGestao.FlatAppearance.BorderSize = 0;
			btnGestao.FlatStyle = FlatStyle.Flat;
			btnGestao.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnGestao.Location = new Point(3, 3);
			btnGestao.Margin = new Padding(3, 3, 3, 0);
			btnGestao.Name = "btnGestao";
			btnGestao.Size = new Size(243, 35);
			btnGestao.TabIndex = 0;
			btnGestao.Text = " Gestâo de tarefas";
			btnGestao.TextAlign = ContentAlignment.MiddleLeft;
			btnGestao.UseVisualStyleBackColor = false;
			btnGestao.Click += btnGestao_Click;
			// 
			// pnlGestao
			// 
			pnlGestao.BackColor = Color.DarkGray;
			pnlGestao.Controls.Add(btnProjetos);
			pnlGestao.Controls.Add(btnTarefas);
			pnlGestao.Location = new Point(3, 38);
			pnlGestao.Margin = new Padding(3, 0, 3, 0);
			pnlGestao.Name = "pnlGestao";
			pnlGestao.Size = new Size(291, 60);
			pnlGestao.TabIndex = 1;
			// 
			// btnProjetos
			// 
			btnProjetos.BackColor = Color.DarkGray;
			btnProjetos.FlatAppearance.BorderSize = 0;
			btnProjetos.FlatStyle = FlatStyle.Flat;
			btnProjetos.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnProjetos.Location = new Point(3, 30);
			btnProjetos.Name = "btnProjetos";
			btnProjetos.Size = new Size(245, 26);
			btnProjetos.TabIndex = 1;
			btnProjetos.Text = "  Meus projetos";
			btnProjetos.TextAlign = ContentAlignment.MiddleLeft;
			btnProjetos.UseVisualStyleBackColor = false;
			btnProjetos.Click += btnProjetos_Click;
			// 
			// btnTarefas
			// 
			btnTarefas.BackColor = Color.DarkGray;
			btnTarefas.FlatAppearance.BorderSize = 0;
			btnTarefas.FlatStyle = FlatStyle.Flat;
			btnTarefas.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnTarefas.Location = new Point(3, 3);
			btnTarefas.Name = "btnTarefas";
			btnTarefas.Size = new Size(245, 26);
			btnTarefas.TabIndex = 0;
			btnTarefas.Text = "  Minhas tarefas";
			btnTarefas.TextAlign = ContentAlignment.MiddleLeft;
			btnTarefas.UseVisualStyleBackColor = false;
			btnTarefas.Click += btnTarefas_Click;
			// 
			// btnSobre
			// 
			btnSobre.BackColor = Color.Silver;
			btnSobre.FlatAppearance.BorderSize = 0;
			btnSobre.FlatStyle = FlatStyle.Flat;
			btnSobre.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnSobre.Location = new Point(3, 98);
			btnSobre.Margin = new Padding(3, 0, 3, 0);
			btnSobre.Name = "btnSobre";
			btnSobre.Size = new Size(243, 41);
			btnSobre.TabIndex = 6;
			btnSobre.Text = " Sobre Nós";
			btnSobre.TextAlign = ContentAlignment.MiddleLeft;
			btnSobre.UseVisualStyleBackColor = false;
			btnSobre.Click += btnSobre_Click;
			// 
			// pnlSobre
			// 
			pnlSobre.BackColor = Color.DarkGray;
			pnlSobre.Controls.Add(btnSobreNos);
			pnlSobre.Location = new Point(3, 139);
			pnlSobre.Margin = new Padding(3, 0, 3, 0);
			pnlSobre.Name = "pnlSobre";
			pnlSobre.Size = new Size(291, 36);
			pnlSobre.TabIndex = 7;
			// 
			// btnSobreNos
			// 
			btnSobreNos.BackColor = Color.DarkGray;
			btnSobreNos.FlatAppearance.BorderSize = 0;
			btnSobreNos.FlatStyle = FlatStyle.Flat;
			btnSobreNos.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnSobreNos.Location = new Point(3, 3);
			btnSobreNos.Name = "btnSobreNos";
			btnSobreNos.Size = new Size(233, 26);
			btnSobreNos.TabIndex = 0;
			btnSobreNos.Text = " Sobre Nós";
			btnSobreNos.TextAlign = ContentAlignment.MiddleLeft;
			btnSobreNos.UseVisualStyleBackColor = false;
			btnSobreNos.Click += btnSobreNos_Click;
			// 
			// btnSair
			// 
			btnSair.BackColor = Color.Silver;
			btnSair.FlatAppearance.BorderSize = 0;
			btnSair.FlatStyle = FlatStyle.Flat;
			btnSair.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnSair.Location = new Point(3, 175);
			btnSair.Margin = new Padding(3, 0, 3, 0);
			btnSair.Name = "btnSair";
			btnSair.Size = new Size(243, 41);
			btnSair.TabIndex = 9;
			btnSair.Text = " Sair";
			btnSair.TextAlign = ContentAlignment.MiddleLeft;
			btnSair.UseVisualStyleBackColor = false;
			btnSair.Click += btnSair_Click;
			// 
			// pnlSair
			// 
			pnlSair.BackColor = Color.DarkGray;
			pnlSair.Controls.Add(btnSairWindowns);
			pnlSair.Controls.Add(btnSairLogin);
			pnlSair.Location = new Point(3, 216);
			pnlSair.Margin = new Padding(3, 0, 3, 0);
			pnlSair.Name = "pnlSair";
			pnlSair.Size = new Size(291, 60);
			pnlSair.TabIndex = 8;
			// 
			// btnSairWindowns
			// 
			btnSairWindowns.BackColor = Color.DarkGray;
			btnSairWindowns.FlatAppearance.BorderSize = 0;
			btnSairWindowns.FlatStyle = FlatStyle.Flat;
			btnSairWindowns.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnSairWindowns.Location = new Point(3, 30);
			btnSairWindowns.Name = "btnSairWindowns";
			btnSairWindowns.Size = new Size(245, 26);
			btnSairWindowns.TabIndex = 1;
			btnSairWindowns.Text = "  Sair para o Windowns";
			btnSairWindowns.TextAlign = ContentAlignment.MiddleLeft;
			btnSairWindowns.UseVisualStyleBackColor = false;
			btnSairWindowns.Click += btnSairWindowns_Click;
			// 
			// btnSairLogin
			// 
			btnSairLogin.BackColor = Color.DarkGray;
			btnSairLogin.FlatAppearance.BorderSize = 0;
			btnSairLogin.FlatStyle = FlatStyle.Flat;
			btnSairLogin.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnSairLogin.Location = new Point(3, 3);
			btnSairLogin.Name = "btnSairLogin";
			btnSairLogin.Size = new Size(245, 26);
			btnSairLogin.TabIndex = 0;
			btnSairLogin.Text = "  Sair para o login";
			btnSairLogin.TextAlign = ContentAlignment.MiddleLeft;
			btnSairLogin.UseVisualStyleBackColor = false;
			btnSairLogin.Click += btnSairLogin_Click;
			// 
			// pnlPrincipal
			// 
			pnlPrincipal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlPrincipal.AutoSize = true;
			pnlPrincipal.BackColor = Color.Gray;
			pnlPrincipal.Location = new Point(239, -1);
			pnlPrincipal.Name = "pnlPrincipal";
			pnlPrincipal.Size = new Size(574, 484);
			pnlPrincipal.TabIndex = 1;
			// 
			// FormPrincipal
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(813, 484);
			Controls.Add(flowLayoutPanel1);
			Controls.Add(pnlPrincipal);
			Icon = (Icon)resources.GetObject("$this.Icon");
			IsMdiContainer = true;
			Name = "FormPrincipal";
			Text = "Hub";
			FormClosing += FormPrincipal_FormClosing;
			flowLayoutPanel1.ResumeLayout(false);
			pnlGestao.ResumeLayout(false);
			pnlSobre.ResumeLayout(false);
			pnlSair.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion
		private Panel pnlGestao;
        private Button btnGestao;
        private Button btnProjetos;
        private Button btnTarefas;
        private Panel pnlSobre;
        private Button btnSobre;
        private Panel pnlPrincipal;
        private FlowLayoutPanel flowLayoutPanel1;
		private Button btnSair;
		private Panel pnlSair;
		private Button btnSairWindowns;
		private Button btnSairLogin;
		private Button btnSobreNos;
	}
}