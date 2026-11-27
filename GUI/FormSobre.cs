using ProtoTask;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestaoTarefas.GUI
{

	public partial class FormSobre : Form
	{
		private static FormSobre? _instance;
		private FormTarefas _formPrincipal;
		private FormSobre(FormTarefas formPrincipal)
		{
			_formPrincipal = formPrincipal;
			InitializeComponent();
		}
		private void Fechar()
		{		
			_formPrincipal.Show();
			this.Close();
	
		}

		public static FormSobre GetSobreInstance(FormTarefas formPrincipal)
		{
			if (_instance == null || _instance.IsDisposed)
			{
				_instance = new FormSobre(formPrincipal);
			}
			return _instance;
		}

		private void btnVoltar_Click(object sender, EventArgs e)
		{
			Fechar();
		}

		private void FormSobre_FormClosing(object sender, FormClosingEventArgs e)
		{
			_formPrincipal.Show();
		}
	}
}
