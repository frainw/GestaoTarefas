using GestaoTarefas;
using GestaoTarefas.Entity;
using ProtoTask.Persistence;
using System.ComponentModel;
using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestaoTarefas.GUI
{
    public partial class FormTarefas : Form
    {
        //Criando variaveis
        private static FormTarefas? _instance;
        private UInt32 _ultimoUsuarioId;
        private readonly TarefaRepository _tarefaRepository = new();
        private AutoCompleteStringCollection listaSugestoes = new AutoCompleteStringCollection();
        private bool _atualizandoCheckBox;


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

                        if (tarefa.ConclusaoEfetiva != null)
                        {
                            clbTarefas.SetItemChecked(index, true);
                        }
                    }
                }
            }
            if (radNaoConcluidas.Checked)
            {

                foreach (Tarefa tarefa in new TarefaRepository().FindByChecked())
                {
                    if (tarefa.UsuarioAutorId == _ultimoUsuarioId)
                    {
                        if (tarefa.Concluida == false)
                        {
                            int index = clbTarefas.Items.Add(tarefa.ToString());
                            clbTarefas.SetItemChecked(index, false);
                        }
                    }
                }

            }

        }

        //Programando elementos e Butõens

        private void clbTarefas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_atualizandoCheckBox || e.Index < 0)
                return;

            if (clbTarefas.Items[e.Index] is not Tarefa tarefa)
                return;

            if (e.NewValue == CheckState.Checked)
            {
                if (tarefa.ConclusaoEfetiva == null)
                {
                    tarefa.ConclusaoEfetiva = DateTime.Now;
                    _tarefaRepository.Save(tarefa);
                }
            }
            else if (e.NewValue == CheckState.Unchecked)
            {
                tarefa.ConclusaoEfetiva = null;
                _tarefaRepository.Save(tarefa);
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
                    foreach (Tarefa tarefa in new TarefaRepository().FindByChecked())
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
