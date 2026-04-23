using System;
using Exercício_5;

class Program
{
    static void Main()
    {
        Hospede p01 = new Hospede();
        p01.ReceberDados();
        Console.WriteLine(p01.MostrarDados());

        Reserva l01 = new Reserva();
        l01.ReceberDados();
        l01.CalcularTotal();
        l01.Desconto();
        Console.WriteLine(l01.MostrarReserva());
    }
}