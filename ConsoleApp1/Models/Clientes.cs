using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoPOO.Models;

//representa um cliente do banco
//Exemplifica o encapsulamento via propriedades
public class Cliente //nome da classe do tipo publica
{


    //propriedades da classe - descrevem os elementos para a classe existir
    public int Id { get; set; }
    //o "?" indica que a propriedade Nome aceita nulo. Suportado no C# 8.0 ou posterior
    public string? Nome { get; set; }
    public string? CPF { get; set; }


    //Classe construtora
    //A classe construtora define como a classe será instanciada = criada

    public Cliente(int id, string nome, string cpf) //o construtor recebe três parâmetros (id, nome, cpf)
    {
        Id = id; // significa que o "Id" da classe Clientes recebe o valor do parâmetro "id" da classe construtora
        Nome = nome;
        CPF = cpf;
    }

    //sobrescrita do método ToString() para exibir as informaçoes do cliente
    public override string ToString()
    {
        return $"Id: {Id}, Nome: {Nome}, CPF: {CPF}";
    }

}


