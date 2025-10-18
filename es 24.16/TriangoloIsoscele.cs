using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._16
{
    internal class TriangoloIsoscele : FiguraPiana
    {
        public float LatoObliquo { get; set; }
        public float Base { get; set; }
        public TriangoloIsoscele(float l,float b)
        {
            LatoObliquo = l;
            Base = b;
        }
        public override float Perimetro()
        {
            return 2 * LatoObliquo + Base;
        }
        public override float Superficie()
        {
            float altezza = (float)Math.Sqrt(LatoObliquo * LatoObliquo - ((Base / 2)*(Base/2)));    // cateto2 = radice(ipotenusa alla 2 − cateto1 alla 2)
            return (Base * altezza) / 2;
        }
    }
}
