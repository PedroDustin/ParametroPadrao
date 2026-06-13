using System;
using System.Collections.Generic;
using System.Text;

namespace ExemploMetodos
{
    internal class ParametroPadrao
    {
        public static void MeuMetodo(string pais = "Brasil")
        {
            Console.WriteLine(pais);
        }

        public static void Main(string[] args)
        {
            MeuMetodo("Africa");
            MeuMetodo("Chile");
            MeuMetodo();
            MeuMetodo("Espanha");
        }
    }
}
