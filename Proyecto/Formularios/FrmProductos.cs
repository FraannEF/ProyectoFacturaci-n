using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Proyecto
{
    public partial class FrmProductos : Form
    {
        public FrmProductos()
        {
            InitializeComponent();
            // cargar al iniciar
            CargarProductos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                int stock = (int)nudStock.Value;
                if (string.IsNullOrEmpty(nombre))
                {
                    MessageBox.Show("Ingrese el nombre del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNombre.Focus();
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text.Trim().Replace(',', '.'), NumberStyles.Number | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal precio))
                {
                    MessageBox.Show("Precio inválido. Use formato numérico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrecio.Focus();
                    return;
                }

                Producto p = new Producto(0, nombre, stock, precio);
                ProductoDAOS.Agregar(p);

                CargarProductos();

                txtNombre.Clear();
                txtPrecio.Clear();
                nudStock.Value = 0;

                MessageBox.Show("Producto guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException iox)
            {
                // ya existe producto con ese nombre
                MessageBox.Show(iox.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (MySqlException mex)
            {
                MessageBox.Show("Error BD: " + mex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProductos()
        {
            try
            {
                DataTable dt = ProductoDAO.ObtenerTodosDataTable();
                dgvProductos.AutoGenerateColumns = true;
                dgvProductos.DataSource = dt;
                // Ajustar encabezados si existen
                if (dgvProductos.Columns["Nombre"] != null) dgvProductos.Columns["Nombre"].HeaderText = "Nombre";
                if (dgvProductos.Columns["Stock"] != null) dgvProductos.Columns["Stock"].HeaderText = "Stock";
                if (dgvProductos.Columns["Precio"] != null) dgvProductos.Columns["Precio"].HeaderText = "Precio";
                dgvProductos.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // DAO que persiste productos en la tabla 'productos'
    public static class ProductoDAO
    {
        // Inserta un producto en la tabla productos
        public static void Agregar(Producto p)
        {
            if (p == null) return;
            if (string.IsNullOrWhiteSpace(p.Nombre)) throw new ArgumentException("El nombre del producto es obligatorio.");

            using (var conexion = Conexion.ObtenerConexion())
            {
                // Asegurar conexión abierta si la implementación de Conexion no lo hace
                if (conexion.State != ConnectionState.Open)
                {
                    conexion.Open();
                }

                using (var transaction = conexion.BeginTransaction())
                using (var cmd = conexion.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    try
                    {
                        // 1) Verificar existencia por nombre (evita duplicados)
                        cmd.CommandText = "SELECT COUNT(*) FROM productos WHERE Nombre = @nombre";
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = p.Nombre ?? string.Empty;

                        object result = cmd.ExecuteScalar();
                        int count = 0;
                        if (result != null && result != DBNull.Value)
                        {
                            count = Convert.ToInt32(result);
                        }

                        if (count > 0)
                        {
                            // lanzar excepción que el formulario ya sabe manejar
                            throw new InvalidOperationException("Ya existe un producto con ese nombre.");
                        }

                        // 2) Insertar nuevo producto
                        cmd.Parameters.Clear();
                        cmd.CommandText = "INSERT INTO productos (Nombre, Stock, Precio) VALUES (@nombre, @stock, @precio)";
                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.Add("@nombre", MySqlDbType.VarChar).Value = p.Nombre ?? string.Empty;
                        cmd.Parameters.Add("@stock", MySqlDbType.Int32).Value = p.Stock;

                        var paramPrecio = new MySqlParameter("@precio", MySqlDbType.Decimal)
                        {
                            Value = p.Precio
                        };
                        // Opcional: definir precisión y escala si la columna lo requiere
                        // paramPrecio.Precision = 10;
                        // paramPrecio.Scale = 2;
                        cmd.Parameters.Add(paramPrecio);

                        cmd.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Ignorar fallos en rollback para no ocultar la excepción original
                        }
                        throw;
                    }
                }
            }
        }

        // Devuelve todos los productos como DataTable para bind al DataGridView
        // Nombre renombrado para evitar ambigüedad con otras sobrecargas posibles.
        public static DataTable ObtenerTodosDataTable()
        {
            using (var conexion = Conexion.ObtenerConexion())
            using (var cmd = conexion.CreateCommand())
            {
                if (conexion.State != ConnectionState.Open)
                {
                    conexion.Open();
                }

                cmd.CommandText = "SELECT Id, Nombre, Stock, Precio FROM productos";
                cmd.CommandType = CommandType.Text;
                using (var adapter = new MySqlDataAdapter((MySqlCommand)cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
