using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Carro
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int VelocidadeAtual { get; set; }

        public void Acelerar()
        {
            while (VelocidadeAtual < 80)
            {
                VelocidadeAtual++;
                ExibirVelocidade();
                Thread.Sleep(200);
            }
            Console.WriteLine("Chegou no limite de velocidade permitido");
        }
        public void Frear()
        {
            while (VelocidadeAtual > 0)
            {
                VelocidadeAtual--;
                ExibirVelocidade();
                Thread.Sleep(50);
            }
            Console.WriteLine("Parou");
        }
        public void ExibirVelocidade()
        {
            Console.WriteLine($"Velocidade: {VelocidadeAtual}km/h");
        }
    }
}