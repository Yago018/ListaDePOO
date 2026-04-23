using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_5
{
    internal class Reserva
    {
        public int NumeroReserva;
        public int QuantidadeDiarias;
        public double ValorDiaria;
        public double ValorTotal;

        public void ReceberDados()
        {
            Console.Write("Numero Da Reserva: ");
            this.NumeroReserva = int.Parse(Console.ReadLine());
            Console.Write("Quantidade de Diarias: ");
            this.QuantidadeDiarias = int.Parse(Console.ReadLine());
            Console.Write("Valor da Diaria: ");
            this.ValorDiaria = double.Parse(Console.ReadLine());
        }
        public void CalcularTotal()
        {
            this.ValorTotal = this.QuantidadeDiarias * this.ValorDiaria;
        }
        public void Desconto()
        {
            Console.Write("Desconto: ");
            double percentual = double.Parse(Console.ReadLine());
            double ValorDesconto = this.ValorTotal * (percentual / 100);
            this.ValorTotal = this.ValorTotal - ValorDesconto;
        }
        public string MostrarReserva()
        {
            return $"Numero da Reserva: {this.NumeroReserva}\nQuantidade de diarias: {this.QuantidadeDiarias}\nValor das diarias: {this.ValorDiaria}\nValor total: {this.ValorTotal}";
        }
    }
}
