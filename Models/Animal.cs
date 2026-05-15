using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Animal
    {
        public string Nome { get; set; }
        public void EmitirSom()
        {
            switch (Nome)
            {
                case "cachorro": Console.WriteLine("au au"); break;
                case "gato": Console.WriteLine("miau"); break;
                case "vaca": Console.WriteLine("muuu"); break;
                case "pato": Console.WriteLine("qua qua"); break;
                case "pernilongo": Console.WriteLine("bzzzzz"); break;
                default: Console.WriteLine("Animal não encontrado"); break;
            }
        }
    }
}