using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Jogo
    {
        public string Nome { get; set; }
        public string Plataforma { get; set; }
        public int Pontuacao { get; set; }

        public void Jogar()
        {
            Console.WriteLine("Jogando..");
        }
        public void SalvarProgresso(int tempo)
        {
            Console.WriteLine($"Progresso Salvo em {Nome} -> {Plataforma} | Tempo de Jogo(segundos): {tempo}s");
        }
        public void MostrarPontuacao()
        {
            Console.WriteLine($"Pontuação final: {Pontuacao}");
        }
    }
}