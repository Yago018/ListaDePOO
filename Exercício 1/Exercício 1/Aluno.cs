using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_1
{
    internal class Aluno
    {
        public int RA;
        public string Nome;
        public double NotaProva;
        public double NotaTrabalho;
        public double NotaFinal;

        public void CalcularMedia()
        {
            this.NotaFinal = (this.NotaTrabalho + this.NotaProva) / 2;
        }
        public string CalcularNotaFinal() 
        {
            if (this.NotaFinal < 7)
            {
                return $"Falta {10 - this.NotaFinal}";
            }
            return "Aprovado";
        }
        public double ImprimirNotaFinal()
        {
            return this.NotaFinal;
        }
        public void ReceberDados()
        {
            Console.Write("RA: ");
            this.RA = int.Parse(Console.ReadLine());
            Console.Write("Nome: ");
            this.Nome = Console.ReadLine();
            Console.Write("Nota Prova: ");
            this.NotaProva = double.Parse(Console.ReadLine());
            Console.Write("Nota Trabalho: ");
            this.NotaTrabalho = double.Parse(Console.ReadLine());
        }
    }
}
