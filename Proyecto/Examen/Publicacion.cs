using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen
{
    public class Publicacion
    {
        public string Contenido { get; set; }
        public string Fecha_C { get; set; }
        public int NumRec { get; set; }

        public Publicacion(string contenido, string fecha_C, int numRec)
        {
            this.Contenido = contenido;
            this.Fecha_C = fecha_C;
            this.NumRec = numRec;
        }
    }
}
