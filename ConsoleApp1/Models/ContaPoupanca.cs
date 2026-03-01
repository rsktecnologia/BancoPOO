using System;
using System.Collections.Generic;
using System.Text;

namespace BancoPOO.Models;

public class ContaPoupanca : Conta
{
    //informo que o construtor da classe ContaCorrente
    //com herança da classe Conta
    //Todos os parâmetros da classe Conta podem ser usados aqui ": base(numero, cliente)"
    public ContaPoupanca(int numero, Cliente cliente) : base(numero, cliente)
    { 
    }

    


}
