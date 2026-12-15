using RedeTransportesFormsApp.Interfaces;
using RedeTransportesFormsApp.Objects;
using System.Collections;
using System.Globalization;

namespace RedeTransportesFormsApp
{
    public partial class Form1 : Form
    {
        private readonly GestorRede _rede = new();

        public Form1()
        {
            InitializeComponent();
            ConfigurarControlosIniciais();
        }

        private void ConfigurarControlosIniciais()
        {
            if (cmbTipoEquipamento.Items.Count > 0)
                cmbTipoEquipamento.Items.Clear();
            cmbTipoEquipamento.Items.AddRange(["Sensor de Via", "Cancela Automática"]);
            cmbTipoEquipamento.SelectedIndex = 0;
            chkAtivo.Checked = true;
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            try
            {
                double temp = LerTemperatura();
                Equipamento novo = CriarEquipamentoAPartirDosCampos(temp);
                novo.Ativo = chkAtivo.Checked;

                if (_rede.RegistarEquipamento(novo))
                    Escrever($"Registado: {novo}");
                else
                    Escrever($"Já existe um equipamento com o código '{novo.Codigo}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro de validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            try
            {
                // Usa o indexer sobrecarregado por string
                Equipamento? encontrado = _rede[txtCodigo.Text];
                if (encontrado is null)
                {
                    Escrever($"Equipamento '{txtCodigo.Text.Trim().ToUpperInvariant()}' não encontrado.");
                    return;
                }

                Escrever($"Encontrado -> {encontrado.ResumoEstado()}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Pesquisa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAlternarAcao_Click(object sender, EventArgs e)
        {
            try
            {
                Equipamento? eq = _rede[txtCodigo.Text];
                if (eq is null)
                {
                    Escrever("Equipamento não encontrado para executar ação.");
                    return;
                }

                if (eq is SensorVia sensor)
                {
                    int passagens = int.TryParse(txtDetalhe.Text, out int n) && n > 0 ? n : 1;
                    sensor.RegistarPassagem(passagens);
                    Escrever($"Atualizado -> {sensor.ResumoEstado()}");
                }
                else if (eq is CancelaAutomatica cancela)
                {
                    cancela.AlternarEstado();
                    Escrever($"Atualizado -> {cancela.ResumoEstado()}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEnfileirar_Click(object sender, EventArgs e)
        {
            try
            {
                CodigoEquipamento codigo = new(txtCodigo.Text);
                _rede.EnfileirarInspecao(codigo);
                Escrever($"Adicionado à fila de inspeção: {codigo} (Total na fila: {_rede.TotalNaFila})");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Fila de Inspeção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnProximaFila_Click(object sender, EventArgs e)
        {
            string? aSeguir = _rede.VerProximaInspecao();
            if (aSeguir is null)
            {
                Escrever("A fila de inspeção está vazia.");
                return;
            }

            CodigoEquipamento? chamado = _rede.ChamarProximaInspecao();
            Escrever($"Próximo era '{aSeguir}' -> Em inspeção agora: {chamado}");
        }

        private void btnDiagnostico_Click(object sender, EventArgs e)
        {
            string tecnico = string.IsNullOrWhiteSpace(txtTecnico.Text) ? "Técnico de Turno" : txtTecnico.Text.Trim();

            Escrever("=== Diagnóstico e Manutenção ===");
            foreach (DictionaryEntry entrada in _rede)
            {
                if (entrada.Value is Equipamento eq)
                {
                    Escrever(eq.Diagnosticar());

                    IManutencaoAgendavel? agendavel = eq as IManutencaoAgendavel;
                    if (agendavel is not null && agendavel.RequerIntervencao)
                    {
                        Escrever("  -> " + agendavel.AgendarManutencao(tecnico));
                    }
                }
            }
        }

        private void btnAlertas_Click(object sender, EventArgs e)
        {
            Escrever("=== Equipamentos com Alerta (Iterador yield) ===");
            foreach (object item in _rede.EquipamentosComAlerta())
            {
                if (item is Equipamento eq)
                    Escrever(eq.ToString());
            }
        }

        private void btnGerarRelatorios_Click(object sender, EventArgs e)
        {
            int adicionados = _rede.GerarRelatorios();
            Escrever($"=== Relatórios ({adicionados} novos; total: {_rede.TotalRelatorios}) ===");
            foreach (object linha in _rede.ListarRelatorios())
            {
                Escrever(linha.ToString() ?? string.Empty);
            }
        }

        private void btnListarTodos_Click(object sender, EventArgs e)
        {
            Escrever($"=== Todos os Equipamentos ({_rede.TotalEquipamentos}) ===");
            foreach (DictionaryEntry entrada in _rede)
            {
                if (entrada.Value is Equipamento eq)
                    Escrever(eq.ToString());
            }
        }

        private void btnLimparResultados_Click(object sender, EventArgs e) => rtbResultados.Clear();

        private void btnLimparCampos_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtTemperatura.Clear();
            txtDetalhe.Clear();
            chkAtivo.Checked = true;
            txtCodigo.Focus();
        }

        private double LerTemperatura()
        {
            if (!double.TryParse(txtTemperatura.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double temp))
                throw new FormatException("Introduza uma temperatura numérica válida.");

            return temp;
        }

        private Equipamento CriarEquipamentoAPartirDosCampos(double temperatura)
        {
            if (cmbTipoEquipamento.SelectedIndex == 1)
            {
                bool aberta = string.Equals(txtDetalhe.Text.Trim(), "ABERTA", StringComparison.OrdinalIgnoreCase);
                return new CancelaAutomatica(txtCodigo.Text, temperatura, aberta);
            }

            int contagem = int.TryParse(txtDetalhe.Text, out int c) && c >= 0 ? c : 0;
            return new SensorVia(txtCodigo.Text, temperatura, contagem);
        }

        private void Escrever(string mensagem) => rtbResultados.AppendText(mensagem + Environment.NewLine);
    }
}
