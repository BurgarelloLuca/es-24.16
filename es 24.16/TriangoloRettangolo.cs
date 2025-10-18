using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._16
{
    internal class TriangoloRettangolo : FiguraPiana
    {
        public  float cateto1 { get; set; }
        public  float cateto2 { get; set; }

        public TriangoloRettangolo(float c1, float c2)
        {
            cateto1 = c1;
            cateto2 = c2;
        }
        public override float Perimetro()
        {
            float ipotenusa = (float)Math.Sqrt(cateto1 * cateto1 + cateto2 * cateto2);
            return cateto1 + cateto2 + ipotenusa;
        }
        public override float Superficie()
        {
            return (cateto1 * cateto2) / 2;
        }
    }
}
