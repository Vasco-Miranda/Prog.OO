using System;
using System.Collections.Generic;
using System.Text;

namespace InventarioFormsApp
{
    internal class Produto
    {
        public long Ean13 { get; private set; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int Stock { get; private set; }

        public Produto(long ean13, string nome, decimal preco, int stock)
        {
            Ean13 = ean13;
            Nome = nome;
            Preco = preco;
            Stock = stock;
        }
    }
}
