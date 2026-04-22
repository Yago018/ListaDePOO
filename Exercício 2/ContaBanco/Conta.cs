using System;
using System.Collections.Generic;
using System.Text;

namespace ContaBanco
{
    internal class Conta
    {
        public int NumeroConta;
        public string Titular;
        public double Saldo;

        public void ReceberDados()
        {
            Console.Write("Numero: ");
            this.NumeroConta = int.Parse(Console.ReadLine()!);
            Console.Write("Nome: ");
            this.Titular = Console.ReadLine()!;
            Console.Write("Saldo: ");
            this.Saldo = double.Parse(Console.ReadLine()!);
        }
        public void Depositar(double valor)
        {
            valor = double.Parse(Console.ReadLine()!);
            this.Saldo += valor;
        }
        public void Sacar(double saque)
        {
            saque = double.Parse(Console.ReadLine()!);
            if (saque > this.Saldo)
            {
                Console.WriteLine("Saldo Insuficiente");
            }
            else if (saque <= 0)
            {
                Console.WriteLine("Saque tem que ser maior que 0");
            }
            else
            {
                this.Saldo -= saque;
            }
        }
        public string MostrarSaldo()
        {
            return $"Conta: {this.NumeroConta} Titular: {this.Titular} Saldo: {this.Saldo}";
        }
    }
}
