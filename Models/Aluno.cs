using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Aluno
    {
        public string Nome { get; set; }
        public double NotaUm { get; set; }
        public double NotaDois { get; set; }
        public double CalcularMedia()
        {
            double soma = NotaUm + NotaDois;
            return soma / 2;
        }
        public void Verificacao()
        {
            if (CalcularMedia() >= 7)
            {
                Console.WriteLine($"{Nome} aprovado com média de {CalcularMedia():F2}");
            }
            else if (CalcularMedia() >= 5)
            {
                Console.WriteLine($"{Nome} de recuperação com média de {CalcularMedia():F2}");
            }
            else
            {
                Console.WriteLine($"{Nome} reprovado com média de {CalcularMedia():F2}");
            }
        }
    }
}