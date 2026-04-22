using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_4
{
    internal class Salario
    {
        public string NomeFuncionario;
        public double SalarioBase;
        public double SalarioFinal;
        
        public void ReceberDados()
        {
            Console.Write("Nome: ");
            this.NomeFuncionario = Console.ReadLine();
            Console.Write("Salario: ");
            this.SalarioBase = double.Parse(Console.ReadLine());

            this.SalarioFinal = this.SalarioBase;

        }
        public void CalcularAumento()
        {
            Console.Write("Aumento: ");
            double Percentual = double.Parse(Console.ReadLine());
            this.SalarioFinal += (Percentual/100) * this.SalarioFinal;
        }
        public void CalcularDesconto()
        {
            Console.Write("Desconto: ");
            double Percentual = double.Parse(Console.ReadLine());
            this.SalarioFinal -= (Percentual / 100) * this.SalarioFinal;
        }
        public string MostrarSalario()
        {
            return $"Nome: {this.NomeFuncionario}\nSalario Base: {this.SalarioBase}\nSalário Final {this.SalarioFinal}";
        }
    }
}
