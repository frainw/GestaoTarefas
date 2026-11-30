namespace GestaoTarefas.GUI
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
			pnlTarefas = new Panel();
			tbcTarefas = new TabControl();
			tbpAdicionar = new TabPage();
			gpbAdicionar = new GroupBox();
			btnAdicionarTarefa = new Button();
			btnLimparTarefa = new Button();
			label11 = new Label();
			cmbEstadoTarefa = new ComboBox();
			label10 = new Label();
			label9 = new Label();
			dtpTermino = new DateTimePicker();
			dtpInicio = new DateTimePicker();
			label8 = new Label();
			txtDescricaoTarefa = new TextBox();
			label7 = new Label();
			cmbColaboradorTarefa = new ComboBox();
			label6 = new Label();
			cmbProjetoTarefa = new ComboBox();
			tbpFiltros = new TabPage();
			gpbFiltros = new GroupBox();
			btnLimparFiltro = new Button();
			btnAplicarFiltro = new Button();
			radConcluidas = new RadioButton();
			label3 = new Label();
			radNaoConcluidas = new RadioButton();
			radTodas = new RadioButton();
			label2 = new Label();
			cmbColaboradoresFiltro = new ComboBox();
			cmbProjetoFiltro = new ComboBox();
			label1 = new Label();
			txtPesquisa = new TextBox();
			clbTarefas = new CheckedListBox();
			pnlTarefas.SuspendLayout();
			tbcTarefas.SuspendLayout();
			tbpAdicionar.SuspendLayout();
			gpbAdicionar.SuspendLayout();
			tbpFiltros.SuspendLayout();
			gpbFiltros.SuspendLayout();
			SuspendLayout();
			// 
			// pnlTarefas
			// 
			pnlTarefas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			pnlTarefas.Controls.Add(tbcTarefas);
			pnlTarefas.Controls.Add(label1);
			pnlTarefas.Controls.Add(txtPesquisa);
			pnlTarefas.Controls.Add(clbTarefas);
			pnlTarefas.Location = new Point(0, 1);
			pnlTarefas.Name = "pnlTarefas";
			pnlTarefas.Size = new Size(914, 492);
			pnlTarefas.TabIndex = 0;
			// 
			// tbcTarefas
			// 
			tbcTarefas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			tbcTarefas.Controls.Add(tbpAdicionar);
			tbcTarefas.Controls.Add(tbpFiltros);
			tbcTarefas.Location = new Point(500, 3);
			tbcTarefas.Name = "tbcTarefas";
			tbcTarefas.SelectedIndex = 0;
			tbcTarefas.Size = new Size(411, 489);
			tbcTarefas.TabIndex = 12;
			// 
			// tbpAdicionar
			// 
			tbpAdicionar.Controls.Add(gpbAdicionar);
			tbpAdicionar.Location = new Point(4, 24);
			tbpAdicionar.Name = "tbpAdicionar";
			tbpAdicionar.Padding = new Padding(3);
			tbpAdicionar.Size = new Size(403, 461);
			tbpAdicionar.TabIndex = 0;
			tbpAdicionar.Text = "Adicionar Tarefa";
			tbpAdicionar.UseVisualStyleBackColor = true;
			// 
			// gpbAdicionar
			// 
			gpbAdicionar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			gpbAdicionar.Controls.Add(btnAdicionarTarefa);
			gpbAdicionar.Controls.Add(btnLimparTarefa);
			gpbAdicionar.Controls.Add(label11);
			gpbAdicionar.Controls.Add(cmbEstadoTarefa);
			gpbAdicionar.Controls.Add(label10);
			gpbAdicionar.Controls.Add(label9);
			gpbAdicionar.Controls.Add(dtpTermino);
			gpbAdicionar.Controls.Add(dtpInicio);
			gpbAdicionar.Controls.Add(label8);
			gpbAdicionar.Controls.Add(txtDescricaoTarefa);
			gpbAdicionar.Controls.Add(label7);
			gpbAdicionar.Controls.Add(cmbColaboradorTarefa);
			gpbAdicionar.Controls.Add(label6);
			gpbAdicionar.Controls.Add(cmbProjetoTarefa);
			gpbAdicionar.Location = new Point(6, 6);
			gpbAdicionar.Name = "gpbAdicionar";
			gpbAdicionar.Size = new Size(394, 449);
			gpbAdicionar.TabIndex = 0;
			gpbAdicionar.TabStop = false;
			gpbAdicionar.Text = "Adicionar Tarefas";
			// 
			// btnAdicionarTarefa
			// 
			btnAdicionarTarefa.Anchor = AnchorStyles.Bottom;
			btnAdicionarTarefa.Location = new Point(306, 415);
			btnAdicionarTarefa.Name = "btnAdicionarTarefa";
			btnAdicionarTarefa.Size = new Size(85, 31);
			btnAdicionarTarefa.TabIndex = 19;
			btnAdicionarTarefa.Text = "Adicionar";
			btnAdicionarTarefa.UseVisualStyleBackColor = true;
			btnAdicionarTarefa.Click += btnAdicionarTarefa_Click_1;
			// 
			// btnLimparTarefa
			// 
			btnLimparTarefa.Anchor = AnchorStyles.Bottom;
			btnLimparTarefa.Location = new Point(215, 415);
			btnLimparTarefa.Name = "btnLimparTarefa";
			btnLimparTarefa.Size = new Size(85, 31);
			btnLimparTarefa.TabIndex = 18;
			btnLimparTarefa.Text = "Limpar";
			btnLimparTarefa.UseVisualStyleBackColor = true;
			btnLimparTarefa.Click += btnLimparTarefa_Click;
			// 
			// label11
			// 
			label11.AutoSize = true;
			label11.Location = new Point(194, 129);
			label11.Name = "label11";
			label11.Size = new Size(42, 15);
			label11.TabIndex = 11;
			label11.Text = "Estado";
			// 
			// cmbEstadoTarefa
			// 
			cmbEstadoTarefa.FormattingEnabled = true;
			cmbEstadoTarefa.Location = new Point(194, 147);
			cmbEstadoTarefa.Name = "cmbEstadoTarefa";
			cmbEstadoTarefa.Size = new Size(185, 23);
			cmbEstadoTarefa.TabIndex = 10;
			// 
			// label10
			// 
			label10.AutoSize = true;
			label10.Location = new Point(138, 180);
			label10.Name = "label10";
			label10.Size = new Size(50, 15);
			label10.TabIndex = 9;
			label10.Text = "Termino";
			// 
			// label9
			// 
			label9.AutoSize = true;
			label9.Location = new Point(6, 180);
			label9.Name = "label9";
			label9.Size = new Size(36, 15);
			label9.TabIndex = 8;
			label9.Text = "Inicio";
			// 
			// dtpTermino
			// 
			dtpTermino.Format = DateTimePickerFormat.Short;
			dtpTermino.Location = new Point(138, 198);
			dtpTermino.Name = "dtpTermino";
			dtpTermino.Size = new Size(112, 23);
			dtpTermino.TabIndex = 7;
			// 
			// dtpInicio
			// 
			dtpInicio.Format = DateTimePickerFormat.Short;
			dtpInicio.Location = new Point(6, 198);
			dtpInicio.Name = "dtpInicio";
			dtpInicio.Size = new Size(112, 23);
			dtpInicio.TabIndex = 6;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(6, 19);
			label8.Name = "label8";
			label8.Size = new Size(58, 15);
			label8.TabIndex = 5;
			label8.Text = "Descrição";
			// 
			// txtDescricaoTarefa
			// 
			txtDescricaoTarefa.Location = new Point(6, 37);
			txtDescricaoTarefa.Name = "txtDescricaoTarefa";
			txtDescricaoTarefa.Size = new Size(385, 23);
			txtDescricaoTarefa.TabIndex = 4;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(6, 129);
			label7.Name = "label7";
			label7.Size = new Size(73, 15);
			label7.TabIndex = 3;
			label7.Text = "Colaborador";
			// 
			// cmbColaboradorTarefa
			// 
			cmbColaboradorTarefa.FormattingEnabled = true;
			cmbColaboradorTarefa.Location = new Point(6, 147);
			cmbColaboradorTarefa.Name = "cmbColaboradorTarefa";
			cmbColaboradorTarefa.Size = new Size(182, 23);
			cmbColaboradorTarefa.TabIndex = 2;
			cmbColaboradorTarefa.SelectedIndexChanged += cmbColaboradorTarefa_SelectedIndexChanged;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(6, 74);
			label6.Name = "label6";
			label6.Size = new Size(50, 15);
			label6.TabIndex = 1;
			label6.Text = "Projetos";
			// 
			// cmbProjetoTarefa
			// 
			cmbProjetoTarefa.FormattingEnabled = true;
			cmbProjetoTarefa.Location = new Point(6, 92);
			cmbProjetoTarefa.Name = "cmbProjetoTarefa";
			cmbProjetoTarefa.Size = new Size(385, 23);
			cmbProjetoTarefa.TabIndex = 0;
			cmbProjetoTarefa.SelectedIndexChanged += cmbProjetoTarefa_SelectedIndexChanged_1;
			// 
			// tbpFiltros
			// 
			tbpFiltros.Controls.Add(gpbFiltros);
			tbpFiltros.Location = new Point(4, 24);
			tbpFiltros.Name = "tbpFiltros";
			tbpFiltros.Padding = new Padding(3);
			tbpFiltros.Size = new Size(403, 461);
			tbpFiltros.TabIndex = 2;
			tbpFiltros.Text = "Filtro";
			tbpFiltros.UseVisualStyleBackColor = true;
			// 
			// gpbFiltros
			// 
			gpbFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			gpbFiltros.Controls.Add(btnLimparFiltro);
			gpbFiltros.Controls.Add(btnAplicarFiltro);
			gpbFiltros.Controls.Add(radConcluidas);
			gpbFiltros.Controls.Add(label3);
			gpbFiltros.Controls.Add(radNaoConcluidas);
			gpbFiltros.Controls.Add(radTodas);
			gpbFiltros.Controls.Add(label2);
			gpbFiltros.Controls.Add(cmbColaboradoresFiltro);
			gpbFiltros.Controls.Add(cmbProjetoFiltro);
			gpbFiltros.Location = new Point(6, 6);
			gpbFiltros.Name = "gpbFiltros";
			gpbFiltros.Size = new Size(401, 452);
			gpbFiltros.TabIndex = 10;
			gpbFiltros.TabStop = false;
			gpbFiltros.Text = "Filtros";
			// 
			// btnLimparFiltro
			// 
			btnLimparFiltro.Anchor = AnchorStyles.Bottom;
			btnLimparFiltro.Location = new Point(214, 415);
			btnLimparFiltro.Name = "btnLimparFiltro";
			btnLimparFiltro.Size = new Size(85, 31);
			btnLimparFiltro.TabIndex = 16;
			btnLimparFiltro.Text = "Limpar";
			btnLimparFiltro.UseVisualStyleBackColor = true;
			// 
			// btnAplicarFiltro
			// 
			btnAplicarFiltro.Anchor = AnchorStyles.Bottom;
			btnAplicarFiltro.Location = new Point(305, 415);
			btnAplicarFiltro.Name = "btnAplicarFiltro";
			btnAplicarFiltro.Size = new Size(85, 31);
			btnAplicarFiltro.TabIndex = 15;
			btnAplicarFiltro.Text = "Aplicar";
			btnAplicarFiltro.UseVisualStyleBackColor = true;
			// 
			// radConcluidas
			// 
			radConcluidas.Anchor = AnchorStyles.None;
			radConcluidas.AutoSize = true;
			radConcluidas.Location = new Point(6, 186);
			radConcluidas.Name = "radConcluidas";
			radConcluidas.Size = new Size(84, 19);
			radConcluidas.TabIndex = 14;
			radConcluidas.TabStop = true;
			radConcluidas.Text = "Concluidas";
			radConcluidas.UseVisualStyleBackColor = true;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(6, 74);
			label3.Name = "label3";
			label3.Size = new Size(84, 15);
			label3.TabIndex = 13;
			label3.Text = "Colaboradores";
			// 
			// radNaoConcluidas
			// 
			radNaoConcluidas.Anchor = AnchorStyles.None;
			radNaoConcluidas.AutoSize = true;
			radNaoConcluidas.Location = new Point(6, 160);
			radNaoConcluidas.Name = "radNaoConcluidas";
			radNaoConcluidas.Size = new Size(107, 19);
			radNaoConcluidas.TabIndex = 5;
			radNaoConcluidas.Text = "Não concluídas";
			radNaoConcluidas.UseVisualStyleBackColor = true;
			radNaoConcluidas.CheckedChanged += radNaoConcluidas_CheckedChanged;
			// 
			// radTodas
			// 
			radTodas.Anchor = AnchorStyles.None;
			radTodas.AutoSize = true;
			radTodas.Checked = true;
			radTodas.Location = new Point(6, 135);
			radTodas.Name = "radTodas";
			radTodas.Size = new Size(55, 19);
			radTodas.TabIndex = 9;
			radTodas.TabStop = true;
			radTodas.Text = "Todas";
			radTodas.UseVisualStyleBackColor = true;
			radTodas.CheckedChanged += radTodas_CheckedChanged;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(6, 19);
			label2.Name = "label2";
			label2.Size = new Size(50, 15);
			label2.TabIndex = 12;
			label2.Text = "Projetos";
			// 
			// cmbColaboradoresFiltro
			// 
			cmbColaboradoresFiltro.FormattingEnabled = true;
			cmbColaboradoresFiltro.Location = new Point(6, 92);
			cmbColaboradoresFiltro.Name = "cmbColaboradoresFiltro";
			cmbColaboradoresFiltro.Size = new Size(385, 23);
			cmbColaboradoresFiltro.TabIndex = 11;
			// 
			// cmbProjetoFiltro
			// 
			cmbProjetoFiltro.FormattingEnabled = true;
			cmbProjetoFiltro.Location = new Point(6, 37);
			cmbProjetoFiltro.Name = "cmbProjetoFiltro";
			cmbProjetoFiltro.Size = new Size(384, 23);
			cmbProjetoFiltro.TabIndex = 10;
			cmbProjetoFiltro.SelectedIndexChanged += cmbProjetoFiltro_SelectedIndexChanged;
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			label1.AutoSize = true;
			label1.Location = new Point(12, 8);
			label1.Name = "label1";
			label1.Size = new Size(60, 15);
			label1.TabIndex = 6;
			label1.Text = "Pesquisar:";
			// 
			// txtPesquisa
			// 
			txtPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			txtPesquisa.Location = new Point(12, 26);
			txtPesquisa.Name = "txtPesquisa";
			txtPesquisa.Size = new Size(482, 23);
			txtPesquisa.TabIndex = 1;
			txtPesquisa.KeyUp += txtPesquisa_KeyUp;
			// 
			// clbTarefas
			// 
			clbTarefas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			clbTarefas.FormattingEnabled = true;
			clbTarefas.Location = new Point(12, 70);
			clbTarefas.Name = "clbTarefas";
			clbTarefas.Size = new Size(482, 400);
			clbTarefas.TabIndex = 0;
			clbTarefas.ItemCheck += clbTarefas_ItemCheck;
			// 
			// FormTarefas
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(912, 492);
			Controls.Add(pnlTarefas);
			Icon = (Icon)resources.GetObject("$this.Icon");
			MinimumSize = new Size(575, 531);
			Name = "FormTarefas";
			Text = "Gestão tarefas";
			pnlTarefas.ResumeLayout(false);
			pnlTarefas.PerformLayout();
			tbcTarefas.ResumeLayout(false);
			tbpAdicionar.ResumeLayout(false);
			gpbAdicionar.ResumeLayout(false);
			gpbAdicionar.PerformLayout();
			tbpFiltros.ResumeLayout(false);
			gpbFiltros.ResumeLayout(false);
			gpbFiltros.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Panel pnlTarefas;
        private CheckedListBox clbTarefas;
        private Button btnAdicionar;
        private TextBox txtPesquisa;
        private Label label1;
		private TabControl tbcTarefas;
		private TabPage tbpAdicionar;
		private GroupBox gpbAdicionar;
		private Button btnAdicionarTarefa;
		private Button btnLimparTarefa;
		private Label label11;
		private ComboBox cmbEstadoTarefa;
		private Label label10;
		private Label label9;
		private DateTimePicker dtpTermino;
		private DateTimePicker dtpInicio;
		private Label label8;
		private TextBox txtDescricaoTarefa;
		private Label label7;
		private ComboBox cmbColaboradorTarefa;
		private Label label6;
		private ComboBox cmbProjetoTarefa;
		private TabPage tbpFiltros;
		private GroupBox gpbFiltros;
		private Button btnLimparFiltro;
		private Button btnAplicarFiltro;
		private RadioButton radConcluidas;
		private Label label3;
		private RadioButton radNaoConcluidas;
		private RadioButton radTodas;
		private Label label2;
		private ComboBox cmbColaboradoresFiltro;
		private ComboBox cmbProjetoFiltro;
	}
}
