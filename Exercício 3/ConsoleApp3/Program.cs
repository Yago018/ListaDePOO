using System;
using ConsoleApp3;

class Program
{
    static void Main()
    {
        Class1 y = new Class1();
        y.ReceberDados();
        y.AdicionarEstoque();
        y.RemoverEstoque();
        Console.WriteLine(y.MostrarProduto());
    }
}