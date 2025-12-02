using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    public class Forma
    {
        public int X { get; protected set; }
        public int Y { get; protected set; }
        public int Altura { get; set; }
        public int Largura { get; set; }
        public int Raio { get; set; }

        public virtual void Desenhar()
        {
            Console.WriteLine("Desenhando uma forma genérica.");
        }

        public virtual void Area()
        {
            int area = Altura * Largura;
            Console.WriteLine($"Área do retângulo: {area}");
        }

    }

    public class Circulo : Forma
    {
        public override void Desenhar()
        {
            base.Desenhar();
            Console.WriteLine("Desenhando um círculo.");
        }
        public override void Area()
        {
            double area = Math.PI * Raio * Raio;
            Console.WriteLine($"Área do círculo: {area}");
        }
    }

    public class Retangulo : Forma
    {
        public override void Desenhar()
        {
            base.Desenhar();
            Console.WriteLine("Desenhando um retângulo.");
        }
        public override void Area()
        {
            base.Area();
        }
    }

    public class Triangulo : Forma
    {
        public override void Desenhar()
        {
            base.Desenhar();
            Console.WriteLine("Desenhando um triângulo.");
        }
        public override void Area()
        {
            double area = (Altura * Largura) / 2.0;
            Console.WriteLine($"Área do triângulo: {area}");
        }
    }




}
