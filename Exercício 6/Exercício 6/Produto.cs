using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_6
{
    internal class Produto
    {
        private double precoUnitario;
        private int quantidade;
        public string Descricao { get; set; }
        public double PrecoUnitario
        {
            get { return precoUnitario; }
            set
            {
                if (value >= 0)
                    precoUnitario = value;
                else
                    throw new ArgumentException("O preço unitário não pode ser negativo.");
            }
        }
        public int Quantidade
        {
            get { return quantidade; }
            set
            {
                if (value > 0)
                    quantidade = value;
                else
                    throw new ArgumentException("A quantidade deve ser maior que zero.");
            }
        }
        public void ExibirDados()
        {
            Console.WriteLine($"Produto: {Descricao} | Preço Unitário: {PrecoUnitario:C} | Qtd: {Quantidade}");
        }

        public double CalcularSubtotal()
        {
            return PrecoUnitario * Quantidade;
        }
    }
}
