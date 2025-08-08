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
    public partial class FormPublicacion : Form
    {
        public string RecibirNombre;
        public string RecibirID;
        public string textBoxPublicacion2;

        public FormPublicacion(string RecibirNombre, string RecibirID)
        {
            InitializeComponent();
            this.RecibirNombre = RecibirNombre;
            this.RecibirID = RecibirID;
        }

       /* public FormPublicacion()
        {
       
        }*/

        private void FrmPublicacion_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Su publicacion ha sido Creada", "Aviso", MessageBoxButtons.OK);
            textBoxPublicacion2 = textBoxPublicacion.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormInicio ventanaInicio = new FormInicio(textBoxPublicacion2, RecibirNombre, RecibirID);
            ventanaInicio.ShowDialog();
        }
    }
}
