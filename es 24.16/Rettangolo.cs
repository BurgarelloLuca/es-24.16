using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._16
{
    internal class Rettangolo : FiguraPiana
    {
        public float Lato1 { get; set; }
        public float Lato2 { get; set; }
        public Rettangolo(float l1, float l2)
        {
            Lato1 = l1;
            Lato2 = l2;
        }
        public override float Perimetro()
        {
            return (Lato1*2)+(Lato2*2);
        }
        public override float Superficie()
        {
            return Lato1 * Lato2;
        }
    }
}
