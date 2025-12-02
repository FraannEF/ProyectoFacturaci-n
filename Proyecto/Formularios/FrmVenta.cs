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
    public partial class FrmVenta : Form
    {
        public FrmVenta()
        {
            InitializeComponent();
            InicializarControles();
            CargarVentas();
        }

        private void InicializarControles()
        {
            // Rellenar cbxPago con opciones básicas; ajusta o carga desde BD si lo deseas
            cbxPago.Items.Clear();
            cbxPago.Items.AddRange(new object[] { "Efectivo", "Tarjeta", "Transferencia", "MercadoPago" });
            if (cbxPago.Items.Count > 0) cbxPago.SelectedIndex = 0;

            // Valor por defecto para IVA (si quieres 21% por defecto)
            txtIVA.Text = "21";
        }

        // Evento asociado al botón Agregar (btnAgregar)
        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            try
            {
                string formaPago = cbxPago.SelectedItem != null ? cbxPago.SelectedItem.ToString() : cbxPago.Text.Trim();
                string dni = txtDNI.Text.Trim();

                if (string.IsNullOrWhiteSpace(formaPago))
                {
                    MessageBox.Show("Seleccione la forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbxPago.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(dni))
                {
                    MessageBox.Show("Ingrese el DNI del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDNI.Focus();
                    return;
                }

                if (!decimal.TryParse(txtIVA.Text.Trim().Replace(',', '.'), NumberStyles.Number | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal iva))
                {
                    MessageBox.Show("IVA inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIVA.Focus();
                    return;
                }

                if (!decimal.TryParse(txtTotal.Text.Trim().Replace(',', '.'), NumberStyles.Number | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal total))
                {
                    MessageBox.Show("Total inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTotal.Focus();
                    return;
                }

                // Crear objeto Venta (nro_factura lo asigna la BD si es AUTO_INCREMENT)
                Venta v = new Venta(0, formaPago, iva, total, 0);

                // Agregar: VentaDAO resolverá id_cliente a partir del dni
                VentaDAO.Agregar(dni, v);

                CargarVentas();

                // Limpiar campos
                cbxPago.SelectedIndex = 0;
                txtIVA.Text = "21";
                txtTotal.Clear();
                txtDNI.Clear();

                MessageBox.Show("Venta registrada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException iox)
            {
                // p. ej. cliente no encontrado
                MessageBox.Show(iox.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (MySqlException mex)
            {
                MessageBox.Show("Error BD: " + mex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarVentas()
        {
            try
            {
                DataTable dt = VentaDAO.ObtenerTodos();
                dgvVenta.AutoGenerateColumns = true;
                dgvVenta.DataSource = dt;
                // Ajustar encabezados según los alias definidos en VentaDAO.ObtenerTodos
                if (dgvVenta.Columns["NroFactura"] != null) dgvVenta.Columns["NroFactura"].HeaderText = "Nº Factura";
                if (dgvVenta.Columns["FormaPago"] != null) dgvVenta.Columns["FormaPago"].HeaderText = "Forma de pago";
                if (dgvVenta.Columns["IVA"] != null) dgvVenta.Columns["IVA"].HeaderText = "IVA";
                if (dgvVenta.Columns["Total"] != null) dgvVenta.Columns["Total"].HeaderText = "Total";
                if (dgvVenta.Columns["DNI"] != null) dgvVenta.Columns["DNI"].HeaderText = "DNI Cliente";
                dgvVenta.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ventas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
