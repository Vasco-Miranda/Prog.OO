using System.Globalization;

namespace RepoGenFormsApp
{
    public partial class Form1 : Form
    {
        private readonly GestorEncomendas _gestor = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal valor = LerValor();
                Encomenda encomenda = new(txtCodigo.Text, txtCliente.Text, valor);

                if (_gestor.RegistarEncomenda(encomenda))
                {
                    Escrever($"Registada: {encomenda} (Na fila: {_gestor.TotalNaFila})");
                    LimparCamposEntrada();
                }
                else
                {
                    Escrever($"Já existe uma encomenda com o código '{encomenda.Codigo}'.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro de validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Introduza um código para pesquisar.", "Pesquisa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Encomenda? encontrada = _gestor.PesquisarPorCodigo(txtCodigo.Text);
            if (encontrada is null)
                Escrever($"Encomenda '{txtCodigo.Text.Trim().ToUpperInvariant()}' não encontrada no dicionário.");
            else
                Escrever($"Encontrada: {encontrada}");

            LimparCamposEntrada();
        }

        private void btnVerProxima_Click(object sender, EventArgs e)
        {
            Encomenda? proxima = _gestor.VerProximaExpedicao();
            Escrever(proxima is null
                ? "A fila de expedição está vazia."
                : $"Próxima na fila: {proxima}");
        }

        private void btnExpedir_Click(object sender, EventArgs e)
        {
            Encomenda? expedida = _gestor.ExpedirProximaEncomenda();
            Escrever(expedida is null
                ? "Não existem encomendas pendentes para expedir."
                : $"Expedida: {expedida} (Restantes na fila: {_gestor.TotalNaFila})");
        }

        private void btnListarTodas_Click(object sender, EventArgs e)
        {
            Escrever($"=== Todas as Encomendas ({_gestor.TotalEncomendas}) ===");
            foreach (Encomenda encomenda in _gestor.ListarEncomendas())
            {
                Escrever(encomenda.ToString());
            }
            Escrever("================");
        }

        private void btnLimparResultados_Click(object sender, EventArgs e) => rtbResultados.Clear();

        private decimal LerValor()
        {
            string normalizado = txtValor.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(normalizado, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal valor))
                throw new FormatException("Introduza um valor numérico válido para a encomenda.");

            return valor;
        }

        private void LimparCamposEntrada()
        {
            txtCodigo.Clear();
            txtCliente.Clear();
            txtValor.Clear();
            txtCodigo.Focus();
        }

        private void Escrever(string mensagem) => rtbResultados.AppendText(mensagem + Environment.NewLine);
    }
}
