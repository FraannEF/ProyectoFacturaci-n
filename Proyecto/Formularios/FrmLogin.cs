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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;
            try
            {
                String usuarioo = txtUsuario.Text;
                String pass = txtContraseña.Text;
                Usuario u = new Usuario(usuarioo, pass);
                ControlLogin control = new ControlLogin();
                bool validacion = control.usuarioValido(u);
                if (validacion)
                {
                    MessageBox.Show("¡Bienvenido!", "Inicio de Sesión",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FrmPrincipal p = new FrmPrincipal();
                    this.Visible = false; //Oculta el formulario de inicio de sesión.
                    p.Show();
                }
                else
                {
                    MessageBox.Show("Usuario / Password inválido. Revise los datos solicitados", "Inicio de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (txtUsuario.Text == "")
                        txtUsuario.Focus();
                    else
                        txtContraseña.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult resp = MessageBox.Show("Cerrar sistema, ¿Confirma ? ", "Socios CLUB", MessageBoxButtons.YesNoCancel,
        MessageBoxIcon.Question);
            if (resp == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegistro frm = new FrmRegistro(); 
            frm.Show();                          

            this.Hide(); 
        }
    }
}
