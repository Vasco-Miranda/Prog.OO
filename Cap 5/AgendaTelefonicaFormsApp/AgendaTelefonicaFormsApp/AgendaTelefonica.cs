using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace AgendaTelefonicaFormsApp
{
    internal class AgendaTelefonica
    {
        private ArrayList listaTelefones = new ArrayList();
        // private TelefoneDoContacto[] listaTelefones = new TelefoneDoContacto[100];
        private ArrayList listaNomes = new ArrayList();
        //private NomeDoContacto[] listaNomes = new NomeDoContacto[100];

        public TelefoneDoContacto this[string nome]
        {
            get
            {
                NomeDoContacto other = new NomeDoContacto(nome);
                NomeDoContacto n = (NomeDoContacto) listaNomes[listaNomes.IndexOf(other)];

                return new TelefoneDoContacto(n.Numero, nome);
            }
        }

        public NomeDoContacto this[int numero]
        {
            get
            {
                TelefoneDoContacto other = new TelefoneDoContacto(numero);
                TelefoneDoContacto n = (TelefoneDoContacto) listaTelefones[listaTelefones.IndexOf(other)];

                return new NomeDoContacto(numero, n.Nome);
            }
        }

        public AgendaTelefonica() { }

        public void AddContacto(int numero, string nome) 
        {
            TelefoneDoContacto telefone = new TelefoneDoContacto(numero, nome);
            NomeDoContacto nomec = new NomeDoContacto(numero, nome);

            listaTelefones.Add(telefone);
            listaNomes.Add(nomec);
        }
    }
}
