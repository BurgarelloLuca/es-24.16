using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._16
{
    internal class Quadrato : FiguraPiana
    {
        public float Lato { get; set; }
        public Quadrato(float l)
        {
            Lato = l;
        }
        public override float Perimetro()
        {
            return 4 * Lato;
        }
        public override float Superficie()
        {
            return Lato * Lato;
        }
    }
}
