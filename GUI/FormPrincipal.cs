using GestaoTarefas.Entity;
using GestaoTarefas.Persistence;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestaoTarefas.GUI
{
	public partial class FormPrincipal : Form
	{
		private static FormPrincipal _instance;
		private FormLogin _login;
		private Colaborador _ultimoLogin;
		private Form _formAtivo = null;

		private FormPrincipal(FormLogin login, Colaborador ultimoLogin)
		{
			InitializeComponent();
			pnlSobre.Visible = false;
			pnlGestao.Visible = false;
			pnlSair.Visible = false;
			_login = login;
			_ultimoLogin = ultimoLogin;
		}

		private void AbrirForm(Form formFilho)
		{
			_formAtivo = formFilho;
			formFilho.TopLevel = false;
			formFilho.FormBorderStyle = FormBorderStyle.None;
			formFilho.Dock = DockStyle.Fill;
			pnlPrincipal.Controls.Add(formFilho);
			pnlPrincipal.Tag = formFilho;
			formFilho.BringToFront();
			formFilho.Show();
		}
		public static FormPrincipal GetInstance(FormLogin login, Colaborador ultimoLogin)
		{
			if (_instance == null || _instance.IsDisposed)
			{
				_instance = new FormPrincipal(login, ultimoLogin);
			}
			return _instance;
		}
		private void btnGestao_Click(object sender, EventArgs e)
		{
			if (!pnlGestao.Visible)
			{
				pnlGestao.Visible = true;
			}
			else
			{
				pnlGestao.Visible = false;
			}
		}

		private void btnTarefas_Click(object sender, EventArgs e)
		{
			FormTarefas form = FormTarefas.GetInstance(_ultimoLogin);
			AbrirForm(form);
		}

		private void btnProjetos_Click(object sender, EventArgs e)
		{
			FormProjeto form = FormProjeto.GetInstance(this, _ultimoLogin);
			AbrirForm(form);
		}

		private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
		{
			_login.Show();
		}


		private void btnSobre_Click(object sender, EventArgs e)
		{
			if (!pnlSobre.Visible)
			{
				pnlSobre.Visible = true;
			}
			else
			{
				pnlSobre.Visible = false;
			}
		}

		private void btnSair_Click(object sender, EventArgs e)
		{
			if (!pnlSair.Visible)
			{
				pnlSair.Visible = true;
			}
			else
			{
				pnlSair.Visible = false;
			}
		}

		private void btnSobreNos_Click(object sender, EventArgs e)
		{
			FormSobre formSobre = FormSobre.GetInstance(this);
			AbrirForm(formSobre);
		}

		private void btnSairLogin_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnSairWindowns_Click(object sender, EventArgs e)
		{
			_login.Close();
		}
	}
}
