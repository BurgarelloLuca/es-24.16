using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._16
{
    internal class TriangoloEquilatero : FiguraPiana
    {
        public float Lato { get; set; }
        public TriangoloEquilatero(float l)
        {
            Lato = l;
        }
        public override float Perimetro()
        {
            return 3 * Lato;
        }
        public override float Superficie()
        {
            float altezza = (float)Math.Sqrt(Lato * Lato - ((Lato / 2) * (Lato / 2)));    // cateto2 = radice(ipotenusa alla 2 − cateto1 alla 2)
            return (Lato * altezza) / 2;
        }

    }
}
