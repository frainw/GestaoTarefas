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
        private UInt32 _ultimoLoginId;

        private FormPrincipal(FormLogin login, UInt32 ultimoLogin)
        {
            InitializeComponent();
            pnlSair.Visible = false;
            pnlGestao.Visible = false;
            _login = login;
            _ultimoLoginId = ultimoLogin;
        }
        public static FormPrincipal GetInstance(FormLogin login, UInt32 ultimoLogin)
        {
            if (_instance == null || _instance.IsDisposed) {              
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
            FormTarefas.GetInstance(_ultimoLoginId).Show();
        }
    }
}
