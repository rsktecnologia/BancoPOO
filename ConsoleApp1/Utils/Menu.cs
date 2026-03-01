using System;
using System.Collections.Generic;
using System.Text;
using BancoPOO.Data;
using BancoPOO.Models;
using BancoPOO.Services;

namespace BancoPOO.Utils;

public static class Menu
{
    public static void Exibir()
    {
        while (true)
        {
            Console.WriteLine("\n====== Menu BANCO ======");
            Console.WriteLine("1 - Cadastrar Cliente");
            Console.WriteLine("2 - Criar Conta");
            Console.WriteLine("3 - Depositar");
            Console.WriteLine("4 - Sacar");
            Console.WriteLine("5 - Solicitar Empréstimo");
            Console.WriteLine("6 - Listar Contas");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            //lendo o valor digido
            int opc = int.Parse(Console.ReadLine());
            Console.Clear();
            switch (opc) 
            {
                case 1: CadastrarCliente(); break;
                case 2: CriarConta(); break;
                //case 3: Depositar(); break;
                //case 4: Sacar(); break;
                //case 5: Emprestimo(); break;
                case 6: ListarConta(); break;
                case 0: return;
            }
        }
    }

    private static void CadastrarCliente() 
    {
        Console.WriteLine("Nome do cliente: ");
        string nome = Console.ReadLine();
        Console.WriteLine("CPF do cliente: ");
        string cpf = Console.ReadLine();

        int id = BancoDeDados.TotalClientes + 1;
        var cliente = new Cliente(id, nome, cpf);
        BancoDeDados.Clientes[BancoDeDados.TotalClientes++] = cliente;
        Console.WriteLine("Cliente cadastrado com sucesso!");
    }

    private static void ListarConta()
    {
        Console.WriteLine("====== LISTAR CONTAS ======");
        for (int i = 0; i < BancoDeDados.TotalClientes; i++)
        {
            var conta = BancoDeDados.Contas[i];
            if (conta == null) 
            {
                Console.WriteLine("Nenhuma conta cadastrada.");
                continue;
            }
            if (conta.Cliente == null) 
            {
                Console.WriteLine("Conta com cliente inválido.");
                continue;
            }

            Console.WriteLine($"Conta #{conta.Numero} | Cliente: {conta.Cliente.Nome} | Saldo: {conta.Saldo:C}");
        }
    }


    //PAREI AQUI!!!
    private static void CriarConta() 
    {
        Console.Clear();
        Console.WriteLine("====== CRIAR CONTA ======");

        //Receber dados do cliente
        Console.WriteLine("Nome do cliente: ");
        string nome = Console.ReadLine();

        Console.WriteLine("CPF do cliente: ");
        string cpf = Console.ReadLine();

        //Gerar o id do cliente
        int id = BancoDeDados.TotalClientes + 1;

        //Criar o cliente
        var cliente = new Cliente(id, nome, cpf);

        //Armazenar o cliente no banco de dados (Array)
        BancoDeDados.Clientes[BancoDeDados.TotalClientes++] = cliente;
        
        //Decomentar aqui!!!
        //BancoDeDados.TotalClientes++;

        //Criar conta
        Console.WriteLine("\nTipo da Conta");
        Console.WriteLine("1 - Conta Corrente");
        Console.WriteLine("2 - Conta Poupança");
        Console.Write("Escolha: ");
        int tipoConta = int.Parse(Console.ReadLine());

        int numeroConta = new Random().Next(1000, 9999);

        Conta novaConta;
        if (tipoConta == 1)
        {
            novaConta = new ContaCorrente(numeroConta, cliente);
        }
        else 
        {
            novaConta = new ContaPoupanca(numeroConta, cliente);
        }

        //Salvar no banco de dados - Array Contas
        BancoDeDados.Contas[BancoDeDados.TotalContas++] = novaConta;
        //BancoDeDados.TotalContas++;

        //FeedBack Final
        Console.WriteLine("\nCadastro com sucesso!");
        Console.WriteLine($"Cliente: {cliente.Nome}");
        Console.WriteLine($"Conta número: {novaConta.Numero}");
        Console.WriteLine($"Tipo da Conta: " + (tipoConta == 1? "Corrente" : "Poupança"));

        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();

    }
}

