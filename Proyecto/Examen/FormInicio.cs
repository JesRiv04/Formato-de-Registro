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
    public partial class FormInicio : Form
    {
        public TextBox textBoxPublicacion;
        public String Publicacion;
        
        private string RecibirNombre;
        private string RecibirID;
        private string textBoxPublicacion2;
        public FormInicio(string textBoxPublicacion2, string RecibirNombre, string RecibirID)
        {
            InitializeComponent();
            this.textBoxPublicacion2 = textBoxPublicacion2;
            this.RecibirNombre = RecibirNombre;
            this.RecibirID = RecibirID;
        }
       /* public FormInicio(string textBoxPublicacion2, string RecibirNombre, string RecibirID)
        {
            this.textBoxPublicacion2 = textBoxPublicacion2;
            this.RecibirNombre = RecibirNombre;
            this.RecibirID = RecibirID;
        }*/

        private void FormInicio_Load(object sender, EventArgs e)
        {
            textBoxMuestra.Text = "Publicacion Agregada " + textBoxPublicacion2;
            labelNombre.Text = "Bienvenido " + RecibirNombre;
            labelID.Text = "ID: " + RecibirID;
        }

        private void buttonSalir_Click(object sender, EventArgs e)
        {
            FormPrincipal frmprincipal = new FormPrincipal();
            frmprincipal.ShowDialog();
        }
    }
}
