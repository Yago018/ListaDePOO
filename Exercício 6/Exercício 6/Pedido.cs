using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_6
{
    internal class Pedido
    {
        private Cliente cliente;
        private Vendedor vendedor;
        private Produto produto;
        private Pagamento pagamento;
        private Entrega entrega;
        public int Numero { get; private set; }
        public Cliente Cliente
        {
            get { return cliente; }
            set { cliente = value ?? throw new ArgumentNullException("O cliente não pode ser nulo."); }
        }
        public Vendedor Vendedor
        {
            get { return vendedor; }
            set { vendedor = value ?? throw new ArgumentNullException("O vendedor não pode ser nulo."); }
        }
        public Produto Produto
        {
            get { return produto; }
            set { produto = value ?? throw new ArgumentNullException("O produto não pode ser nulo."); }
        }
        public Pagamento Pagamento
        {
            get { return pagamento; }
            set { pagamento = value ?? throw new ArgumentNullException("O pagamento não pode ser nulo."); }
        }
        public Entrega Entrega
        {
            get { return entrega; }
            set { entrega = value ?? throw new ArgumentNullException("A entrega não pode ser nula."); }
        }
        public Pedido(int numero)
        {
            Numero = numero;
        }
        public double CalcularValorFinal()
        {
            double subtotal = Produto.CalcularSubtotal();
            double taxaEntrega = Entrega.CalcularTaxaEntrega();
            double acrescimo = Pagamento.CalcularAcrescimo(subtotal);

            return subtotal + taxaEntrega + acrescimo;
        }
        public double CalcularComissaoVendedor()
        {
            return Vendedor.CalcularComissao(CalcularValorFinal());
        }
        public void ExibirResumo()
        {
            Cliente.ExibirDados();
            Vendedor.ExibirDados();
            Produto.ExibirDados();
            Pagamento.ExibirDados();
            Entrega.ExibirDados();
            double subtotal = Produto.CalcularSubtotal();
            double taxaEntrega = Entrega.CalcularTaxaEntrega();
            double acrescimo = Pagamento.CalcularAcrescimo(subtotal);
            double valorFinal = CalcularValorFinal();

            Console.WriteLine($"Subtotal: {subtotal:C}");
            Console.WriteLine($"Taxa de Entrega: {taxaEntrega:C}");
            Console.WriteLine($"Acréscimo: {acrescimo:C}");
            Console.WriteLine($"Valor Total a Pagar: {valorFinal:C}");
            Console.WriteLine($"Comissão a receber ({Vendedor.Nome}): {CalcularComissaoVendedor():C}");
        }
    }
}
