namespace ProtoTask
{
    partial class FormTarefas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTarefas));
            panel1 = new Panel();
            radNaoConcluidas = new RadioButton();
            radTodas = new RadioButton();
            btnExcluir = new Button();
            groupBox1 = new GroupBox();
            lblError = new Label();
            label1 = new Label();
            btnAdicionar = new Button();
            dtpLimite = new DateTimePicker();
            txtPesquisa = new TextBox();
            clbTarefas = new CheckedListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(radNaoConcluidas);
            panel1.Controls.Add(radTodas);
            panel1.Controls.Add(btnExcluir);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnAdicionar);
            panel1.Controls.Add(dtpLimite);
            panel1.Controls.Add(txtPesquisa);
            panel1.Controls.Add(clbTarefas);
            panel1.Location = new Point(0, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(668, 561);
            panel1.TabIndex = 0;
            // 
            // radNaoConcluidas
            // 
            radNaoConcluidas.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            radNaoConcluidas.AutoSize = true;
            radNaoConcluidas.Location = new Point(451, 527);
            radNaoConcluidas.Name = "radNaoConcluidas";
            radNaoConcluidas.Size = new Size(116, 21);
            radNaoConcluidas.TabIndex = 5;
            radNaoConcluidas.Text = "Não concluídas";
            radNaoConcluidas.UseVisualStyleBackColor = true;
            radNaoConcluidas.CheckedChanged += radNaoConcluidas_CheckedChanged;
            // 
            // radTodas
            // 
            radTodas.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            radTodas.AutoSize = true;
            radTodas.Checked = true;
            radTodas.Location = new Point(573, 528);
            radTodas.Name = "radTodas";
            radTodas.Size = new Size(61, 21);
            radTodas.TabIndex = 9;
            radTodas.TabStop = true;
            radTodas.Text = "Todas";
            radTodas.UseVisualStyleBackColor = true;
            radTodas.CheckedChanged += radTodas_CheckedChanged;
            // 
            // btnExcluir
            // 
            btnExcluir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExcluir.Location = new Point(625, 42);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(20, 26);
            btnExcluir.TabIndex = 11;
            btnExcluir.Text = "-";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox1.Location = new Point(449, 519);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(192, 25);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // lblError
            // 
            lblError.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblError.AutoSize = true;
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(33, 527);
            lblError.Name = "lblError";
            lblError.Size = new Size(236, 17);
            lblError.TabIndex = 1;
            lblError.Text = "Preencha as informações corretamente";
            lblError.Visible = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(46, 45);
            label1.Name = "label1";
            label1.Size = new Size(67, 17);
            label1.TabIndex = 6;
            label1.Text = "Pesquisar:";
            // 
            // btnAdicionar
            // 
            btnAdicionar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdicionar.Location = new Point(599, 42);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(20, 25);
            btnAdicionar.TabIndex = 3;
            btnAdicionar.Text = "+";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // dtpLimite
            // 
            dtpLimite.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpLimite.Format = DateTimePickerFormat.Short;
            dtpLimite.Location = new Point(463, 39);
            dtpLimite.Name = "dtpLimite";
            dtpLimite.Size = new Size(114, 25);
            dtpLimite.TabIndex = 2;
            // 
            // txtPesquisa
            // 
            txtPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPesquisa.Location = new Point(119, 39);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.Size = new Size(330, 25);
            txtPesquisa.TabIndex = 1;
            txtPesquisa.KeyUp += txtPesquisa_KeyUp;
            // 
            // clbTarefas
            // 
            clbTarefas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            clbTarefas.FormattingEnabled = true;
            clbTarefas.Location = new Point(33, 112);
            clbTarefas.Name = "clbTarefas";
            clbTarefas.Size = new Size(601, 404);
            clbTarefas.TabIndex = 0;
            clbTarefas.ItemCheck += clbTarefas_ItemCheck;
            // 
            // FormTarefas
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 558);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(575, 597);
            Name = "FormTarefas";
            Text = "Gestão tarefas";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CheckedListBox clbTarefas;
        private Button btnAdicionar;
        private DateTimePicker dtpLimite;
        private TextBox txtPesquisa;
        private RadioButton radNaoConcluidas;
        private Label label1;
		private Label lblError;
		private RadioButton radTodas;
		private GroupBox groupBox1;
		private Button btnExcluir;
	}
}
