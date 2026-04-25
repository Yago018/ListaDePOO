using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_8
{
    internal class Hotel
    {
        public string NomeHospede { get; private set; }
        public int NumeroQuarto { get; private set; }
        public int QuantidadeDiarias { get; private set; }
        public double ValorDiaria { get; private set; }
        public string StatusReserva { get; private set; }

        public Hotel(string nome, int numeroQuarto, int quantidadeDiarias, double valorDiaria)
        {
            NomeHospede = string.IsNullOrWhiteSpace(nome) ? "Hóspede não informado" : nome;
            NumeroQuarto = numeroQuarto <= 0 ? 1 : numeroQuarto;
            QuantidadeDiarias = quantidadeDiarias <= 0 ? 1 : quantidadeDiarias;
            ValorDiaria = valorDiaria <= 0 ? 50.0 : valorDiaria;
            StatusReserva = "Ativa";
        }
        public Hotel(string nome, int numeroQuarto) : this(nome, numeroQuarto, 0, 0)
        {
        }
        public double CalcularTotal()
        {
            return QuantidadeDiarias * ValorDiaria;
        }
        public void ExibirReserva()
        {
            Console.WriteLine($"[Reserva] Hóspede: {NomeHospede} | Quarto: {NumeroQuarto} | Diárias: {QuantidadeDiarias} | Valor/Dia: {ValorDiaria:C} | Status: {StatusReserva}");
        }
        public void AdicionarDiarias(int quantidade)
        {
            if (quantidade > 0)
            {
                QuantidadeDiarias += quantidade;
                Console.WriteLine($"\n[Sucesso] {quantidade} diária(s) adicionada(s) para {NomeHospede}.");
            }
        }
        public void CancelarReserva()
        {
            StatusReserva = "Cancelada";
            Console.WriteLine($"\n[Aviso] A reserva de {NomeHospede} foi CANCELADA.");
        }

        public void ReativarReserva()
        {
            StatusReserva = "Ativa";
            Console.WriteLine($"\n[Aviso] A reserva de {NomeHospede} foi REATIVADA.");
        }
    }
}
