using System;
using ContaBanco;

class program
{
    static void Main()
    {
        Conta primeiro = new Conta();
        primeiro.ReceberDados();
        Console.Write("Deposito: ");
        double valor = double.Parse(Console.ReadLine());
        primeiro.Depositar(valor);
        Console.Write("Saque: ");
        double saque = double.Parse(Console.ReadLine());
        primeiro.Sacar(saque);
        primeiro.MostrarSaldo();

    }
}