using System;
using Exercício_4;

class Program
{
    static void Main()
    {
        Salario sal = new Salario();
        sal.ReceberDados();
        sal.CalcularAumento();
        sal.CalcularDesconto();
        Console.WriteLine(sal.MostrarSalario());
    }
}