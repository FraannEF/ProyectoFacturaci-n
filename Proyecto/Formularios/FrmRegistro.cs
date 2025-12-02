using MySql.Data.MySqlClient;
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
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
            // Cargar tipos y datos al abrir el formulario
            try
            {
                cargarDataGrid();
            }
            catch (Exception ex)
            {
                // Mostrar mensaje más claro si no se encontró la tabla de tipos
                MessageBox.Show("Error al cargar tipos de usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario user = new Usuario();
                user.usuario = txtNombreUsuario.Text.Trim();
                user.password = txtPass.Text; // ControlLogin se encargará de hashear antes de insertar
                user.PasswordConfirma = txtConfirmPass.Text;
                user.Nombre = txtNombre.Text.Trim(); // nombre y apellido
                // obtener Id_Tipo desde comboTipos (asegurar que SelectedValue no sea null)
                

                ControlLogin control = new ControlLogin();
                string resultado = control.ctrlRegistroUsuarios(user);
                MessageBox.Show(resultado, "Control de usuarios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                if (resultado.Contains("Alta exitosa"))
                {
                    // Limpiar campos después del registro exitoso
                    txtNombreUsuario.Clear();
                    txtPass.Clear();
                    txtConfirmPass.Clear();
                    txtNombre.Clear();
                    
                }

                // Refrescar DataGridView con los usuarios actuales
                cargarDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        // Método que devuelve los tipos (no es necesario si se usa modelo, pero lo mantenemos)
        public DataTable obtenerTipos()
        {
            Conexion miConexion = new Conexion(); // crea instancia de tu clase de conexión
            MySqlConnection conectar = miConexion.getConexion(); // obtiene el objeto de conexión
            conectar.Open(); // abre la conexión a la BD

            string consulta = "SELECT * FROM tipoUsuarios"; // consulta SQL
            MySqlCommand comando = new MySqlCommand(consulta, conectar); // prepara el comando SQL

            MySqlDataAdapter mysqldt = new MySqlDataAdapter(comando); // crea adaptador para llenar la tabla
            DataTable dt = new DataTable(); // crea tabla en memoria
            mysqldt.Fill(dt); // llena la tabla con los resultados

            conectar.Close(); // buena práctica: cerrar la conexión
            return dt; // devuelve los datos
        }

        // Rellena el DataGridView (dataGridView1) con los usuarios de la base
        private void cargarDataGrid()
        {
            try
            {
                modeloUsuario m = new modeloUsuario();
                DataTable dt = m.ObtenerTodos();
                dataGridView1.DataSource = dt;
                // Opcional: ajustar encabezados y ocultar columnas sensibles
                if (dataGridView1.Columns["Id_user"] != null)
                    dataGridView1.Columns["Id_user"].HeaderText = "ID";
                if (dataGridView1.Columns["usuario"] != null)
                    dataGridView1.Columns["usuario"].HeaderText = "Usuario";
                if (dataGridView1.Columns["Nombre"] != null)
                    dataGridView1.Columns["Nombre"].HeaderText = "Nombre";
                if (dataGridView1.Columns["Id_Tipo"] != null)
                    dataGridView1.Columns["Id_Tipo"].HeaderText = "Tipo";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar usuarios", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmLogin menu = new FrmLogin(); // Crear instancia del formulario destino
            menu.Show();                  // Mostrar ese formulario
            this.Hide();                  // Ocultar el formulario actual
        }
    }
}
