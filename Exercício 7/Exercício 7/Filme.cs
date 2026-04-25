using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_7
{
    internal class Filme
    {
        public string Nome { get; private set; }
        public string Genero { get; private set; }
        public int DuracaoEmMinutos { get; private set; }
        public int ClassificacaoIndicativa { get; private set; }

        public Filme(string titulo, string genero, int duracaoMinutos, int classificacao)
        {
            Nome = string.IsNullOrWhiteSpace(titulo) ? "Título Não Informado" : titulo;
            Genero = string.IsNullOrWhiteSpace(genero) ? "Não informado" : genero;
            DuracaoEmMinutos = duracaoMinutos <= 0 ? 1 : duracaoMinutos;
            ClassificacaoIndicativa = classificacao < 0 ? 0 : classificacao;
        }
        public void ExibirResumo()
        {
            Console.WriteLine($"Título: {Nome} | Gênero: {Genero} | Duração: {DuracaoEmMinutos} min | Classificação: {ClassificacaoIndicativa} anos");
        }

        public bool EhPermitido(int idadePessoa)
        {
            return idadePessoa >= ClassificacaoIndicativa;
        }
        public void AlterarDuracao(int novaDuracao)
        {
            if (novaDuracao > 0)
            {
                DuracaoEmMinutos = novaDuracao;
                Console.WriteLine($"\n[Sucesso] A duração do filme '{Nome}' foi alterada para {novaDuracao} minutos.");
            }
            else
            {
                Console.WriteLine($"\n[Erro] Falha ao alterar '{Nome}': A nova duração ({novaDuracao} min) deve ser maior que zero.");
            }
        }
    }
}
