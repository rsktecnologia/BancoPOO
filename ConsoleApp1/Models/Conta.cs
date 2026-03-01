using System;
using System.Collections.Generic;
using System.Text;

namespace BancoPOO.Models;

//abstract = não pode ser instanciada diretamente
public abstract class Conta
{

    public int Numero { get; set; } //Número da conta 
    public Cliente Cliente { get; set; } //Cliente dono da conta
    public decimal Saldo { get; protected set; } // Saldo da conta, "protected" = protegido para ser alterado apenas dentro da classe ou subclasses

    //Construtor da classe Conta

    public Conta(int numero, Cliente cliente) 
    { 
        Numero = numero;
        Cliente = cliente;
        Saldo = 0; //saldo inicial da conta = zero
    }

    public void Depositar(decimal valor)
    {
        Saldo = Saldo + valor; //Saldo += valor;
    }

    public void Sacar(decimal valor) 
    {
        if (valor > Saldo)
        {
            Console.WriteLine("Saldo insuficiente");
        }
        else
        {
            Saldo = Saldo - valor; //Saldo -= valor;
        }
    }

}
