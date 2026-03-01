using System;
using System.Collections.Generic;
using System.Text;

namespace BancoPOO.Models;

public class Emprestimo
{
    public int Id { get; private set; }
    public Conta Conta { get; private set; }
    public decimal Valor { get; private set; }
    public decimal Juros { get; private set; }
    public bool Aprovado { get; private set; }


    //Construtor
    public Emprestimo(int id, Conta conta, decimal valor) 
    { 
        Id = id;
        Conta = conta;
        Valor = valor;
        Juros = valor * 0.10m;
        Aprovado = false;
    }
    public void Aprovar() 
    {
        Aprovado = true;
        Conta.Depositar(Valor);
    }

    public override string ToString()
    {
        return $"Emprestimo #{Id} | Conta: {Conta.Numero} | Valor: {Valor:C} | Aprovado: {Aprovado}";
    }
}
