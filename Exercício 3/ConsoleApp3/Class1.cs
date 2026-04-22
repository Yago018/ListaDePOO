using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class Class1
    {
        public int CodigoProduto;
        public string NomeProduto;
        public double Preco;
        public int QuantidadeEstoque = 0;

        public void ReceberDados()
        {
            Console.Write("Codigo do Produto: ");
            this.CodigoProduto = int.Parse(Console.ReadLine());
            Console.Write("Nome do Produto: ");
            this.NomeProduto = Console.ReadLine();
            Console.Write("Preço: ");
            this.Preco = double.Parse(Console.ReadLine());
            Console.Write("Quantidade: ");
            this.QuantidadeEstoque = int.Parse(Console.ReadLine());
        }
        public void AdicionarEstoque(int q)
        {
            Console.Write("Quantidade que deve ser adicionada ao estoque: ");
            q = int.Parse(Console.ReadLine());
            this.QuantidadeEstoque += q;
        }
        public void RemoverEstoque(int q)
        {
            Console.Write("Quantidade que deve ser removida do estoque: ");
            q = int.Parse(Console.ReadLine());
            this.QuantidadeEstoque -= q;
        }
        public string MostrarProduto()
        {
            return $"O codigo do produto: {this.CodigoProduto};\nO nome do produto: {this.NomeProduto};\nEstoque dele: {this.QuantidadeEstoque}";
        }
    }
}
