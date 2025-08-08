using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }
        private void ControlBotones()
        {

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void buttonCrear_Click(object sender, EventArgs e)
        {
            Usuario U1 = new Usuario(textBoxNombre.Text, textBoxApellido.Text, textBoxFecha.Text, textBoxCorreo.Text, textBoxContraseña.Text, textBoxID.Text);
            FormPublicacion ventanaPublicacion = new FormPublicacion(textBoxNombre.Text, textBoxID.Text);
            ventanaPublicacion.ShowDialog();
        }
        private void buttonSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            buttonCrear.Enabled = true;
        }
        private void textBoxNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
