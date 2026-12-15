using System;
using System.Collections.Generic;
using System.Text;

namespace InscricoesFormsApp1
{
    internal class Aluno
    {
        private static int proxNumAluno = 10000;

        private int numero;
        private string nome;
        private string nomeMeio;
        private string apelido;
        private DateOnly nascimento;
        private string email;

        public int Numero
        {
            get { return numero; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string NomeMeio
        {
            get { return nomeMeio; }
            set { nomeMeio = value; }
        }

        public string Apelido
        {
            get { return apelido; }
            set { apelido = value; }
        }

        public DateOnly Nascimento
        {
            get { return nascimento; }
            set {  nascimento = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public Aluno(string nome, string nomeMeio, string apelido, DateOnly nascimento, string email)
        {
            this.numero = proxNumAluno;
            proxNumAluno++;

            this.nome = nome;
            this.nomeMeio = nomeMeio;
            this.apelido = apelido;
            this.nascimento = nascimento;
            this.email = email;
        }
    }
}
