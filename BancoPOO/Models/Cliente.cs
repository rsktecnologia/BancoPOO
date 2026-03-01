using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoPOO.Models;

    //representa um cliente do banco
    //Exemplifica o encapsulamento via propriedades
    public class Cliente    //nome da classedo tipo publica
    {
        //propriedades da classe - descrevem os elementos para a classe existir
        public int Id { get; set; }
        //o "?" indica que a propriedade Nome aceita nulo. Suportado no C# 8.0 ou posterior.
        //public string? Nome { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
    }

