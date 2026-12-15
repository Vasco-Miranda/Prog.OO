using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace InventarioFormsApp
{
    internal class Inventario: IEnumerable<Produto>
    {
        // Crie a classe Inventario, que guarda os produtos numa Hashtable em que a chave é o EAN - 13.A classe deve ser enumerável.
        private Hashtable inventario = new Hashtable();

        // Implemente um indexer que aceite um EAN-13 e devolva o respetivo Produto, ou null se não existir.

        public Produto this[long ean13]
        {
            get
            {
                return (Produto) inventario[ean13];
            }
        }

        // Implemente os métodos Adicionar(Produto p), Remover(long ean) e Existe(long ean)
        public void Adicionar(Produto p)
        {
            if (Existe(p.Ean13))
            {
                MessageBox.Show("Produto já existe.");
                return;
            }

            inventario[p.Ean13] = p;
        }

        public void Remover(long ean)
        {
            if(!Existe(ean))
            {
                MessageBox.Show("Produto não existe.");
                return;
            }

            inventario.Remove(ean);
        }

        public bool Existe(long ean)
        {
            return inventario.ContainsKey(ean);
        }


        // Garanta que o programa não falha quando se tenta adicionar um produto com um EAN-13 que já existe, mostrando uma mensagem ao utilizador.

        public IEnumerator<Produto> GetEnumerator()
        {
            return new InventarioEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public ICollection ListKeys()
        {
            return inventario.Keys;
        }
    }

    internal class InventarioEnumerator : IEnumerator<Produto>
    {
        private Inventario inv;

        private IEnumerator keys;

        private long ean;

        public InventarioEnumerator(Inventario inv)
        {
            this.inv = inv;
            this.keys = inv.ListKeys().GetEnumerator();
            Reset();
        }

        public Produto Current
        {
            get
            {
                return inv[ean];
            }
        }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {

            if (keys.MoveNext())
            {
                ean = (long) keys.Current;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            ean = -1;
            keys.Reset();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
