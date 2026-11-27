using GestaoTarefas.Entity;
using GestaoTarefas.GUI;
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
    public partial class FormCadastro : Form
    {
        private static FormCadastro? _instance;
        private FormLogin _login;
        private Boolean visivel = false;
        private FormCadastro(FormLogin formlogin)
        {
            _login = formlogin;
            InitializeComponent();
        }
        public static FormCadastro GetCadastroInstance(FormLogin formlogin)
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new FormCadastro(formlogin);
            }
            return _instance;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSenha.Text == txtConfSenha.Text)
                {
                    if (!string.IsNullOrWhiteSpace(txtNome.Text) && !string.IsNullOrWhiteSpace(txtUsuario.Text))
                    {
                        if (txtSenha.Text.Length >= 8)
                        {
                            btnConfirmar.Enabled = false;
                            Colaborador usuario = new Colaborador
                            {
                                ColaboradorApelido = txtUsuario.Text,
                                Senha = txtSenha.Text,
                                ColaboradorUsuario = txtNome.Text

                            };

                            if (new ColaboradorRepository().(usuario) == true)
                            {

                                txtUsuario.Focus();
                                txtUsuario.SelectAll();
                                lblError.Text = "Usuario indisponivel tente outra combinação!!";
                                lblError.Visible = true;
                            }
                            else
                            {

                                new ColaboradorRepository().Save(usuario);
                                this.Close();
                                txtUsuario.Clear();
                                txtSenha.Clear();
                                _login.ResultadoCadastro = DialogResult.OK;
                                lblError.Visible = false;
                            }
                        }
                        else
                        {

                            lblError.Text = "Senha deve ter pelo menos 8 caracteres!!!";
                            lblError.Visible = true;
                            txtConfSenha.Clear();
                            txtSenha.Focus();
                            txtSenha.SelectAll();
                        }
                    }
                    else
                    {
                        lblError.Text = "Preencha todos os campos!!!";
                        lblError.Visible = true;
                    }
                }
                else
                {
                    lblError.Text = "Senhas não conferem!!!";
                    lblError.Visible = true;
                    txtSenha.SelectAll();
                    txtSenha.Focus();
                    txtConfSenha.Clear();
                }
            }
            finally
            {
                btnConfirmar.Enabled = true;
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtNome.Clear();
            txtConfSenha.Clear();
            txtSenha.Clear();
            txtNome.Focus();
            lblError.Visible = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            
            txtUsuario.Clear();
            txtNome.Clear();
            txtConfSenha.Clear();
            txtSenha.Clear();
            this.Close();
            _login.ResultadoCadastro = DialogResult.OK;
        }

        private void txtNome_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtUsuario.Focus();
            }
        }
        private void txtUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtSenha.Focus();
            }

        }

        private void txtSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtConfSenha.Focus();
            }
        }

        private void txtConfSenha_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnConfirmar.Focus();
            }
        }
    }
}
