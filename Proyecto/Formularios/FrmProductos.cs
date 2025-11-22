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
    public partial class FrmProductos : Form
    {
        public FrmProductos()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            int stock = (int)nudStock.Value;
            decimal precio = decimal.Parse(txtPrecio.Text);

            Producto p = new Producto(0, nombre, stock, precio);
            ProductoDAO.Agregar(p);
            CargarProductos();
            txtNombre.Clear();
            txtPrecio.Clear();
            nudStock.Value = 0;
        }
        private void CargarProductos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = ProductoDAO.ObtenerTodos();
        }
    }
}
