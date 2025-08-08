using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Fecha_N { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
        public string ID { get; set; }
        public Publicacion[] Publicaciones { get; set; }
        public Usuario(string nombre, string apellido, string fecha_N, string email, string contraseña, string id)
        {
            this.Nombre = Nombre;
            this.Apellido = Apellido;
            this.Fecha_N = Fecha_N;
            this.Correo = Correo;
            this.Contraseña = Contraseña;
            this.ID = ID;
        }
    }
}
