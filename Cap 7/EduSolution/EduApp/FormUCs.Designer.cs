namespace EduApp
{
    partial class FormUCs
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvUCs = new DataGridView();
            grpDadosUC = new GroupBox();
            nudCreditos = new NumericUpDown();
            tbNome = new TextBox();
            tbAbreviatura = new TextBox();
            tbIDUC = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lbMensagem = new Label();
            btInserirUC = new Button();
            btApagarUC = new Button();
            btAlterarUC = new Button();
            btLimparUC = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUCs).BeginInit();
            grpDadosUC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCreditos).BeginInit();
            SuspendLayout();
            // 
            // dgvUCs
            // 
            dgvUCs.AllowUserToAddRows = false;
            dgvUCs.AllowUserToDeleteRows = false;
            dgvUCs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUCs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUCs.Location = new Point(12, 12);
            dgvUCs.MultiSelect = false;
            dgvUCs.Name = "dgvUCs";
            dgvUCs.ReadOnly = true;
            dgvUCs.RowHeadersVisible = false;
            dgvUCs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUCs.Size = new Size(729, 282);
            dgvUCs.TabIndex = 0;
            dgvUCs.SelectionChanged += dgvUCs_SelectionChanged;
            // 
            // grpDadosUC
            // 
            grpDadosUC.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            grpDadosUC.Controls.Add(nudCreditos);
            grpDadosUC.Controls.Add(tbNome);
            grpDadosUC.Controls.Add(tbAbreviatura);
            grpDadosUC.Controls.Add(tbIDUC);
            grpDadosUC.Controls.Add(label4);
            grpDadosUC.Controls.Add(label3);
            grpDadosUC.Controls.Add(label2);
            grpDadosUC.Controls.Add(label1);
            grpDadosUC.Location = new Point(12, 320);
            grpDadosUC.Name = "grpDadosUC";
            grpDadosUC.Size = new Size(478, 233);
            grpDadosUC.TabIndex = 1;
            grpDadosUC.TabStop = false;
            grpDadosUC.Text = "Dados da UC";
            // 
            // nudCreditos
            // 
            nudCreditos.Font = new Font("Segoe UI", 12F);
            nudCreditos.Location = new Point(136, 178);
            nudCreditos.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudCreditos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCreditos.Name = "nudCreditos";
            nudCreditos.Size = new Size(85, 29);
            nudCreditos.TabIndex = 7;
            nudCreditos.Value = new decimal(new int[] { 6, 0, 0, 0 });
            // 
            // tbNome
            // 
            tbNome.Font = new Font("Segoe UI", 12F);
            tbNome.Location = new Point(136, 127);
            tbNome.MaxLength = 150;
            tbNome.Name = "tbNome";
            tbNome.Size = new Size(319, 29);
            tbNome.TabIndex = 6;
            // 
            // tbAbreviatura
            // 
            tbAbreviatura.Font = new Font("Segoe UI", 12F);
            tbAbreviatura.Location = new Point(136, 77);
            tbAbreviatura.MaxLength = 6;
            tbAbreviatura.Name = "tbAbreviatura";
            tbAbreviatura.Size = new Size(118, 29);
            tbAbreviatura.TabIndex = 5;
            // 
            // tbIDUC
            // 
            tbIDUC.Font = new Font("Segoe UI", 12F);
            tbIDUC.Location = new Point(136, 27);
            tbIDUC.Name = "tbIDUC";
            tbIDUC.Size = new Size(118, 29);
            tbIDUC.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(17, 180);
            label4.Name = "label4";
            label4.Size = new Size(71, 21);
            label4.TabIndex = 3;
            label4.Text = "Créditos:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(17, 130);
            label3.Name = "label3";
            label3.Size = new Size(56, 21);
            label3.TabIndex = 2;
            label3.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(17, 80);
            label2.Name = "label2";
            label2.Size = new Size(94, 21);
            label2.TabIndex = 1;
            label2.Text = "Abreviatura:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(17, 30);
            label1.Name = "label1";
            label1.Size = new Size(28, 21);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // lbMensagem
            // 
            lbMensagem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbMensagem.AutoSize = true;
            lbMensagem.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMensagem.Location = new Point(14, 567);
            lbMensagem.Name = "lbMensagem";
            lbMensagem.Size = new Size(0, 21);
            lbMensagem.TabIndex = 2;
            // 
            // btInserirUC
            // 
            btInserirUC.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btInserirUC.BackColor = Color.LightGreen;
            btInserirUC.Font = new Font("Segoe UI", 12F);
            btInserirUC.Location = new Point(518, 400);
            btInserirUC.Name = "btInserirUC";
            btInserirUC.Size = new Size(103, 47);
            btInserirUC.TabIndex = 3;
            btInserirUC.Text = "Inserir";
            btInserirUC.UseVisualStyleBackColor = false;
            btInserirUC.Click += btInserirUC_Click;
            // 
            // btApagarUC
            // 
            btApagarUC.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btApagarUC.BackColor = Color.Tomato;
            btApagarUC.Font = new Font("Segoe UI", 12F);
            btApagarUC.Location = new Point(518, 453);
            btApagarUC.Name = "btApagarUC";
            btApagarUC.Size = new Size(103, 47);
            btApagarUC.TabIndex = 4;
            btApagarUC.Text = "Apagar";
            btApagarUC.UseVisualStyleBackColor = false;
            btApagarUC.Click += btApagarUC_Click;
            // 
            // btAlterarUC
            // 
            btAlterarUC.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btAlterarUC.BackColor = Color.MediumTurquoise;
            btAlterarUC.Font = new Font("Segoe UI", 12F);
            btAlterarUC.Location = new Point(627, 400);
            btAlterarUC.Name = "btAlterarUC";
            btAlterarUC.Size = new Size(103, 47);
            btAlterarUC.TabIndex = 5;
            btAlterarUC.Text = "Alterar";
            btAlterarUC.UseVisualStyleBackColor = false;
            btAlterarUC.Click += btAlterarUC_Click;
            // 
            // btLimparUC
            // 
            btLimparUC.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btLimparUC.BackColor = Color.Gainsboro;
            btLimparUC.Font = new Font("Segoe UI", 12F);
            btLimparUC.Location = new Point(627, 453);
            btLimparUC.Name = "btLimparUC";
            btLimparUC.Size = new Size(103, 47);
            btLimparUC.TabIndex = 6;
            btLimparUC.Text = "Limpar";
            btLimparUC.UseVisualStyleBackColor = false;
            btLimparUC.Click += btLimpar_Click;
            // 
            // FormUCs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 601);
            Controls.Add(btLimparUC);
            Controls.Add(btAlterarUC);
            Controls.Add(btApagarUC);
            Controls.Add(btInserirUC);
            Controls.Add(lbMensagem);
            Controls.Add(grpDadosUC);
            Controls.Add(dgvUCs);
            Name = "FormUCs";
            Text = "Form1";
            Load += FormUCs_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUCs).EndInit();
            grpDadosUC.ResumeLayout(false);
            grpDadosUC.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCreditos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvUCs;
        private GroupBox grpDadosUC;
        private Label lbMensagem;
        private TextBox tbNome;
        private TextBox tbAbreviatura;
        private TextBox tbIDUC;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown nudCreditos;
        private Button btInserirUC;
        private Button btApagarUC;
        private Button btAlterarUC;
        private Button btLimparUC;
    }
}
