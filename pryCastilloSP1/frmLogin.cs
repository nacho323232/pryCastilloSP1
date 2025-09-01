using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryCastilloSP1
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            frmPrincipal frmPrincipal = new frmPrincipal();
            frmPrincipal.ShowDialog();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";

            txtContraseña.Text = "";

            lstModulo.SelectedIndex = -1;
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {

                txtContraseña.Enabled = false;
            }
            else
            {
                txtContraseña.Enabled = true;
            }

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "")
            {

                lstModulo.Enabled = false;
            }
            else
            {
                lstModulo.Enabled = true;
            }
        }

        private void lstModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstModulo.Text == "")
            {
                btnAceptar.Enabled = false;
            }
            else
            {
               btnAceptar.Enabled = true;
            }
        }
    }
}
