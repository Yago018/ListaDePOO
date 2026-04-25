using System;
using Exercício_6;

class Program
{
    static void Main()
    {
        try
        {
            Cliente cli = new Cliente { Nome = "Maria Oliveira", CPF = "123.456.789-00", Cidade = "Araxá" };
            Vendedor vend = new Vendedor { Nome = "Robinson", PercentualComissao = 5.0 };
            Produto prod = new Produto { Descricao = "Smartphone XYZ", PrecoUnitario = 2500.00, Quantidade = 2 };
            Pagamento pag = new Pagamento { FormaPagamento = "Cartão de Crédito", Parcelas = 3 };
            Entrega ent = new Entrega { TipoEntrega = "Transportadora", Endereco = "Rua Principal, 100", DistanciaKm = 12.5 };
            Console.WriteLine(cli.RetornarApresentacao());
            if (pag.ValidarPagamento())
            {
                Pedido pedido = new Pedido(1001)
                {
                    Cliente = cli,
                    Vendedor = vend,
                    Produto = prod,
                    Pagamento = pag,
                    Entrega = ent
                };
                pedido.ExibirResumo();
            }
            else
            {
                Console.WriteLine("Erro: Pagamento inválido. Não foi possível processar o pedido.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao gerar pedido: {ex.Message}");
        }
    }
}