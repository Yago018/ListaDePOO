using System;
using System.Collections.Generic;
using System.Text;

namespace Exercício_6
{
    internal class Cliente
    {
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Cidade { get; set; }

        public string ExibirDados()
        {
            return $"Nome: {Nome}\nCPF: {CPF}\nCidade: {Cidade}";
        }
        public string RetornarApresentacao()
        {
            return $"Olá {Nome} morador da cidade {Cidade} e que possui o CPF de registro {CPF}";
        }
    }
}
