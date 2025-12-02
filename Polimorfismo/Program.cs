using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Forma a = new Forma();
            Forma t = new Triangulo();
            Forma c = new Circulo();
            Forma r = new Retangulo();


            Console.WriteLine("Forma");
            a.Desenhar();
            Console.WriteLine("Triângulo");
            t.Desenhar();
            Console.WriteLine("Círculo");
            c.Desenhar();
            Console.WriteLine("Retângulo");
            r.Desenhar();
            Console.ReadKey();
        }
    }
}
