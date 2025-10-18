using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._16
{
    internal class Cerchio : FiguraPiana
    {
        public float Raggio { get; set; }
        public Cerchio(float r)
        {
            Raggio = r;
        }
        public override float Perimetro()
        {
            return 2 * (float)Math.PI * Raggio;
        }
        public override float Superficie()
        {
            return (float)Math.PI * Raggio * Raggio;
        }
    }
}
