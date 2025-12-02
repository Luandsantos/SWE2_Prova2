using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SWE2_Prova2_Desktop.Models;
using SWE2_Prova2_Desktop.Services;


namespace SWE2_Prova2_Desktop.Forms
{
    public partial class EditForm : Form
    {
        private readonly APIConnection _api = new APIConnection();

        public Usuario Usuario { get; private set; }

        public EditForm()
        {
            InitializeComponent();
        }

        public EditForm(Usuario usuario) : this()
        {
            txtNome.Text = usuario.Nome;
            txtSenha.Text = usuario.Senha;
            chkStatus.Checked = usuario.Status;

            Usuario = usuario;
        }


        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (Usuario == null)
                Usuario = new Usuario();

            Usuario.Nome = txtNome.Text;
            Usuario.Senha = txtSenha.Text;
            Usuario.Status = chkStatus.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
