namespace es_24._16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<FiguraPiana> figure = new List<FiguraPiana>()
            {
               new Rettangolo(4,5),
               new Cerchio(3),
               new TriangoloIsoscele(4,5),
               new TriangoloRettangolo(3,4),
               new TriangoloEquilatero(6),
               new Quadrato(4)
            };
            foreach (FiguraPiana figura in figure)
            {
                Console.WriteLine($"Figura: {figura.GetType().Name}");
                Console.WriteLine($"{figura.ToString()}");
                Console.WriteLine();
            }
        }
    }
}
