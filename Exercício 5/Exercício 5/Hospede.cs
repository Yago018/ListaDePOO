using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_5
{
    internal class Hospede
    {
        public string Nome;
        public string CPF;
        public string Telefone;

        public void ReceberDados()
        {
            Console.Write("Nome: ");
            this.Nome = Console.ReadLine();
            Console.Write("CPF: ");
            this.CPF = Console.ReadLine();
            Console.Write("Telefone: ");
            this.Telefone = Console.ReadLine();
        }
        public string MostrarDados()
        {
            return $"Nome: {this.Nome}\nCPF: {this.CPF}\nTelefone: {this.Telefone}";
        }
    }
}
