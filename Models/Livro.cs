using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponivel { get; set; } = true;
        public void EmprestarLivro()
        {
            if (Disponivel)
            {
                Console.WriteLine("Livro emprestado");
                Disponivel = false;
            }
            else
            {
                Console.WriteLine("Livro não emprestado -> ocupado");
            }
        }
        public void DevolverLivro()
        {
            if (!Disponivel)
            {
                Console.WriteLine("Livro devolvido");
                Disponivel = true;
            }
            else
            {
                Console.WriteLine("Já está com o livro");
            }
        }
    }
}