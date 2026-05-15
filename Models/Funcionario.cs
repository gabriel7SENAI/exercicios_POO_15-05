using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercicios_POO_14_05.Models
{
    public class Funcionario
    {
        public string Nome { get; set; }
        private double Salario { get; set; }
        public double DefinirSalario(double valor)
        {
            return Salario = valor;
        }
        public double AumentarSalario(double porcentagem)
        {
            double aumento = Salario * (porcentagem / 100);
            return Salario += aumento;
        }
        public void DadosFuncionario()
        {
            Console.WriteLine($"Funcionário: {Nome} | Salário: {Salario:F2}");
        }
    }
}