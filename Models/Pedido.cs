using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Pedido
    {
        public int Numero { get; set; }
        public string Produto { get; set; }
        public int Quantidade { get; set; }
        public double PrecoUnitario { get; set; }
        public double CalcularTotal()
        {
            return Quantidade * PrecoUnitario;
        }
        public void DadosDoPedido()
        {
            Console.WriteLine(@$"
Dados do pedido:
Número: {Numero}
Produto: {Produto}
Quantidade: {Quantidade}
Preço Unitário: R${PrecoUnitario}
Preço Total: R${CalcularTotal():F2}");
        }
    }
}