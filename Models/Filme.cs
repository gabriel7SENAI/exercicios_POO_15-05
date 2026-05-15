using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Filme
    {
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public TimeSpan Duracao { get; set; }
        public void ExibirInformacoes()
        {
            Console.WriteLine($"Título: {Titulo} | Gênero: {Genero} | Duração: {Duracao.Hours}h{Duracao.Minutes}min");
        }
        public void IniciarFilme(TimeSpan duracao)
        {
            int horas = duracao.Hours;
            int minutos = duracao.Minutes;

            Console.WriteLine("Filme iniciado.");
            while (horas >= 0 && minutos > 0)
            {
                Console.WriteLine($"Assitindo {Titulo}({Genero}), tempo restante: {horas}h {minutos}min");
                Thread.Sleep(100);
                minutos--;
                if (horas != 0 && minutos == 0)
                {
                    horas--;
                    minutos = 60;
                }
            }
            Console.WriteLine("Finalizado");
            Console.WriteLine($"Título: {Titulo} | Gênero: {Genero} | Duração: {Duracao.Hours}h{Duracao.Minutes}min");
        }
    }
}