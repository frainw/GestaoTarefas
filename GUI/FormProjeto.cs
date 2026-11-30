using GestaoTarefas.Entity;
using GestaoTarefas.Persistence;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Modes.Gcm;
using ProtoTask.Persistence;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestaoTarefas.GUI
{
	public partial class FormProjeto : Form
	{
		private static FormProjeto? _instance;
		private Colaborador _ultimoLogin;
		private FormPrincipal _hubPrincipal;
		private List<Colaborador> colaboradores = new List<Colaborador>();
		private FormProjeto(FormPrincipal formPrincipal, Colaborador colaborador)
		{
			_ultimoLogin = colaborador;
			_hubPrincipal = formPrincipal;
			InitializeComponent();
			Recarregar();
		}
		public static FormProjeto GetInstance(FormPrincipal formPrincipal, Colaborador colaborador)
		{
			if (_instance == null || _instance.IsDisposed)
			{
				_instance = new FormProjeto(formPrincipal, colaborador);
			}
			else
			{
				_instance._hubPrincipal = formPrincipal;
				_instance._ultimoLogin = colaborador;
			}

			_instance.Recarregar();
			return _instance;
		}

		public void Recarregar()
		{
			clbColaboradores.Items.Clear();
			ltvProjetos.Items.Clear();
			lblDesempenho.Text = string.Empty;
			lblDesempenho.Visible = false;

			using Repository repository = new Repository();

			foreach (var c in repository.Colaboradores.ToList())
				clbColaboradores.Items.Add(c.ColaboradorUsuario);

			foreach (var p in repository.Projetos.ToList()) {
				ListViewItem item = new ListViewItem(p.Id.ToString());
				item.SubItems.Add(p.Nome);
				ltvProjetos.Items.Add(item);
			}
		}

		private void clbColaboradores_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (clbColaboradores.SelectedItem is not string usuario) return;

			using Repository repository = new Repository();
			Colaborador? colaborador = repository.Colaboradores
				.Include(c => c.ProjetosColaborados)
				.Include(c => c.ProjetosGerenciados)
				.FirstOrDefault(c => c.ColaboradorUsuario == usuario);

			if (colaborador == null) return;

			lblDesempenho.Text = colaborador.ToString();
			lblDesempenho.Visible = true;
		}

		private void btnConfimar_Click(object sender, EventArgs e)
		{
			string nome = txtNomeProjeto.Text.Trim();

			if (nome.Length < 3 || nome.Length > 25)
			{
				lblError.Text = "O nome do projeto deve ter entre 3 e 25 caracteres";
				lblError.Visible = true;
				return;
			}

			if (dtpInicio.Value.Date < DateTime.Today || dtpTermino.Value.Date < dtpInicio.Value.Date)
			{
				lblError.Text = "Verifique as datas de início e término";
				lblError.Visible = true;
				return;
			}

			using (Repository repository = new Repository())
			{
				List<string> usuarios = clbColaboradores.CheckedItems.Cast<string>().ToList();

				Projeto projeto = new Projeto()
				{
					Nome = nome,
					Inicio = dtpInicio.Value.Date,
					Termino = dtpTermino.Value.Date,
					GerenteId = _ultimoLogin.Id,
					Colaboradores = repository.Colaboradores
						.Where(c => usuarios.Contains(c.ColaboradorUsuario))
						.ToList()
				};

				repository.Projetos.Add(projeto);
				repository.SaveChanges();
			}

			lblError.Visible = false;
			Recarregar();
			txtNomeProjeto.Clear();
			txtNomeProjeto.Focus();
			dtpInicio.Value = DateTime.Today;
			dtpTermino.Value = DateTime.Today;
		}

		private void ltvProjetos_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ltvProjetos.SelectedItems.Count > 0)
			{
				ListViewItem itemSelecionado = ltvProjetos.SelectedItems[0];
				UInt32 idSelecionado = UInt32.Parse(itemSelecionado.SubItems[0].Text);

				lblDetalhes.Visible = true;
				lblDetalhes.Text = new ProjetoRepository().FindById(idSelecionado).ToString();


				using Repository repository = new Repository();

				foreach (var t in repository.Tarefas.Where(t1 => t1.ProjetoPertencenteId == idSelecionado))
					ltvTarefas.Items.Add(t.ToString());

			}
		}
	}
}