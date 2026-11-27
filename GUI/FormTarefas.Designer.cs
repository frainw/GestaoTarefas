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
            panel1 = new Panel();
            radNaoConcluidas = new RadioButton();
            radTodas = new RadioButton();
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtPesquisa = new TextBox();
            clbTarefas = new CheckedListBox();
            tbcTarefas = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            tbcTarefas.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(tbcTarefas);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtPesquisa);
            panel1.Controls.Add(clbTarefas);
            panel1.Location = new Point(0, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(917, 495);
            panel1.TabIndex = 0;
            // 
            // radNaoConcluidas
            // 
            radNaoConcluidas.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            radNaoConcluidas.AutoSize = true;
            radNaoConcluidas.Location = new Point(6, 3);
            radNaoConcluidas.Name = "radNaoConcluidas";
            radNaoConcluidas.Size = new Size(107, 19);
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
            radTodas.Location = new Point(152, 3);
            radTodas.Name = "radTodas";
            radTodas.Size = new Size(55, 19);
            radTodas.TabIndex = 9;
            radTodas.TabStop = true;
            radTodas.Text = "Todas";
            radTodas.UseVisualStyleBackColor = true;
            radTodas.CheckedChanged += radTodas_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox1.Controls.Add(radNaoConcluidas);
            groupBox1.Controls.Add(radTodas);
            groupBox1.Location = new Point(33, 451);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(213, 20);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(33, 22);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 6;
            label1.Text = "Pesquisar:";
            // 
            // txtPesquisa
            // 
            txtPesquisa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPesquisa.Location = new Point(33, 41);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.Size = new Size(436, 23);
            txtPesquisa.TabIndex = 1;
            txtPesquisa.KeyUp += txtPesquisa_KeyUp;
            // 
            // clbTarefas
            // 
            clbTarefas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            clbTarefas.FormattingEnabled = true;
            clbTarefas.Location = new Point(33, 99);
            clbTarefas.Name = "clbTarefas";
            clbTarefas.Size = new Size(436, 346);
            clbTarefas.TabIndex = 0;
            clbTarefas.ItemCheck += clbTarefas_ItemCheck;
            // 
            // tbcTarefas
            // 
            tbcTarefas.Controls.Add(tabPage1);
            tbcTarefas.Controls.Add(tabPage2);
            tbcTarefas.Location = new Point(488, 41);
            tbcTarefas.Name = "tbcTarefas";
            tbcTarefas.SelectedIndex = 0;
            tbcTarefas.Size = new Size(426, 404);
            tbcTarefas.TabIndex = 12;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(418, 376);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Adicionar";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(418, 376);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Remover";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // FormTarefas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 492);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(575, 531);
            Name = "FormTarefas";
            Text = "Gestão tarefas";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tbcTarefas.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CheckedListBox clbTarefas;
        private Button btnAdicionar;
        private TextBox txtPesquisa;
        private RadioButton radNaoConcluidas;
        private Label label1;
		private RadioButton radTodas;
		private GroupBox groupBox1;
		private Button btnExcluir;
        private TabControl tbcTarefas;
        private TabPage tabPage1;
        private TabPage tabPage2;
    }
}
