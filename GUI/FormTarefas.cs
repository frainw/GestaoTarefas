using GestaoTarefas.Entity;
using GestaoTarefas.Persistence;
using ProtoTask.Persistence;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Data;
using System.Linq;

namespace GestaoTarefas.GUI
{
	public partial class FormTarefas : Form
	{
		private static FormTarefas? _instance;
		private Colaborador _ultimoLogin;
		private readonly TarefaRepository _tarefaRepository = new();
		private AutoCompleteStringCollection listaSugestoes = new AutoCompleteStringCollection();
		private bool _atualizandoCheckBox;
		private bool _carregando;

		private FormTarefas(Colaborador ultimoLogin)
		{
			_ultimoLogin = ultimoLogin;

			_carregando = true;
			InitializeComponent();
			radTodas.Checked = true;

			txtPesquisa.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			txtPesquisa.AutoCompleteSource = AutoCompleteSource.CustomSource;
			txtPesquisa.AutoCompleteCustomSource = listaSugestoes;

			cmbEstadoTarefa.Items.Add(Tarefa.EstadoTarefa.A_FAZER);
			cmbEstadoTarefa.Items.Add(Tarefa.EstadoTarefa.EM_EXECUCAO);
			cmbEstadoTarefa.Items.Add(Tarefa.EstadoTarefa.CONCLUIDA);

			_carregando = false;

			Recarregar();
		}

		public static FormTarefas GetInstance(Colaborador ultimoLogin)
		{
			if (_instance == null || _instance.IsDisposed)
			{
				_instance = new FormTarefas(ultimoLogin);
			}

			return _instance;
		}

		public void Recarregar()
		{
			if (_carregando) return;
			_carregando = true;
			_atualizandoCheckBox = true;

			try
			{
				CarregarCombos();

				listaSugestoes.Clear();
				listaSugestoes.AddRange(_tarefaRepository.FindByAuthor(_ultimoLogin));

				uint meuId = _ultimoLogin.Id;
				List<Tarefa> todas;

				using (Repository repository = new Repository())
				{
					todas = repository.Tarefas
						.Include(t => t.Colaborador)
						.Include(t => t.ProjetoPertencente)
						.Where(t =>
							t.ColaboradorId == meuId ||
							t.GerenteAuthorId == meuId ||
							(t.ProjetoPertencente != null &&
								(t.ProjetoPertencente.GerenteId == meuId ||
								 t.ProjetoPertencente.Colaboradores.Any(c => c.Id == meuId))))
						.ToList();
				}

				IEnumerable<Tarefa> tarefas = todas;

				string filtro = cmbProjetoFiltro.SelectedItem?.ToString() ?? "Todos";

				if (filtro == "Pessoal")
					tarefas = tarefas.Where(t => t.Pessoal == true);
				else if (filtro != "Todos")
					tarefas = tarefas.Where(t => t.ProjetoPertencente?.Nome == filtro);

				PreencherColaboradores(cmbColaboradoresFiltro, filtro, true);

				if (cmbColaboradoresFiltro.SelectedItem?.ToString() is string usuario && usuario != "Todos")
				{
					Colaborador? escolhido = new ColaboradorRepository().FindByUsuario(usuario);

					if (escolhido != null)
						tarefas = tarefas.Where(t => t.ColaboradorId == escolhido.Id);
				}

				if (radConcluidas.Checked)
					tarefas = tarefas.Where(t => t.ConclusaoEfetiva != null);
				else if (radNaoConcluidas.Checked)
					tarefas = tarefas.Where(t => t.ConclusaoEfetiva == null);

				string busca = txtPesquisa.Text.Trim();

				if (busca.Length > 0)
					tarefas = tarefas.Where(t =>
						t.ToString()?.Contains(busca, StringComparison.OrdinalIgnoreCase) == true);

				clbTarefas.Items.Clear();

				foreach (Tarefa tarefa in tarefas.ToList())
					clbTarefas.Items.Add(tarefa, tarefa.ConclusaoEfetiva != null);
			}
			finally
			{
				_carregando = false;
				_atualizandoCheckBox = false;
			}
		}

		private void CarregarCombos()
		{
			object? filtroAtual = cmbProjetoFiltro.SelectedItem;
			object? projetoAtual = cmbProjetoTarefa.SelectedItem;

			cmbProjetoFiltro.Items.Clear();
			cmbProjetoTarefa.Items.Clear();

			cmbProjetoFiltro.Items.Add("Todos");
			cmbProjetoFiltro.Items.Add("Pessoal");
			cmbProjetoTarefa.Items.Add("Pessoal");

			foreach (string projeto in new ProjetoRepository().FindByPart(_ultimoLogin))
			{
				if (!cmbProjetoFiltro.Items.Contains(projeto))
					cmbProjetoFiltro.Items.Add(projeto);

				if (!cmbProjetoTarefa.Items.Contains(projeto))
					cmbProjetoTarefa.Items.Add(projeto);
			}

			cmbProjetoFiltro.SelectedItem = filtroAtual ?? "Todos";
			if (cmbProjetoFiltro.SelectedIndex < 0) cmbProjetoFiltro.SelectedIndex = 0;

			cmbProjetoTarefa.SelectedItem = projetoAtual ?? "Pessoal";
			if (cmbProjetoTarefa.SelectedIndex < 0) cmbProjetoTarefa.SelectedIndex = 0;

			CarregarColaboradores();
		}

		// Combo de colaborador usado para adicionar tarefa
		private void CarregarColaboradores()
		{
			PreencherColaboradores(cmbColaboradorTarefa,
				cmbProjetoTarefa.SelectedItem?.ToString(), false);
		}

		private void PreencherColaboradores(ComboBox combo, string? nomeProjeto, bool incluirTodos)
		{
			object? selecionado = combo.SelectedItem;

			combo.Items.Clear();
			combo.Text = string.Empty;

			if (incluirTodos)
				combo.Items.Add("Todos");

			if (nomeProjeto == "Pessoal")
			{
				combo.Items.Add(_ultimoLogin.ColaboradorUsuario);
			}
			else if (nomeProjeto != null)
			{
				using Repository repository = new Repository();

				var consulta = repository.Projetos
					.Include(p => p.Gerente)
					.Include(p => p.Colaboradores)
					.Where(p => p.GerenteId == _ultimoLogin.Id ||
						p.Colaboradores.Any(c => c.Id == _ultimoLogin.Id));

				if (nomeProjeto != "Todos")
					consulta = consulta.Where(p => p.Nome == nomeProjeto);

				var usuarios = consulta.ToList()
					.SelectMany(p => p.Colaboradores.Append(p.Gerente))
					.Select(c => c.ColaboradorUsuario)
					.Distinct()
					.OrderBy(u => u);

				foreach (string usuario in usuarios)
					combo.Items.Add(usuario);
			}

			if (selecionado != null && combo.Items.Contains(selecionado))
				combo.SelectedItem = selecionado;
			else if (combo.Items.Count > 0 && (incluirTodos || nomeProjeto == "Pessoal"))
				combo.SelectedIndex = 0;
		}

		private void clbTarefas_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			if (_atualizandoCheckBox || e.Index < 0) return;
			if (clbTarefas.Items[e.Index] is not Tarefa tarefa) return;

			tarefa.ConclusaoEfetiva = e.NewValue == CheckState.Checked ? DateTime.Now : null;
			_tarefaRepository.Save(tarefa);

			BeginInvoke(new Action(Recarregar));
		}

		private void radNaoConcluidas_CheckedChanged(object sender, EventArgs e) => Recarregar();
		private void radTodas_CheckedChanged(object sender, EventArgs e) => Recarregar();
		private void radConcluidas_CheckedChanged(object sender, EventArgs e) => Recarregar();
		private void cmbProjetoFiltro_SelectedIndexChanged(object sender, EventArgs e) => Recarregar();
		private void cmbColaboradoresFiltro_SelectedIndexChanged(object sender, EventArgs e) => Recarregar();

		private void txtPesquisa_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter || string.IsNullOrWhiteSpace(txtPesquisa.Text))
				Recarregar();
		}

		private void cmbColaboradorTarefa_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cmbProjetoTarefa_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			CarregarColaboradores();
		}

		private void LimparCampos()
		{
			txtDescricaoTarefa.Clear();
			dtpInicio.Value = DateTime.Today;
			dtpTermino.Value = DateTime.Today;
			cmbEstadoTarefa.SelectedIndex = -1;
			cmbProjetoTarefa.SelectedItem = "Pessoal";
			CarregarColaboradores();

		}

		private void Avisar(string mensagem)
		{
			MessageBox.Show(mensagem, "Atenção",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}


		private void btnLimparTarefa_Click(object sender, EventArgs e)
		{
			LimparCampos();
		}

		private void btnAdicionarTarefa_Click_1(object sender, EventArgs e)
		{
			string descricao = txtDescricaoTarefa.Text.Trim();
			string? nomeProjeto = cmbProjetoTarefa.SelectedItem?.ToString();
			string? usuario = cmbColaboradorTarefa.SelectedItem?.ToString();

			if (descricao.Length == 0)
			{
				Avisar("Informe o título da tarefa.");
				return;
			}

			if (nomeProjeto == null || usuario == null)
			{
				Avisar("Selecione o projeto e o colaborador.");
				return;
			}

			if (cmbEstadoTarefa.SelectedItem is not Tarefa.EstadoTarefa estado)
			{
				Avisar("Selecione o estado da tarefa.");
				return;
			}

			if (dtpInicio.Value.Date < DateTime.Today || dtpTermino.Value.Date < DateTime.Today)
			{
				Avisar("O prazo não pode ser anterior a hoje.");
				return;
			}

			try
			{
				Colaborador? colaborador = new ColaboradorRepository().FindByUsuario(usuario);

				if (colaborador == null)
				{
					Avisar("Colaborador não encontrado.");
					return;
				}

				bool pessoal = nomeProjeto == "Pessoal";

				Tarefa tarefa = new Tarefa()
				{
					Descricao = txtDescricaoTarefa.Text.Trim(),
					InicioPrevisto = dtpInicio.Value.Date,
					TerminoPrevisto = dtpTermino.Value.Date,
					estado = estado,
					Pessoal = pessoal,
					ColaboradorId = colaborador.Id,
					GerenteAuthorId = _ultimoLogin.Id,

				};

				if (!pessoal)
				{
					using Repository repository = new Repository();

					Projeto? projeto = repository.Projetos.FirstOrDefault(p =>
						p.Nome == nomeProjeto &&
						(p.GerenteId == _ultimoLogin.Id ||
						 p.Colaboradores.Any(c => c.Id == _ultimoLogin.Id)));

					if (projeto == null)
					{
						Avisar("Projeto não encontrado.");
						return;
					}

					tarefa.ProjetoPertencenteId = projeto.Id;
				}

				_tarefaRepository.Save(tarefa);

				LimparCampos();
				Recarregar();
			}
			catch (Exception ex)
			{
				Avisar(ex.InnerException?.Message ?? ex.Message);
			}
		}
	}
}