using BancoPOO.Data;
using BancoPOO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BancoPOO.Services;

public static class EmprestimoService
{

    public static Emprestimo Solicitar(Conta conta, decimal valor) 
    {
        int id = BancoDeDados.TotalEmprestimos + 1;
        var emp = new Emprestimo(id, conta, valor);

        //regra para a aula: poupança so até 2000

        if (valor <= 2000 || conta is ContaCorrente)
        {
            emp.Aprovar();
        }

        BancoDeDados.Emprestimos[BancoDeDados.TotalEmprestimos++] = emp;
        return emp;

    }
}
