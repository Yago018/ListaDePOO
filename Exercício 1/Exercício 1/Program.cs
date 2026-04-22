using System;
using Exercício_1;

class Program
{
    static void Main()
    {
        Aluno a01 = new Aluno();
        a01.ReceberDados();
        a01.CalcularMedia();
        Console.WriteLine($"{a01.CalcularNotaFinal()}");
        Console.WriteLine(a01.ImprimirNotaFinal());
    }
}