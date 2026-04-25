using System;
using Exercício_8;

class Program
{
    static void Main()
    {
        Hotel r1 = new Hotel("Carlos", 12);
        Hotel r2 = new Hotel("", -8, 0, -300);
        r1.ExibirReserva();
        r2.ExibirReserva();
        Console.WriteLine($"Total r1 (Carlos): {r1.CalcularTotal():C}");
        Console.WriteLine($"Total r2 (Não informado): {r2.CalcularTotal():C}");
        r1.AdicionarDiarias(2);
        r1.ExibirReserva();
        r2.CancelarReserva();
        r2.ExibirReserva();
        r2.ReativarReserva();
        r2.ExibirReserva();
    }
}