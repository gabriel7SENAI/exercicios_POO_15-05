using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Celular
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Bateria { get; set; }

        public void Ligar()
        {
            Console.WriteLine("Celular Ligado");
        }
        public int Carregar()
        {
            return Bateria++;
        }
        public void MostrarStatus()
        {
            Console.WriteLine($"Marca: {Marca} | Modelo: {Modelo} | Bateria: {Bateria}%");
        }
    }
}