namespace RedeTransportesFormsApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private GroupBox gbEquipamento;
        private Label lblTipo;
        private ComboBox cmbTipoEquipamento;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblTemperatura;
        private TextBox txtTemperatura;
        private Label lblDetalhe;
        private TextBox txtDetalhe;
        private CheckBox chkAtivo;
        private Button btnRegistar;
        private Button btnPesquisar;
        private Button btnAlternarAcao;
        private Button btnLimparCampos;

        private GroupBox gbOperacoes;
        private Label lblTecnico;
        private TextBox txtTecnico;
        private Button btnEnfileirar;
        private Button btnProximaFila;
        private Button btnDiagnostico;
        private Button btnAlertas;
        private Button btnGerarRelatorios;

        private GroupBox gbResultados;
        private RichTextBox rtbResultados;
        private Button btnListarTodos;
        private Button btnLimparResultados;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        public void InitializeComponent()
        {
            gbEquipamento = new GroupBox();
            lblTipo = new Label();
            cmbTipoEquipamento = new ComboBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblTemperatura = new Label();
            txtTemperatura = new TextBox();
            lblDetalhe = new Label();
            txtDetalhe = new TextBox();
            chkAtivo = new CheckBox();
            btnRegistar = new Button();
            btnPesquisar = new Button();
            btnAlternarAcao = new Button();
            btnLimparCampos = new Button();
            gbOperacoes = new GroupBox();
            lblTecnico = new Label();
            txtTecnico = new TextBox();
            btnEnfileirar = new Button();
            btnProximaFila = new Button();
            btnDiagnostico = new Button();
            btnAlertas = new Button();
            btnGerarRelatorios = new Button();
            gbResultados = new GroupBox();
            rtbResultados = new RichTextBox();
            btnListarTodos = new Button();
            btnLimparResultados = new Button();
            gbEquipamento.SuspendLayout();
            gbOperacoes.SuspendLayout();
            gbResultados.SuspendLayout();
            SuspendLayout();
            // 
            // gbEquipamento
            // 
            gbEquipamento.Controls.Add(lblTipo);
            gbEquipamento.Controls.Add(cmbTipoEquipamento);
            gbEquipamento.Controls.Add(lblCodigo);
            gbEquipamento.Controls.Add(txtCodigo);
            gbEquipamento.Controls.Add(lblTemperatura);
            gbEquipamento.Controls.Add(txtTemperatura);
            gbEquipamento.Controls.Add(lblDetalhe);
            gbEquipamento.Controls.Add(txtDetalhe);
            gbEquipamento.Controls.Add(chkAtivo);
            gbEquipamento.Controls.Add(btnRegistar);
            gbEquipamento.Controls.Add(btnPesquisar);
            gbEquipamento.Controls.Add(btnAlternarAcao);
            gbEquipamento.Controls.Add(btnLimparCampos);
            gbEquipamento.Location = new Point(18, 16);
            gbEquipamento.Margin = new Padding(3, 4, 3, 4);
            gbEquipamento.Name = "gbEquipamento";
            gbEquipamento.Padding = new Padding(3, 4, 3, 4);
            gbEquipamento.Size = new Size(937, 187);
            gbEquipamento.TabIndex = 0;
            gbEquipamento.TabStop = false;
            gbEquipamento.Text = "Equipamento";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(21, 37);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(42, 20);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo:";
            // 
            // cmbTipoEquipamento
            // 
            cmbTipoEquipamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoEquipamento.FormattingEnabled = true;
            cmbTipoEquipamento.Location = new Point(66, 33);
            cmbTipoEquipamento.Margin = new Padding(3, 4, 3, 4);
            cmbTipoEquipamento.Name = "cmbTipoEquipamento";
            cmbTipoEquipamento.Size = new Size(188, 28);
            cmbTipoEquipamento.TabIndex = 0;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(277, 37);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(61, 20);
            lblCodigo.TabIndex = 1;
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(339, 33);
            txtCodigo.Margin = new Padding(3, 4, 3, 4);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(148, 27);
            txtCodigo.TabIndex = 1;
            // 
            // lblTemperatura
            // 
            lblTemperatura.AutoSize = true;
            lblTemperatura.Location = new Point(509, 37);
            lblTemperatura.Name = "lblTemperatura";
            lblTemperatura.Size = new Size(125, 20);
            lblTemperatura.TabIndex = 2;
            lblTemperatura.Text = "Temperatura (ºC):";
            // 
            // txtTemperatura
            // 
            txtTemperatura.Location = new Point(637, 33);
            txtTemperatura.Margin = new Padding(3, 4, 3, 4);
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.Size = new Size(97, 27);
            txtTemperatura.TabIndex = 2;
            // 
            // lblDetalhe
            // 
            lblDetalhe.AutoSize = true;
            lblDetalhe.Location = new Point(21, 84);
            lblDetalhe.Name = "lblDetalhe";
            lblDetalhe.Size = new Size(147, 20);
            lblDetalhe.TabIndex = 3;
            lblDetalhe.Text = "Contagem / Detalhe:";
            // 
            // txtDetalhe
            // 
            txtDetalhe.Location = new Point(170, 80);
            txtDetalhe.Margin = new Padding(3, 4, 3, 4);
            txtDetalhe.Name = "txtDetalhe";
            txtDetalhe.Size = new Size(205, 27);
            txtDetalhe.TabIndex = 4;
            // 
            // chkAtivo
            // 
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            chkAtivo.CheckState = CheckState.Checked;
            chkAtivo.Location = new Point(757, 36);
            chkAtivo.Margin = new Padding(3, 4, 3, 4);
            chkAtivo.Name = "chkAtivo";
            chkAtivo.Size = new Size(66, 24);
            chkAtivo.TabIndex = 3;
            chkAtivo.Text = "Ativo";
            chkAtivo.UseVisualStyleBackColor = true;
            // 
            // btnRegistar
            // 
            btnRegistar.Location = new Point(21, 128);
            btnRegistar.Margin = new Padding(3, 4, 3, 4);
            btnRegistar.Name = "btnRegistar";
            btnRegistar.Size = new Size(177, 40);
            btnRegistar.TabIndex = 5;
            btnRegistar.Text = "Registar Equipamento";
            btnRegistar.UseVisualStyleBackColor = true;
            btnRegistar.Click += btnRegistar_Click;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Location = new Point(209, 128);
            btnPesquisar.Margin = new Padding(3, 4, 3, 4);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(177, 40);
            btnPesquisar.TabIndex = 6;
            btnPesquisar.Text = "Pesquisar (Indexer)";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // btnAlternarAcao
            // 
            btnAlternarAcao.Location = new Point(398, 128);
            btnAlternarAcao.Margin = new Padding(3, 4, 3, 4);
            btnAlternarAcao.Name = "btnAlternarAcao";
            btnAlternarAcao.Size = new Size(223, 40);
            btnAlternarAcao.TabIndex = 7;
            btnAlternarAcao.Text = "Registar Passagem / Alternar";
            btnAlternarAcao.UseVisualStyleBackColor = true;
            btnAlternarAcao.Click += btnAlternarAcao_Click;
            // 
            // btnLimparCampos
            // 
            btnLimparCampos.Location = new Point(632, 128);
            btnLimparCampos.Margin = new Padding(3, 4, 3, 4);
            btnLimparCampos.Name = "btnLimparCampos";
            btnLimparCampos.Size = new Size(154, 40);
            btnLimparCampos.TabIndex = 8;
            btnLimparCampos.Text = "Limpar Campos";
            btnLimparCampos.UseVisualStyleBackColor = true;
            btnLimparCampos.Click += btnLimparCampos_Click;
            // 
            // gbOperacoes
            // 
            gbOperacoes.Controls.Add(lblTecnico);
            gbOperacoes.Controls.Add(txtTecnico);
            gbOperacoes.Controls.Add(btnEnfileirar);
            gbOperacoes.Controls.Add(btnProximaFila);
            gbOperacoes.Controls.Add(btnDiagnostico);
            gbOperacoes.Controls.Add(btnAlertas);
            gbOperacoes.Controls.Add(btnGerarRelatorios);
            gbOperacoes.Location = new Point(18, 213);
            gbOperacoes.Margin = new Padding(3, 4, 3, 4);
            gbOperacoes.Name = "gbOperacoes";
            gbOperacoes.Padding = new Padding(3, 4, 3, 4);
            gbOperacoes.Size = new Size(937, 136);
            gbOperacoes.TabIndex = 1;
            gbOperacoes.TabStop = false;
            gbOperacoes.Text = "Operações de Rede, Fila, e Relatórios";
            // 
            // lblTecnico
            // 
            lblTecnico.AutoSize = true;
            lblTecnico.Location = new Point(21, 37);
            lblTecnico.Name = "lblTecnico";
            lblTecnico.Size = new Size(62, 20);
            lblTecnico.TabIndex = 0;
            lblTecnico.Text = "Técnico:";
            // 
            // txtTecnico
            // 
            txtTecnico.Location = new Point(87, 33);
            txtTecnico.Margin = new Padding(3, 4, 3, 4);
            txtTecnico.Name = "txtTecnico";
            txtTecnico.Size = new Size(188, 27);
            txtTecnico.TabIndex = 0;
            // 
            // btnEnfileirar
            // 
            btnEnfileirar.Location = new Point(291, 29);
            btnEnfileirar.Margin = new Padding(3, 4, 3, 4);
            btnEnfileirar.Name = "btnEnfileirar";
            btnEnfileirar.Size = new Size(160, 37);
            btnEnfileirar.TabIndex = 1;
            btnEnfileirar.Text = "Enfileirar Inspeção";
            btnEnfileirar.UseVisualStyleBackColor = true;
            btnEnfileirar.Click += btnEnfileirar_Click;
            // 
            // btnProximaFila
            // 
            btnProximaFila.Location = new Point(461, 29);
            btnProximaFila.Margin = new Padding(3, 4, 3, 4);
            btnProximaFila.Name = "btnProximaFila";
            btnProximaFila.Size = new Size(177, 37);
            btnProximaFila.TabIndex = 2;
            btnProximaFila.Text = "Ver / Chamar Próxima";
            btnProximaFila.UseVisualStyleBackColor = true;
            btnProximaFila.Click += btnProximaFila_Click;
            // 
            // btnDiagnostico
            // 
            btnDiagnostico.Location = new Point(647, 29);
            btnDiagnostico.Margin = new Padding(3, 4, 3, 4);
            btnDiagnostico.Name = "btnDiagnostico";
            btnDiagnostico.Size = new Size(183, 37);
            btnDiagnostico.TabIndex = 3;
            btnDiagnostico.Text = "Diagnosticar e Agendar";
            btnDiagnostico.UseVisualStyleBackColor = true;
            btnDiagnostico.Click += btnDiagnostico_Click;
            // 
            // btnAlertas
            // 
            btnAlertas.Location = new Point(21, 80);
            btnAlertas.Margin = new Padding(3, 4, 3, 4);
            btnAlertas.Name = "btnAlertas";
            btnAlertas.Size = new Size(166, 37);
            btnAlertas.TabIndex = 4;
            btnAlertas.Text = "Alertas (yield)";
            btnAlertas.UseVisualStyleBackColor = true;
            btnAlertas.Click += btnAlertas_Click;
            // 
            // btnGerarRelatorios
            // 
            btnGerarRelatorios.Location = new Point(195, 80);
            btnGerarRelatorios.Margin = new Padding(3, 4, 3, 4);
            btnGerarRelatorios.Name = "btnGerarRelatorios";
            btnGerarRelatorios.Size = new Size(166, 37);
            btnGerarRelatorios.TabIndex = 5;
            btnGerarRelatorios.Text = "Gerar Relatórios";
            btnGerarRelatorios.UseVisualStyleBackColor = true;
            btnGerarRelatorios.Click += btnGerarRelatorios_Click;
            // 
            // gbResultados
            // 
            gbResultados.Controls.Add(rtbResultados);
            gbResultados.Controls.Add(btnListarTodos);
            gbResultados.Controls.Add(btnLimparResultados);
            gbResultados.Location = new Point(18, 360);
            gbResultados.Margin = new Padding(3, 4, 3, 4);
            gbResultados.Name = "gbResultados";
            gbResultados.Padding = new Padding(3, 4, 3, 4);
            gbResultados.Size = new Size(937, 440);
            gbResultados.TabIndex = 2;
            gbResultados.TabStop = false;
            gbResultados.Text = "Resultados";
            // 
            // rtbResultados
            // 
            rtbResultados.Location = new Point(21, 32);
            rtbResultados.Margin = new Padding(3, 4, 3, 4);
            rtbResultados.Name = "rtbResultados";
            rtbResultados.ReadOnly = true;
            rtbResultados.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbResultados.Size = new Size(748, 385);
            rtbResultados.TabIndex = 0;
            rtbResultados.Text = "";
            // 
            // btnListarTodos
            // 
            btnListarTodos.Location = new Point(783, 32);
            btnListarTodos.Margin = new Padding(3, 4, 3, 4);
            btnListarTodos.Name = "btnListarTodos";
            btnListarTodos.Size = new Size(137, 45);
            btnListarTodos.TabIndex = 1;
            btnListarTodos.Text = "Listar Todos";
            btnListarTodos.UseVisualStyleBackColor = true;
            btnListarTodos.Click += btnListarTodos_Click;
            // 
            // btnLimparResultados
            // 
            btnLimparResultados.Location = new Point(783, 88);
            btnLimparResultados.Margin = new Padding(3, 4, 3, 4);
            btnLimparResultados.Name = "btnLimparResultados";
            btnLimparResultados.Size = new Size(137, 64);
            btnLimparResultados.TabIndex = 2;
            btnLimparResultados.Text = "Limpar Resultados";
            btnLimparResultados.UseVisualStyleBackColor = true;
            btnLimparResultados.Click += btnLimparResultados_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 821);
            Controls.Add(gbResultados);
            Controls.Add(gbOperacoes);
            Controls.Add(gbEquipamento);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Rede de Transporte e Intervenções";
            gbEquipamento.ResumeLayout(false);
            gbEquipamento.PerformLayout();
            gbOperacoes.ResumeLayout(false);
            gbOperacoes.PerformLayout();
            gbResultados.ResumeLayout(false);
            ResumeLayout(false);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>


        #endregion
    }
}
