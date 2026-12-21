namespace RepoGenFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private GroupBox gbEncomenda;
        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblCliente;
        private TextBox txtCliente;
        private Label lblValor;
        private TextBox txtValor;
        private Button btnRegistar;
        private Button btnPesquisar;

        private GroupBox gbOperacoes;
        private Button btnVerProxima;
        private Button btnExpedir;

        private GroupBox gbResultados;
        private RichTextBox rtbResultados;
        private Button btnListarTodas;
        private Button btnLimparResultados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            gbEncomenda = new GroupBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblCliente = new Label();
            txtCliente = new TextBox();
            lblValor = new Label();
            txtValor = new TextBox();
            btnRegistar = new Button();
            btnPesquisar = new Button();
            gbOperacoes = new GroupBox();
            btnVerProxima = new Button();
            btnExpedir = new Button();
            gbResultados = new GroupBox();
            rtbResultados = new RichTextBox();
            btnListarTodas = new Button();
            btnLimparResultados = new Button();
            gbEncomenda.SuspendLayout();
            gbOperacoes.SuspendLayout();
            gbResultados.SuspendLayout();
            SuspendLayout();
            // 
            // gbEncomenda
            // 
            gbEncomenda.Controls.Add(lblCodigo);
            gbEncomenda.Controls.Add(txtCodigo);
            gbEncomenda.Controls.Add(lblCliente);
            gbEncomenda.Controls.Add(txtCliente);
            gbEncomenda.Controls.Add(lblValor);
            gbEncomenda.Controls.Add(txtValor);
            gbEncomenda.Controls.Add(btnRegistar);
            gbEncomenda.Controls.Add(btnPesquisar);
            gbEncomenda.Location = new Point(16, 12);
            gbEncomenda.Name = "gbEncomenda";
            gbEncomenda.Size = new Size(800, 112);
            gbEncomenda.TabIndex = 0;
            gbEncomenda.TabStop = false;
            gbEncomenda.Text = "Encomenda";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(18, 30);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(49, 15);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(73, 27);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 23);
            txtCodigo.TabIndex = 0;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(216, 30);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(47, 15);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente:";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(273, 27);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(255, 23);
            txtCliente.TabIndex = 1;
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(546, 30);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(36, 15);
            lblValor.TabIndex = 2;
            lblValor.Text = "Valor:";
            // 
            // txtValor
            // 
            txtValor.Location = new Point(590, 27);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(110, 23);
            txtValor.TabIndex = 2;
            // 
            // btnRegistar
            // 
            btnRegistar.Location = new Point(18, 66);
            btnRegistar.Name = "btnRegistar";
            btnRegistar.Size = new Size(180, 32);
            btnRegistar.TabIndex = 3;
            btnRegistar.Text = "Registar Encomenda";
            btnRegistar.UseVisualStyleBackColor = true;
            btnRegistar.Click += btnRegistar_Click;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Location = new Point(210, 66);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(220, 32);
            btnPesquisar.TabIndex = 4;
            btnPesquisar.Text = "Pesquisar Encomenda";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // gbOperacoes
            // 
            gbOperacoes.Controls.Add(btnVerProxima);
            gbOperacoes.Controls.Add(btnExpedir);
            gbOperacoes.Location = new Point(16, 134);
            gbOperacoes.Name = "gbOperacoes";
            gbOperacoes.Size = new Size(800, 74);
            gbOperacoes.TabIndex = 1;
            gbOperacoes.TabStop = false;
            gbOperacoes.Text = "Fila de Expedição ";
            // 
            // btnVerProxima
            // 
            btnVerProxima.Location = new Point(18, 28);
            btnVerProxima.Name = "btnVerProxima";
            btnVerProxima.Size = new Size(195, 32);
            btnVerProxima.TabIndex = 0;
            btnVerProxima.Text = "Ver Próxima Encomenda";
            btnVerProxima.UseVisualStyleBackColor = true;
            btnVerProxima.Click += btnVerProxima_Click;
            // 
            // btnExpedir
            // 
            btnExpedir.Location = new Point(225, 28);
            btnExpedir.Name = "btnExpedir";
            btnExpedir.Size = new Size(205, 32);
            btnExpedir.TabIndex = 1;
            btnExpedir.Text = "Expedir Próxima Encomenda";
            btnExpedir.UseVisualStyleBackColor = true;
            btnExpedir.Click += btnExpedir_Click;
            // 
            // gbResultados
            // 
            gbResultados.Controls.Add(rtbResultados);
            gbResultados.Controls.Add(btnListarTodas);
            gbResultados.Controls.Add(btnLimparResultados);
            gbResultados.Location = new Point(16, 218);
            gbResultados.Name = "gbResultados";
            gbResultados.Size = new Size(800, 320);
            gbResultados.TabIndex = 2;
            gbResultados.TabStop = false;
            gbResultados.Text = "Resultados";
            // 
            // rtbResultados
            // 
            rtbResultados.Location = new Point(18, 26);
            rtbResultados.Name = "rtbResultados";
            rtbResultados.ReadOnly = true;
            rtbResultados.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbResultados.Size = new Size(635, 278);
            rtbResultados.TabIndex = 0;
            rtbResultados.Text = "";
            // 
            // btnListarTodas
            // 
            btnListarTodas.Location = new Point(665, 26);
            btnListarTodas.Name = "btnListarTodas";
            btnListarTodas.Size = new Size(120, 36);
            btnListarTodas.TabIndex = 1;
            btnListarTodas.Text = "Listar Todas";
            btnListarTodas.UseVisualStyleBackColor = true;
            btnListarTodas.Click += btnListarTodas_Click;
            // 
            // btnLimparResultados
            // 
            btnLimparResultados.Location = new Point(665, 70);
            btnLimparResultados.Name = "btnLimparResultados";
            btnLimparResultados.Size = new Size(120, 36);
            btnLimparResultados.TabIndex = 2;
            btnLimparResultados.Text = "Limpar Resultados";
            btnLimparResultados.UseVisualStyleBackColor = true;
            btnLimparResultados.Click += btnLimparResultados_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 554);
            Controls.Add(gbResultados);
            Controls.Add(gbOperacoes);
            Controls.Add(gbEncomenda);
            Name = "Form1";
            Text = "Gestão de Encomendas — Genéricos";
            gbEncomenda.ResumeLayout(false);
            gbEncomenda.PerformLayout();
            gbOperacoes.ResumeLayout(false);
            gbResultados.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
