namespace CadastroUsuarios
{
    partial class frm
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
            txtRM = new TextBox();
            lblRM = new Label();
            lblCPF = new Label();
            lblNome = new Label();
            txtNome = new TextBox();
            mskCPF = new MaskedTextBox();
            dateTimePicker1 = new DateTimePicker();
            cmbSx = new ComboBox();
            lblDN = new Label();
            lblSx = new Label();
            cmbNT = new ComboBox();
            lblNT = new Label();
            btnEx = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            btnLp = new Button();
            btnFC = new Button();
            btnIS = new Button();
            btnBN = new Button();
            btnCalc = new Button();
            btnGC = new Button();
            btnPC = new Button();
            btnGT = new Button();
            ListBox = new ListBox();
            SuspendLayout();
            // 
            // txtRM
            // 
            txtRM.Location = new Point(50, 55);
            txtRM.Margin = new Padding(4, 5, 4, 5);
            txtRM.Name = "txtRM";
            txtRM.Size = new Size(151, 31);
            txtRM.TabIndex = 0;
            // 
            // lblRM
            // 
            lblRM.AutoSize = true;
            lblRM.Location = new Point(50, 25);
            lblRM.Margin = new Padding(4, 0, 4, 0);
            lblRM.Name = "lblRM";
            lblRM.Size = new Size(39, 25);
            lblRM.TabIndex = 1;
            lblRM.Text = "RM";
            // 
            // lblCPF
            // 
            lblCPF.AutoSize = true;
            lblCPF.Location = new Point(229, 25);
            lblCPF.Margin = new Padding(4, 0, 4, 0);
            lblCPF.Name = "lblCPF";
            lblCPF.Size = new Size(42, 25);
            lblCPF.TabIndex = 3;
            lblCPF.Text = "CPF";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(415, 25);
            lblNome.Margin = new Padding(4, 0, 4, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(61, 25);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(415, 55);
            txtNome.Margin = new Padding(4, 5, 4, 5);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(475, 31);
            txtNome.TabIndex = 4;
            // 
            // mskCPF
            // 
            mskCPF.Location = new Point(229, 55);
            mskCPF.Margin = new Padding(4, 5, 4, 5);
            mskCPF.Mask = "###.###.###-##";
            mskCPF.Name = "mskCPF";
            mskCPF.Size = new Size(169, 31);
            mskCPF.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(50, 137);
            dateTimePicker1.Margin = new Padding(4, 5, 4, 5);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(333, 31);
            dateTimePicker1.TabIndex = 7;
            // 
            // cmbSx
            // 
            cmbSx.FormattingEnabled = true;
            cmbSx.Items.AddRange(new object[] { "Feminino", "Masculino" });
            cmbSx.Location = new Point(415, 135);
            cmbSx.Margin = new Padding(4, 5, 4, 5);
            cmbSx.Name = "cmbSx";
            cmbSx.Size = new Size(171, 33);
            cmbSx.TabIndex = 8;
            // 
            // lblDN
            // 
            lblDN.AutoSize = true;
            lblDN.Location = new Point(50, 107);
            lblDN.Name = "lblDN";
            lblDN.Size = new Size(173, 25);
            lblDN.TabIndex = 9;
            lblDN.Text = "Data de Nascimento";
            // 
            // lblSx
            // 
            lblSx.AutoSize = true;
            lblSx.Location = new Point(415, 107);
            lblSx.Name = "lblSx";
            lblSx.Size = new Size(50, 25);
            lblSx.TabIndex = 10;
            lblSx.Text = "Sexo";
            // 
            // cmbNT
            // 
            cmbNT.FormattingEnabled = true;
            cmbNT.Items.AddRange(new object[] { "Monte Alto", "Taquaritinga ", "Jaboticabal ", "Sorocaba", "Itaiaçu", "Santa Ernestina", "Cândido Rodrigues", "Ribeirão Preto" });
            cmbNT.Location = new Point(621, 135);
            cmbNT.Margin = new Padding(4, 5, 4, 5);
            cmbNT.Name = "cmbNT";
            cmbNT.Size = new Size(269, 33);
            cmbNT.TabIndex = 11;
            // 
            // lblNT
            // 
            lblNT.AutoSize = true;
            lblNT.Location = new Point(621, 107);
            lblNT.Name = "lblNT";
            lblNT.Size = new Size(113, 25);
            lblNT.TabIndex = 12;
            lblNT.Text = "Naturalidade";
            // 
            // btnEx
            // 
            btnEx.Location = new Point(50, 192);
            btnEx.Name = "btnEx";
            btnEx.Size = new Size(194, 81);
            btnEx.TabIndex = 13;
            btnEx.Text = "Exibir";
            btnEx.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(515, 358);
            button2.Name = "button2";
            button2.Size = new Size(0, 0);
            button2.TabIndex = 14;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(347, 238);
            button3.Name = "button3";
            button3.Size = new Size(0, 0);
            button3.TabIndex = 15;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(201, 358);
            button4.Name = "button4";
            button4.Size = new Size(0, 0);
            button4.TabIndex = 16;
            button4.UseVisualStyleBackColor = true;
            // 
            // btnLp
            // 
            btnLp.Location = new Point(250, 192);
            btnLp.Name = "btnLp";
            btnLp.Size = new Size(186, 81);
            btnLp.TabIndex = 17;
            btnLp.Text = "Limpar";
            btnLp.UseVisualStyleBackColor = true;
            // 
            // btnFC
            // 
            btnFC.Location = new Point(442, 192);
            btnFC.Name = "btnFC";
            btnFC.Size = new Size(189, 81);
            btnFC.TabIndex = 18;
            btnFC.Text = "Fechar";
            btnFC.UseVisualStyleBackColor = true;
            // 
            // btnIS
            // 
            btnIS.Location = new Point(442, 340);
            btnIS.Name = "btnIS";
            btnIS.Size = new Size(189, 65);
            btnIS.TabIndex = 19;
            btnIS.Text = "Informações do Sistema";
            btnIS.UseVisualStyleBackColor = true;
            // 
            // btnBN
            // 
            btnBN.Location = new Point(250, 340);
            btnBN.Name = "btnBN";
            btnBN.Size = new Size(186, 65);
            btnBN.TabIndex = 20;
            btnBN.Text = "Bloco de Notas";
            btnBN.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(50, 340);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(189, 65);
            btnCalc.TabIndex = 21;
            btnCalc.Text = "Calculadora";
            btnCalc.UseVisualStyleBackColor = true;
            // 
            // btnGC
            // 
            btnGC.Location = new Point(50, 418);
            btnGC.Name = "btnGC";
            btnGC.Size = new Size(189, 65);
            btnGC.TabIndex = 22;
            btnGC.Text = "Google Chrome";
            btnGC.UseVisualStyleBackColor = true;
            // 
            // btnPC
            // 
            btnPC.Location = new Point(250, 418);
            btnPC.Name = "btnPC";
            btnPC.Size = new Size(189, 65);
            btnPC.TabIndex = 23;
            btnPC.Text = "Painel de Controle";
            btnPC.UseVisualStyleBackColor = true;
            btnPC.Click += btnPC_Click;
            // 
            // btnGT
            // 
            btnGT.Location = new Point(442, 418);
            btnGT.Name = "btnGT";
            btnGT.Size = new Size(189, 65);
            btnGT.TabIndex = 24;
            btnGT.Text = "Gerenciador de Tarefas";
            btnGT.UseVisualStyleBackColor = true;
            // 
            // ListBox
            // 
            ListBox.FormattingEnabled = true;
            ListBox.ItemHeight = 25;
            ListBox.Location = new Point(637, 192);
            ListBox.Name = "ListBox";
            ListBox.Size = new Size(253, 279);
            ListBox.TabIndex = 25;
            // 
            // frm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1248, 779);
            Controls.Add(ListBox);
            Controls.Add(btnGT);
            Controls.Add(btnPC);
            Controls.Add(btnGC);
            Controls.Add(btnCalc);
            Controls.Add(btnBN);
            Controls.Add(btnIS);
            Controls.Add(btnFC);
            Controls.Add(btnLp);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnEx);
            Controls.Add(lblNT);
            Controls.Add(cmbNT);
            Controls.Add(lblSx);
            Controls.Add(lblDN);
            Controls.Add(cmbSx);
            Controls.Add(dateTimePicker1);
            Controls.Add(mskCPF);
            Controls.Add(lblNome);
            Controls.Add(txtNome);
            Controls.Add(lblCPF);
            Controls.Add(lblRM);
            Controls.Add(txtRM);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Usuários";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtRM;
        private Label lblRM;
        private Label lblCPF;
        private Label lblNome;
        private TextBox txtNome;
        private MaskedTextBox mskCPF;
        private DateTimePicker dateTimePicker1;
        private ComboBox cmbSx;
        private Label lblDN;
        private Label lblSx;
        private ComboBox cmbNT;
        private Label lblNT;
        private Button btnEx;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button btnLp;
        private Button btnFC;
        private Button btnIS;
        private Button btnBN;
        private Button btnCalc;
        private Button btnGC;
        private Button btnPC;
        private Button btnGT;
        private ListBox ListBox;
    }
}
