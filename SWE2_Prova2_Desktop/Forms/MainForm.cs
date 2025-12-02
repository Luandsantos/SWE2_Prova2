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
using SWE2_Prova2_Desktop.Forms;

namespace SWE2_Prova2_Desktop
{
    public partial class MainForm : Form
    {
        private readonly APIConnection api = new APIConnection();

        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await CarregarUsuarios();
        }

        private async Task CarregarUsuarios()
        {
            var usuarios = await api.GetUsuarios();
            dGVUsuarios.DataSource = usuarios;
        }

        private async void btnAdicionar_Click(object sender, EventArgs e)
        {
            var form = new EditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                await api.AddUsuario(form.Usuario);
                await CarregarUsuarios();
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (dGVUsuarios.SelectedRows.Count == null)
            {
                MessageBox.Show("Selecione um usuário.");
                return;
            }

            var usuario = (Usuario)dGVUsuarios.CurrentRow.DataBoundItem;

            var form = new EditForm(usuario);

            if (form.ShowDialog() == DialogResult.OK)
            {
                await api.UpdateUsuario(usuario.Id, form.Usuario);
                await CarregarUsuarios();
            }
                
        }

        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dGVUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Selecione um usuário.");
                return;
            }

            var usuario = (Usuario)dGVUsuarios.CurrentRow.DataBoundItem;

            if (MessageBox.Show(
                 $"Deseja excluir '{usuario.Nome}'?",
                 "Excluir",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             ) == DialogResult.Yes)
            {
                await api.DeleteUsuario(usuario.Id);
                await CarregarUsuarios();
            }
        }
    }
}
