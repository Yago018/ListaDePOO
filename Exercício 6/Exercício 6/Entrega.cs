using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_6
{
    internal class Entrega
    {
        private double distanciaKm;
        public string Endereco { get; set; }
        public string TipoEntrega { get; set; }
        public double DistanciaKm
        {
            get { return distanciaKm; }
            set
            {
                if (value >= 0)
                    distanciaKm = value;
                else
                    throw new ArgumentException("A distância da entrega não pode ser negativa.");
            }
        }
        public void ExibirDados()
        {
            Console.WriteLine($"Entrega: {TipoEntrega} | Endereço: {Endereco} | Distância: {DistanciaKm}km");
        }
        public double CalcularTaxaEntrega()
        {
            return DistanciaKm * 2.50;
        }
    }
}
