namespace GestaoTarefas.GUI
{
	partial class FormProjeto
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
			ListViewItem listViewItem1 = new ListViewItem("");
			ListViewItem listViewItem2 = new ListViewItem("");
			tbpAdicionarProjeto = new TabPage();
			groupBox4 = new GroupBox();
			lblError = new Label();
			gpbProjetos = new GroupBox();
			gpbDesempenho = new GroupBox();
			lblDesempenho = new Label();
			clbColaboradores = new CheckedListBox();
			btnLimpar = new Button();
			btnConfimar = new Button();
			dtpTermino = new DateTimePicker();
			label7 = new Label();
			label6 = new Label();
			dtpInicio = new DateTimePicker();
			txtNomeProjeto = new TextBox();
			label5 = new Label();
			tbpProjetos = new TabPage();
			groupBox1 = new GroupBox();
			ltvProjetos = new ListView();
			clhId = new ColumnHeader();
			clhNome = new ColumnHeader();
			gpbTarefas = new GroupBox();
			ltvTarefas = new ListView();
			columnHeader1 = new ColumnHeader();
			gpbDetalhes = new GroupBox();
			lblDetalhes = new Label();
			tbcProjetos = new TabControl();
			tbpAdicionarProjeto.SuspendLayout();
			groupBox4.SuspendLayout();
			gpbProjetos.SuspendLayout();
			gpbDesempenho.SuspendLayout();
			tbpProjetos.SuspendLayout();
			groupBox1.SuspendLayout();
			gpbTarefas.SuspendLayout();
			gpbDetalhes.SuspendLayout();
			tbcProjetos.SuspendLayout();
			SuspendLayout();
			// 
			// tbpAdicionarProjeto
			// 
			tbpAdicionarProjeto.Controls.Add(groupBox4);
			tbpAdicionarProjeto.Location = new Point(4, 24);
			tbpAdicionarProjeto.Name = "tbpAdicionarProjeto";
			tbpAdicionarProjeto.Padding = new Padding(3);
			tbpAdicionarProjeto.Size = new Size(789, 402);
			tbpAdicionarProjeto.TabIndex = 1;
			tbpAdicionarProjeto.Text = "Adicionar Projeto";
			tbpAdicionarProjeto.UseVisualStyleBackColor = true;
			// 
			// groupBox4
			// 
			groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			groupBox4.Controls.Add(lblError);
			groupBox4.Controls.Add(gpbProjetos);
			groupBox4.Controls.Add(btnLimpar);
			groupBox4.Controls.Add(btnConfimar);
			groupBox4.Controls.Add(dtpTermino);
			groupBox4.Controls.Add(label7);
			groupBox4.Controls.Add(label6);
			groupBox4.Controls.Add(dtpInicio);
			groupBox4.Controls.Add(txtNomeProjeto);
			groupBox4.Controls.Add(label5);
			groupBox4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
			groupBox4.Location = new Point(3, 0);
			groupBox4.Name = "groupBox4";
			groupBox4.Size = new Size(783, 402);
			groupBox4.TabIndex = 3;
			groupBox4.TabStop = false;
			groupBox4.Text = "Adicionar Projeto";
			// 
			// lblError
			// 
			lblError.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			lblError.AutoSize = true;
			lblError.ForeColor = Color.Red;
			lblError.Location = new Point(427, 130);
			lblError.Name = "lblError";
			lblError.Size = new Size(38, 17);
			lblError.TabIndex = 13;
			lblError.Text = "error";
			lblError.Visible = false;
			// 
			// gpbProjetos
			// 
			gpbProjetos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			gpbProjetos.Controls.Add(gpbDesempenho);
			gpbProjetos.Controls.Add(clbColaboradores);
			gpbProjetos.Location = new Point(6, 21);
			gpbProjetos.Name = "gpbProjetos";
			gpbProjetos.Size = new Size(415, 375);
			gpbProjetos.TabIndex = 10;
			gpbProjetos.TabStop = false;
			gpbProjetos.Text = "Adicionar Colaboradores";
			// 
			// gpbDesempenho
			// 
			gpbDesempenho.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			gpbDesempenho.Controls.Add(lblDesempenho);
			gpbDesempenho.Location = new Point(6, 267);
			gpbDesempenho.Name = "gpbDesempenho";
			gpbDesempenho.Size = new Size(397, 102);
			gpbDesempenho.TabIndex = 2;
			gpbDesempenho.TabStop = false;
			gpbDesempenho.Text = "Desempenho";
			// 
			// lblDesempenho
			// 
			lblDesempenho.AutoSize = true;
			lblDesempenho.Location = new Point(6, 21);
			lblDesempenho.Name = "lblDesempenho";
			lblDesempenho.Size = new Size(43, 17);
			lblDesempenho.TabIndex = 0;
			lblDesempenho.Text = "label8";
			lblDesempenho.Visible = false;
			// 
			// clbColaboradores
			// 
			clbColaboradores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			clbColaboradores.FormattingEnabled = true;
			clbColaboradores.Location = new Point(12, 20);
			clbColaboradores.Name = "clbColaboradores";
			clbColaboradores.Size = new Size(391, 244);
			clbColaboradores.TabIndex = 7;
			clbColaboradores.SelectedIndexChanged += clbColaboradores_SelectedIndexChanged;
			// 
			// btnLimpar
			// 
			btnLimpar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			btnLimpar.Location = new Point(597, 353);
			btnLimpar.Name = "btnLimpar";
			btnLimpar.Size = new Size(86, 33);
			btnLimpar.TabIndex = 9;
			btnLimpar.Text = "Limpar";
			btnLimpar.UseVisualStyleBackColor = true;
			// 
			// btnConfimar
			// 
			btnConfimar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			btnConfimar.Location = new Point(689, 353);
			btnConfimar.Name = "btnConfimar";
			btnConfimar.Size = new Size(86, 33);
			btnConfimar.TabIndex = 8;
			btnConfimar.Text = "Confimar";
			btnConfimar.UseVisualStyleBackColor = true;
			btnConfimar.Click += btnConfimar_Click;
			// 
			// dtpTermino
			// 
			dtpTermino.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			dtpTermino.Format = DateTimePickerFormat.Short;
			dtpTermino.Location = new Point(597, 89);
			dtpTermino.Name = "dtpTermino";
			dtpTermino.Size = new Size(106, 25);
			dtpTermino.TabIndex = 6;
			// 
			// label7
			// 
			label7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			label7.AutoSize = true;
			label7.Location = new Point(427, 69);
			label7.Name = "label7";
			label7.Size = new Size(38, 17);
			label7.TabIndex = 6;
			label7.Text = "Inicio";
			// 
			// label6
			// 
			label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			label6.AutoSize = true;
			label6.Location = new Point(576, 69);
			label6.Name = "label6";
			label6.Size = new Size(55, 17);
			label6.TabIndex = 5;
			label6.Text = "Termino";
			// 
			// dtpInicio
			// 
			dtpInicio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			dtpInicio.Format = DateTimePickerFormat.Short;
			dtpInicio.Location = new Point(448, 89);
			dtpInicio.Name = "dtpInicio";
			dtpInicio.Size = new Size(106, 25);
			dtpInicio.TabIndex = 5;
			// 
			// txtNomeProjeto
			// 
			txtNomeProjeto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			txtNomeProjeto.Location = new Point(427, 41);
			txtNomeProjeto.Name = "txtNomeProjeto";
			txtNomeProjeto.Size = new Size(348, 25);
			txtNomeProjeto.TabIndex = 3;
			// 
			// label5
			// 
			label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			label5.AutoSize = true;
			label5.Location = new Point(427, 21);
			label5.Name = "label5";
			label5.Size = new Size(113, 17);
			label5.TabIndex = 2;
			label5.Text = "Nome do Projeto:";
			// 
			// tbpProjetos
			// 
			tbpProjetos.Controls.Add(groupBox1);
			tbpProjetos.Controls.Add(gpbTarefas);
			tbpProjetos.Controls.Add(gpbDetalhes);
			tbpProjetos.Location = new Point(4, 24);
			tbpProjetos.Name = "tbpProjetos";
			tbpProjetos.Padding = new Padding(3);
			tbpProjetos.Size = new Size(789, 402);
			tbpProjetos.TabIndex = 0;
			tbpProjetos.Text = "Meus Projetos";
			tbpProjetos.UseVisualStyleBackColor = true;
			// 
			// groupBox1
			// 
			groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			groupBox1.Controls.Add(ltvProjetos);
			groupBox1.Location = new Point(3, 6);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(450, 390);
			groupBox1.TabIndex = 4;
			groupBox1.TabStop = false;
			groupBox1.Text = "Meus Projetos";
			// 
			// ltvProjetos
			// 
			ltvProjetos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			ltvProjetos.Columns.AddRange(new ColumnHeader[] { clhId, clhNome });
			ltvProjetos.Items.AddRange(new ListViewItem[] { listViewItem1 });
			ltvProjetos.Location = new Point(6, 19);
			ltvProjetos.Name = "ltvProjetos";
			ltvProjetos.Size = new Size(438, 371);
			ltvProjetos.TabIndex = 2;
			ltvProjetos.UseCompatibleStateImageBehavior = false;
			ltvProjetos.View = View.Details;
			ltvProjetos.SelectedIndexChanged += ltvProjetos_SelectedIndexChanged;
			// 
			// clhId
			// 
			clhId.Text = "Id";
			// 
			// clhNome
			// 
			clhNome.Text = "Nome";
			// 
			// gpbTarefas
			// 
			gpbTarefas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			gpbTarefas.Controls.Add(ltvTarefas);
			gpbTarefas.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			gpbTarefas.Location = new Point(458, 198);
			gpbTarefas.Name = "gpbTarefas";
			gpbTarefas.Size = new Size(323, 198);
			gpbTarefas.TabIndex = 3;
			gpbTarefas.TabStop = false;
			gpbTarefas.Text = "Tarefas";
			// 
			// ltvTarefas
			// 
			ltvTarefas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			ltvTarefas.Columns.AddRange(new ColumnHeader[] { columnHeader1 });
			ltvTarefas.Items.AddRange(new ListViewItem[] { listViewItem2 });
			ltvTarefas.Location = new Point(6, 19);
			ltvTarefas.Name = "ltvTarefas";
			ltvTarefas.Size = new Size(311, 173);
			ltvTarefas.TabIndex = 1;
			ltvTarefas.UseCompatibleStateImageBehavior = false;
			ltvTarefas.View = View.List;
			// 
			// gpbDetalhes
			// 
			gpbDetalhes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			gpbDetalhes.Controls.Add(lblDetalhes);
			gpbDetalhes.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			gpbDetalhes.Location = new Point(458, 6);
			gpbDetalhes.Name = "gpbDetalhes";
			gpbDetalhes.Size = new Size(323, 186);
			gpbDetalhes.TabIndex = 2;
			gpbDetalhes.TabStop = false;
			gpbDetalhes.Text = "Detalhes";
			// 
			// lblDetalhes
			// 
			lblDetalhes.AutoSize = true;
			lblDetalhes.Location = new Point(6, 23);
			lblDetalhes.Name = "lblDetalhes";
			lblDetalhes.Size = new Size(50, 20);
			lblDetalhes.TabIndex = 1;
			lblDetalhes.Text = "label2";
			lblDetalhes.Visible = false;
			// 
			// tbcProjetos
			// 
			tbcProjetos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			tbcProjetos.Controls.Add(tbpProjetos);
			tbcProjetos.Controls.Add(tbpAdicionarProjeto);
			tbcProjetos.Location = new Point(0, -1);
			tbcProjetos.Name = "tbcProjetos";
			tbcProjetos.SelectedIndex = 0;
			tbcProjetos.Size = new Size(797, 430);
			tbcProjetos.TabIndex = 0;
			// 
			// FormProjeto
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(795, 427);
			Controls.Add(tbcProjetos);
			Name = "FormProjeto";
			Text = "Projetos";
			tbpAdicionarProjeto.ResumeLayout(false);
			groupBox4.ResumeLayout(false);
			groupBox4.PerformLayout();
			gpbProjetos.ResumeLayout(false);
			gpbDesempenho.ResumeLayout(false);
			gpbDesempenho.PerformLayout();
			tbpProjetos.ResumeLayout(false);
			groupBox1.ResumeLayout(false);
			gpbTarefas.ResumeLayout(false);
			gpbDetalhes.ResumeLayout(false);
			gpbDetalhes.PerformLayout();
			tbcProjetos.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private TabPage tbpAdicionarProjeto;
		private GroupBox groupBox4;
		private Button btnLimpar;
		private Button btnConfimar;
		private DateTimePicker dtpTermino;
		private Label label7;
		private Label label6;
		private DateTimePicker dtpInicio;
		private TextBox txtNomeProjeto;
		private Label label5;
		private TabPage tbpProjetos;
		private GroupBox groupBox1;
		private GroupBox gpbTarefas;
		private ListView ltvTarefas;
		private ColumnHeader columnHeader1;
		private GroupBox gpbDetalhes;
		private Label lblTermino;
		private Label label3;
		private Label lblInicio;
		private Label label4;
		private Label lblColaboradores;
		private Label label2;
		private Label lblDetalhes;
		private Label label1;
		private TabControl tbcProjetos;
		private GroupBox gpbProjetos;
		private GroupBox gpbDesempenho;
		private Label lblDesempenho;
		private CheckedListBox clbColaboradores;
		private Label lblError;
		private CheckedListBox clbProjetos;
		private ListView ltvProjetos;
		private ColumnHeader clhId;
		private ColumnHeader clhNome;
	}
}