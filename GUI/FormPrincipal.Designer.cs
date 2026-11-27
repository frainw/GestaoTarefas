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
            pnlMenu = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnGestao = new Button();
            pnlGestao = new Panel();
            btnProjetos = new Button();
            btnTarefas = new Button();
            btnSair = new Button();
            pnlSair = new Panel();
            btnLogin = new Button();
            btnFechar = new Button();
            pnlPrincipal = new Panel();
            pnlMenu.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            pnlGestao.SuspendLayout();
            pnlSair.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlMenu.BackColor = Color.LightGray;
            pnlMenu.Controls.Add(flowLayoutPanel1);
            pnlMenu.Location = new Point(0, -4);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(251, 487);
            pnlMenu.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnGestao);
            flowLayoutPanel1.Controls.Add(pnlGestao);
            flowLayoutPanel1.Controls.Add(btnSair);
            flowLayoutPanel1.Controls.Add(pnlSair);
            flowLayoutPanel1.Location = new Point(0, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(248, 484);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // btnGestao
            // 
            btnGestao.BackColor = Color.LightGray;
            btnGestao.FlatAppearance.BorderSize = 0;
            btnGestao.FlatStyle = FlatStyle.Flat;
            btnGestao.Location = new Point(3, 3);
            btnGestao.Name = "btnGestao";
            btnGestao.Size = new Size(239, 35);
            btnGestao.TabIndex = 0;
            btnGestao.Text = "Gestâo de tarefas";
            btnGestao.UseVisualStyleBackColor = false;
            btnGestao.Click += btnGestao_Click;
            // 
            // pnlGestao
            // 
            pnlGestao.BackColor = Color.DarkGray;
            pnlGestao.Controls.Add(btnProjetos);
            pnlGestao.Controls.Add(btnTarefas);
            pnlGestao.Location = new Point(3, 44);
            pnlGestao.Name = "pnlGestao";
            pnlGestao.Size = new Size(248, 60);
            pnlGestao.TabIndex = 1;
            // 
            // btnProjetos
            // 
            btnProjetos.BackColor = Color.DarkGray;
            btnProjetos.FlatAppearance.BorderSize = 0;
            btnProjetos.FlatStyle = FlatStyle.Flat;
            btnProjetos.Location = new Point(3, 30);
            btnProjetos.Name = "btnProjetos";
            btnProjetos.Size = new Size(233, 26);
            btnProjetos.TabIndex = 1;
            btnProjetos.Text = "Meus projetos";
            btnProjetos.TextAlign = ContentAlignment.MiddleLeft;
            btnProjetos.UseVisualStyleBackColor = false;
            // 
            // btnTarefas
            // 
            btnTarefas.BackColor = Color.DarkGray;
            btnTarefas.FlatAppearance.BorderSize = 0;
            btnTarefas.FlatStyle = FlatStyle.Flat;
            btnTarefas.Location = new Point(3, 3);
            btnTarefas.Name = "btnTarefas";
            btnTarefas.Size = new Size(245, 26);
            btnTarefas.TabIndex = 0;
            btnTarefas.Text = "Minhas tarefas";
            btnTarefas.TextAlign = ContentAlignment.MiddleLeft;
            btnTarefas.UseVisualStyleBackColor = false;
            btnTarefas.Click += btnTarefas_Click;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.LightGray;
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Location = new Point(3, 110);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(239, 35);
            btnSair.TabIndex = 6;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            // 
            // pnlSair
            // 
            pnlSair.BackColor = Color.DarkGray;
            pnlSair.Controls.Add(btnLogin);
            pnlSair.Controls.Add(btnFechar);
            pnlSair.Location = new Point(3, 151);
            pnlSair.Name = "pnlSair";
            pnlSair.Size = new Size(248, 60);
            pnlSair.TabIndex = 7;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.DarkGray;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Location = new Point(3, 30);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(233, 26);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Sair para o login";
            btnLogin.TextAlign = ContentAlignment.MiddleLeft;
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // btnFechar
            // 
            btnFechar.BackColor = Color.DarkGray;
            btnFechar.FlatAppearance.BorderSize = 0;
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.Location = new Point(3, 3);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(233, 26);
            btnFechar.TabIndex = 0;
            btnFechar.Text = "Sair para o windowns";
            btnFechar.TextAlign = ContentAlignment.MiddleLeft;
            btnFechar.UseVisualStyleBackColor = false;
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.Location = new Point(248, -1);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.Size = new Size(725, 484);
            pnlPrincipal.TabIndex = 1;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 484);
            Controls.Add(pnlPrincipal);
            Controls.Add(pnlMenu);
            Name = "FormPrincipal";
            Text = "Hub";
            pnlMenu.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            pnlGestao.ResumeLayout(false);
            pnlSair.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlGestao;
        private Button btnGestao;
        private Button btnProjetos;
        private Button btnTarefas;
        private Panel pnlSair;
        private Button btnLogin;
        private Button btnFechar;
        private Button btnSair;
        private Panel pnlPrincipal;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}