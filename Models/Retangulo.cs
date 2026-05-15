using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Retangulo
    {
        public double Base { get; set; }
        public double Altura { get; set; }
        public double CalcularArea()
        {
            return Base * Altura;
        }
        public double CalcularPerimetro()
        {
            return 2 * (Base + Altura);
        }
    }
}