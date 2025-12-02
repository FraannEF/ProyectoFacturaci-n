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
            string nombre = txtNombre.Text.Trim();
            string dni = txtDNI.Text.Trim();
            string telefono = txtTel.Text.Trim();
            string direccion = txtDire.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(dni))
            {
                MessageBox.Show("Completa los campos obligatorios: Nombre y DNI.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // usar constructor completo
                Cliente nuevo = new Cliente(0, nombre, dni, telefono, direccion);
                ClienteDAO.Agregar(nuevo); // Inserta en BD
                CargarClientes(); // Refresca la grilla
                txtNombre.Clear();
                txtDNI.Clear();
                txtTel.Clear();
                txtDire.Clear();
                MessageBox.Show("Cliente agregado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarClientes()
        {
            try
            {
                DataTable dt = ClienteDAO.ObtenerTodos();
                dgvClientes.AutoGenerateColumns = true;
                dgvClientes.DataSource = dt;
                // Opcional: ajustar encabezados
                if (dgvClientes.Columns["DNI"] != null) dgvClientes.Columns["DNI"].HeaderText = "DNI";
                if (dgvClientes.Columns["Nombre"] != null) dgvClientes.Columns["Nombre"].HeaderText = "Nombre";
                if (dgvClientes.Columns["Telefono"] != null) dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";
                if (dgvClientes.Columns["Direccion"] != null) dgvClientes.Columns["Direccion"].HeaderText = "Dirección";
                dgvClientes.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
