using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string dni = txtDNI.Text;

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(dni))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            Cliente nuevo = new Cliente(0, nombre, dni); // Guarda Nombre y DNI en la base de datos
            ClienteDAO.Agregar(nuevo); // Guarda Nombre y DNI en la base de datos
            CargarClientes(); // Refresca la grilla
            txtNombre.Clear();
            txtDNI.Clear();
        }
        private void CargarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = ClienteDAO.ObtenerTodos();
        }
    }
}
