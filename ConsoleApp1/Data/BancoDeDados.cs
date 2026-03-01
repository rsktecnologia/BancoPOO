using BancoPOO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BancoPOO.Data;

public static class BancoDeDados
{
    //Array com 100 posições para cada "coluna" (Clientes, Contas, Emprestimos)
    public static Cliente[] Clientes = new Cliente[100];
    public static Conta[] Contas = new Conta[100];
    public static Emprestimo[] Emprestimos = new Emprestimo[100];

    public static int TotalClientes = 0;
    public static int TotalContas = 0;      
    public static int TotalEmprestimos = 0;
}
