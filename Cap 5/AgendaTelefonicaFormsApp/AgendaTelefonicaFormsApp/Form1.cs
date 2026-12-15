namespace AgendaTelefonicaFormsApp
{
    public partial class Form1 : Form
    {

        private AgendaTelefonica agendaTelefonica = new AgendaTelefonica();
        public Form1()
        {
            InitializeComponent();
        }

        private void addBut_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(nomeTB.Text) || String.IsNullOrEmpty(numeroTB.Text))
                return;

            if (!int.TryParse(numeroTB.Text, out int num))
                return;

            agendaTelefonica.AddContacto(num, nomeTB.Text);

            numeroTB.Clear();
            nomeTB.Clear();
        }

        private void searchNomeBut_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(nomeTB.Text))
                return;

            TelefoneDoContacto telefone = agendaTelefonica[nomeTB.Text];

            numeroTB.Text = telefone.Numero.ToString();
        }

        private void searchNumeroBut_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(numeroTB.Text))
                return;

            if (!int.TryParse(numeroTB.Text, out int num))
                return;

            NomeDoContacto nome = agendaTelefonica[num];

            nomeTB.Text = nome.Nome;
        }
    }
}
