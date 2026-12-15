using System.Collections;

namespace BalcaoFormsApp
{
    public partial class Form1 : Form
    {
        private Queue<Senha> filaSenhas = new Queue<Senha>();
        private Queue filaSenhasPrioritarias = new Queue();
        private int prioritarias = 0;

        public Form1()
        {
            InitializeComponent();
        }

        public void TirarSenha()
        {
            TipoSenha tipo = TipoSenha.Normal;
            filaSenhas.Enqueue(new Senha(tipo));
        }

        public void TirarSenhaPrioritaria()
        {
            TipoSenha tipo = TipoSenha.Prioritária;
            filaSenhasPrioritarias.Enqueue(new Senha(tipo));
        }

        public void ChamarProxima()
        {
            Senha s;

            if (filaSenhasPrioritarias.Peek() != null)
            {
                s = ChamarProximaPrioritaria();
            } else if (filaSenhas.Peek() != null) 
            {
                prioritarias = 0;
                s = ChamarProximaNormal();
            } else
            {
                MessageBox.Show("Fila Vazia.");
                return;
            }

            MessageBox.Show( "Senha número" + s.Numero.ToString() + " - " + s.Tipo);
        }

        private Senha ChamarProximaPrioritaria()
        {
            if (prioritarias == 3)
            {
                prioritarias = 0;

                if (filaSenhas.Peek() != null)
                {
                    return ChamarProximaNormal();
                }
            }

            prioritarias++;
            return (Senha) filaSenhasPrioritarias.Dequeue();
        }

        private Senha ChamarProximaNormal()
        {
            return (Senha) filaSenhas.Dequeue();

        }


    }
}
