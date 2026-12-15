namespace AgendaTelefonicaFormsApp
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            addBut = new Button();
            numeroTB = new RichTextBox();
            label2 = new Label();
            nomeTB = new RichTextBox();
            label1 = new Label();
            searchNomeBut = new Button();
            searchNumeroBut = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(addBut);
            groupBox1.Controls.Add(numeroTB);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(nomeTB);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(29, 32);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(710, 211);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Agenda Telefónica";
            // 
            // addBut
            // 
            addBut.Location = new Point(563, 136);
            addBut.Margin = new Padding(3, 4, 3, 4);
            addBut.Name = "addBut";
            addBut.Size = new Size(95, 41);
            addBut.TabIndex = 4;
            addBut.Text = "Adicionar";
            addBut.UseVisualStyleBackColor = true;
            addBut.Click += addBut_Click;
            // 
            // numeroTB
            // 
            numeroTB.Location = new Point(433, 57);
            numeroTB.Margin = new Padding(3, 4, 3, 4);
            numeroTB.Name = "numeroTB";
            numeroTB.Size = new Size(225, 41);
            numeroTB.TabIndex = 3;
            numeroTB.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(363, 61);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 2;
            label2.Text = "Telefone:";
            // 
            // nomeTB
            // 
            nomeTB.Location = new Point(89, 57);
            nomeTB.Margin = new Padding(3, 4, 3, 4);
            nomeTB.Name = "nomeTB";
            nomeTB.Size = new Size(225, 41);
            nomeTB.TabIndex = 1;
            nomeTB.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 61);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // searchNomeBut
            // 
            searchNomeBut.Location = new Point(143, 275);
            searchNomeBut.Margin = new Padding(3, 4, 3, 4);
            searchNomeBut.Name = "searchNomeBut";
            searchNomeBut.Size = new Size(136, 63);
            searchNomeBut.TabIndex = 1;
            searchNomeBut.Text = "Pesquisar por Nome";
            searchNomeBut.UseVisualStyleBackColor = true;
            searchNomeBut.Click += searchNomeBut_Click;
            // 
            // searchNumeroBut
            // 
            searchNumeroBut.Location = new Point(513, 275);
            searchNumeroBut.Margin = new Padding(3, 4, 3, 4);
            searchNumeroBut.Name = "searchNumeroBut";
            searchNumeroBut.Size = new Size(136, 63);
            searchNumeroBut.TabIndex = 2;
            searchNumeroBut.Text = "Pesquisar por Telefone";
            searchNumeroBut.UseVisualStyleBackColor = true;
            searchNumeroBut.Click += searchNumeroBut_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(789, 416);
            Controls.Add(searchNumeroBut);
            Controls.Add(searchNomeBut);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private RichTextBox numeroTB;
        private Label label2;
        private RichTextBox nomeTB;
        private Label label1;
        private Button addBut;
        private Button searchNomeBut;
        private Button searchNumeroBut;
    }
}
