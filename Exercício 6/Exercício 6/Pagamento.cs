using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_6
{
    internal class Pagamento
    {
        private int parcelas;
        public string FormaPagamento { get; set; }
        public int Parcelas
        {
            get { return parcelas; }
            set
            {
                if (value >= 1)
                    parcelas = value;
                else
                    throw new ArgumentException("O número de parcelas deve ser pelo menos 1.");
            }
        }
        public void ExibirDados()
        {
            Console.WriteLine($"Pagamento: {FormaPagamento} | Parcelas: {Parcelas}x");
        }

        public bool ValidarPagamento()
        {
            return !string.IsNullOrWhiteSpace(FormaPagamento) && Parcelas >= 1;
        }
        public double CalcularAcrescimo(double valorBase)
        {
            if (Parcelas > 1)
                return valorBase * 0.05;

            return 0.0;
        }
    }
}
