using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto
{
    // Representa una venta / factura
    public class Venta
    {
        // Mapeo a columnas: nro_factura, forma_pago, iva, total, id_cliente
        public int NroFactura { get; set; }    // si la BD es AUTO_INCREMENT, enviar 0 al insertar
        public string FormaPago { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
        public int IdCliente { get; set; }     // FK hacia clientes.Id

        public Venta() { }

        public Venta(int nroFactura, string formaPago, decimal iva, decimal total, int idCliente)
        {
            NroFactura = nroFactura;
            FormaPago = formaPago;
            IVA = iva;
            Total = total;
            IdCliente = idCliente;
        }

        public override string ToString()
        {
            return $"Factura {NroFactura} - {FormaPago} - {Total:C}";
        }
    }
}
