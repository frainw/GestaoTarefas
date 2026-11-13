using GestaoTarefas;
using ProtoTask.Entity;
using ProtoTask.GUI;
using ProtoTask.Persistence;
using System.ComponentModel;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProtoTask
{
	public partial class FormTarefas : Form
	{
		//Criando variaveis
		private static FormTarefas? _instance;
		private UInt32 _ultimoUsuarioId;

		private AutoCompleteStringCollection listaSugestoes = new AutoCompleteStringCollection();

		private FormTarefas(UInt32 ultimoLogin)
		{
			//Iniciando
			InitializeComponent();
			radTodas.Checked = true;

			//Atribundo valor nas variaveis
			_ultimoUsuarioId = ultimoLogin;
			Recarregar();

			//Configurando o Auto Completar
			txtPesquisa.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			txtPesquisa.AutoCompleteSource = AutoCompleteSource.CustomSource;
			txtPesquisa.AutoCompleteCustomSource = listaSugestoes;

		}
		//Metodo que Inicia uma instancia do Singleton
		public static FormTarefas GetInstance(UInt32 ultimoLogin)
		{
			if (_instance == null || _instance.IsDisposed)
			{
				_instance = new FormTarefas(ultimoLogin);
			}

			return _instance;
		}

		//Metodo que recarrega Check List Box
		public void Recarregar()
		{
			clbTarefas.Items.Clear();
			//Altualiza AutoCompleta
			listaSugestoes.AddRange(new TarefaRepository().FindByAuthor(_ultimoUsuarioId));

			if (radTodas.Checked)
			{
				foreach (Tarefa tarefa in new TarefaRepository().FindAll())
				{
					if (tarefa.UsuarioAutorId == _ultimoUsuarioId)
					{
						int index = clbTarefas.Items.Add(tarefa.ToString());

						if (tarefa.Concluida)
						{
							clbTarefas.SetItemChecked(index, true);
						}
					}
				}
			}
			if (radNaoConcluidas.Checked)
			{

				foreach (Tarefa tarefa in new TarefaRepository().FindByChecked(false))
				{
					if (tarefa.UsuarioAutorId == _ultimoUsuarioId)
					{
						int index = clbTarefas.Items.Add(tarefa.ToString());
						clbTarefas.SetItemChecked(index, false);
					}
				}

			}

		}

		//Programando elementos e Butõens
		private void btnAdicionar_Click(object sender, EventArgs e)
		{
			if (txtPesquisa.Text.Length > 3 && txtPesquisa.Text.Length < 100 && dtpLimite.Value >= DateTime.Today)
			{
				Tarefa u = new Tarefa
				{
					Descricao = txtPesquisa.Text,
					inicioPrevisto = dtpLimite.Value,
					UsuarioAutorId = _ultimoUsuarioId
				};


				new TarefaRepository().Save(u);
				Recarregar();
				txtPesquisa.Clear();
				dtpLimite.Value = DateTime.Today;
			}
			else
			{
				lblError.Visible = true;
				Recarregar();
				txtPesquisa.Clear();
				dtpLimite.Value = DateTime.Today;
			}
		}



		private void clbTarefas_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			int selected = e.Index;
			if (selected > -1)
			{
				bool estaMarcado = e.NewValue == CheckState.Checked;
				var descricao = clbTarefas.Items[selected].ToString();

				TarefaRepository tarefaRepository = new TarefaRepository();

				foreach (Tarefa tarefa in tarefaRepository.FindAll())
				{
					if (descricao == tarefa.ToString())
					{
						if (tarefa.conclusaoEfetiva == null) {
							tarefa.conclusaoEfetiva = DateTime.Now;
							tarefaRepository.Save(tarefa);
							break;
						}
						else
						{
							MessageBox.Show("tarefas ja concluida");
							break;
						}
					}
				}
			}
		}



		private void radNaoConcluidas_CheckedChanged(object sender, EventArgs e)
		{
			Recarregar();
		}
		private void radTodas_CheckedChanged(object sender, EventArgs e)
		{
			Recarregar();
		}

		private void txtPesquisa_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter || string.IsNullOrWhiteSpace(txtPesquisa.Text))
			{
				clbTarefas.Items.Clear();
				if (radTodas.Checked)
				{
					foreach (Tarefa tarefa in new TarefaRepository().FindAll())
					{
						if (tarefa.UsuarioAutorId == _ultimoUsuarioId && tarefa.Descricao.ToLower().Contains(txtPesquisa.Text.ToLower()))
						{
							int index = clbTarefas.Items.Add(tarefa.ToString());

							if (tarefa.Concluida)
							{
								clbTarefas.SetItemChecked(index, true);
							}
						}
					}
				}
				if (radNaoConcluidas.Checked)
				{
					foreach (Tarefa tarefa in new TarefaRepository().FindByChecked(false))
					{
						if (tarefa.UsuarioAutorId == _ultimoUsuarioId && tarefa.Descricao.ToLower().Contains(txtPesquisa.Text.ToLower()))
						{
							int index = clbTarefas.Items.Add(tarefa.ToString());

							if (tarefa.Concluida)
							{
								clbTarefas.SetItemChecked(index, true);
							}
						}
					}

				}
			}
		}

		private void btnExcluir_Click(object sender, EventArgs e)
		{
			if (clbTarefas.SelectedIndex == -1)
			{
				MessageBox.Show("Selecione uma tarefa para excluir!");
				return;
			}

			String descricaoSelecionada = clbTarefas.SelectedItem.ToString();

			foreach (Tarefa tarefa in new TarefaRepository().FindAll())
			{
				if (tarefa.UsuarioAutorId == _ultimoUsuarioId && tarefa.ToString() == descricaoSelecionada)
				{
					TarefaRepository tarefaRepository = new TarefaRepository();

					tarefaRepository.Delete(tarefa);

					break;
				}
			}
			txtPesquisa.Focus();
			Recarregar();
		}
	}
}
