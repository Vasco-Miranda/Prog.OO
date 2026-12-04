using EduLib;

namespace EduApp
{
    public partial class FormUCs : Form
    {
        private readonly GestorUCs _gestor;

        // O form recebe o gestor já criado (ver Program.cs) 
        public FormUCs(GestorUCs gestor)
        {
            InitializeComponent();
            _gestor = gestor;
        }

        private void FormUCs_Load(object sender, EventArgs e) => Executar(AtualizarLista);

        private void AtualizarLista()
        {
            dgvUCs.DataSource = _gestor.Listar();
            dgvUCs.Columns["Inscricoes"]?.Visible = false;     // propriedade de navegação 
            dgvUCs.Columns["Nome"]?.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            LimparCampos();
        }

        private UCs? UCSelecionada() =>
            dgvUCs.SelectedRows.Count > 0 ? dgvUCs.SelectedRows[0].DataBoundItem as UCs : null;

        private void dgvUCs_SelectionChanged(object sender, EventArgs e)
        {
            if (UCSelecionada() is UCs uc)
            {
                tbIDUC.Text = uc.IDUC.ToString();
                tbAbreviatura.Text = uc.Abreviatura;
                tbNome.Text = uc.Nome;
                nudCreditos.Value = uc.Creditos;
                tbIDUC.ReadOnly = true;        // a chave primária não se altera 
            }
        }

        private UCs LerUC()
        {
            if (!int.TryParse(tbIDUC.Text, out int id))
                throw new RegraNegocioException("O ID da UC tem de ser um número inteiro.");

            return new UCs
            {
                IDUC = id,
                Abreviatura = tbAbreviatura.Text.Trim(),
                Nome = tbNome.Text.Trim(),
                Creditos = (int)nudCreditos.Value
            };
        }

        private void LimparCampos()
        {
            dgvUCs.ClearSelection();
            tbIDUC.Clear();
            tbAbreviatura.Clear();
            tbNome.Clear();
            nudCreditos.Value = 6;
            tbIDUC.ReadOnly = false;           // nova UC: o ID volta a ser editável 
        }

        private void btInserirUC_Click(object sender, EventArgs e) => Executar(() =>
        {
            UCs uc = LerUC();
            _gestor.Inserir(uc);
            Concluir($"UC {uc.Abreviatura} inserida.");
        });

        private void btAlterarUC_Click(object sender, EventArgs e) => Executar(() =>
        {
            UCs uc = LerUC();
            _gestor.Alterar(uc);
            Concluir($"UC {uc.Abreviatura} alterada.");
        });

        private void btApagarUC_Click(object sender, EventArgs e) => Executar(() =>
        {
            UCs uc = UCSelecionada()
                ?? throw new RegraNegocioException("Selecione na grelha a UC a apagar.");

            DialogResult resposta = MessageBox.Show($"Apagar a UC {uc}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (resposta != DialogResult.Yes) return;

            _gestor.Apagar(uc.IDUC);
            Concluir($"UC {uc.Abreviatura} apagada.");
        });

        private void btLimpar_Click(object sender, EventArgs e) => LimparCampos();

        private void Concluir(string mensagem)
        {
            AtualizarLista();
            lbMensagem.Text = mensagem;
        }

        // Executa uma ação e mostra os erros sem deixar a aplicação terminar 
        private void Executar(Action acao)
        {
            lbMensagem.Text = "";
            try
            {
                acao();
            }
            catch (RegraNegocioException ex)       // situação que o utilizador pode corrigir 
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)                   // erro inesperado (BD inacessível, ...) 
            {
                MessageBox.Show(ex.GetBaseException().Message, "Erro", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }
    }
}
