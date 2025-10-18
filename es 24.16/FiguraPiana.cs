using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_24._16
{
    internal abstract class FiguraPiana
    {
        public abstract float Perimetro();
        public abstract float Superficie();
        public override string ToString()
        {
            return $"Perimetro: {Perimetro()}, Superficie: {Superficie()}";
        }
    }
}
