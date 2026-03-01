using System;
using System.Collections.Generic;
using System.Text;

namespace BancoPOO.Models;

internal class ContaCorrente : Conta
{

    //informo que o construtor da classe ContaCorrente
    //com herança da classe Conta
    //Todos os parâmetros da classe Conta podem ser usados aqui ": base(numero, cliente)"
    public ContaCorrente(int numero, Cliente cliente) : base(numero, cliente)
    {
    }

    
}
