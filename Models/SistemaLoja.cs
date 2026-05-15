using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class SistemaLoja
    {
        List<SistemaLoja> produtos = new List<SistemaLoja>();
        public SistemaLoja(string nome, int quantidade, double precoUnitario)
        {
            NomeDoProduto = nome;
            QuantidadeDeProdutos = quantidade;
            PrecoUnitario = precoUnitario;
        }
        public string NomeDoProduto { get; set; }
        public int QuantidadeDeProdutos { get; set; }
        public double PrecoUnitario { get; set; }
        public void AdicionarProduto()
        {
            foreach (var p in produtos)
            {
                if (p.NomeDoProduto.ToLower() == NomeDoProduto.ToLower())
                {
                    p.QuantidadeDeProdutos += QuantidadeDeProdutos;
                    p.PrecoUnitario = PrecoUnitario;
                    return;
                }
            }
            produtos.Add(new SistemaLoja(
                NomeDoProduto,
                QuantidadeDeProdutos,
                PrecoUnitario
            ));
        }
        public void MostrarProdutos()
        {
            Console.WriteLine("Dados dos produtos da loja: ");
            foreach (var p in produtos)
            {
                Console.WriteLine(@$"{produtos.IndexOf(p) + 1}° Produto -> {p.NomeDoProduto}
Quantidade: {p.QuantidadeDeProdutos}
Preço Unitário: R${p.PrecoUnitario}
Preço Total: R${p.PrecoUnitario * p.QuantidadeDeProdutos}
");
            }
        }
    }
}