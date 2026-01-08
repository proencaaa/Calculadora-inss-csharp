namespace inss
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
            lblSB = new Label();
            lblRI = new Label();
            lblRR = new Label();
            lblNome = new Label();
            lbl = new Label();
            lblValor = new Label();
            txtNome = new TextBox();
            txtHora = new TextBox();
            txtValor = new TextBox();
            lblDepe = new Label();
            txtDepe = new TextBox();
            lblIN = new Label();
            lblIR = new Label();
            lblSA = new Label();
            btnCalc = new Button();
            btnReset = new Button();
            btnSair = new Button();
            lblRliq = new Label();
            lblLiq = new Label();
            SuspendLayout();
            // 
            // lblSB
            // 
            lblSB.Location = new Point(399, 340);
            lblSB.Name = "lblSB";
            lblSB.Size = new Size(163, 49);
            lblSB.TabIndex = 11;
            lblSB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRI
            // 
            lblRI.Location = new Point(668, 340);
            lblRI.Name = "lblRI";
            lblRI.Size = new Size(163, 49);
            lblRI.TabIndex = 12;
            lblRI.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRR
            // 
            lblRR.Location = new Point(925, 340);
            lblRR.Name = "lblRR";
            lblRR.Size = new Size(163, 49);
            lblRR.TabIndex = 13;
            lblRR.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNome
            // 
            lblNome.BorderStyle = BorderStyle.FixedSingle;
            lblNome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(399, 101);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(163, 42);
            lblNome.TabIndex = 0;
            lblNome.Text = "Qual seu Nome??";
            lblNome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl
            // 
            lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.Location = new Point(568, 101);
            lbl.Name = "lbl";
            lbl.Size = new Size(173, 42);
            lbl.TabIndex = 1;
            lbl.Text = "Número de Horas  Mensais Trabalhadas";
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValor
            // 
            lblValor.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValor.Location = new Point(747, 101);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(162, 42);
            lblValor.TabIndex = 2;
            lblValor.Text = "Valor da Hora";
            lblValor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNome
            // 
            txtNome.Cursor = Cursors.IBeam;
            txtNome.Location = new Point(399, 146);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(163, 23);
            txtNome.TabIndex = 3;
            txtNome.TextAlign = HorizontalAlignment.Center;
            // 
            // txtHora
            // 
            txtHora.Location = new Point(568, 146);
            txtHora.Name = "txtHora";
            txtHora.Size = new Size(173, 23);
            txtHora.TabIndex = 4;
            txtHora.TextAlign = HorizontalAlignment.Center;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(746, 146);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(163, 23);
            txtValor.TabIndex = 5;
            txtValor.TextAlign = HorizontalAlignment.Center;
            // 
            // lblDepe
            // 
            lblDepe.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepe.Location = new Point(915, 101);
            lblDepe.Name = "lblDepe";
            lblDepe.Size = new Size(173, 42);
            lblDepe.TabIndex = 6;
            lblDepe.Text = "Número de Dependentes";
            lblDepe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtDepe
            // 
            txtDepe.Location = new Point(915, 146);
            txtDepe.Name = "txtDepe";
            txtDepe.Size = new Size(173, 23);
            txtDepe.TabIndex = 7;
            txtDepe.TextAlign = HorizontalAlignment.Center;
            // 
            // lblIN
            // 
            lblIN.BorderStyle = BorderStyle.FixedSingle;
            lblIN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIN.Location = new Point(668, 282);
            lblIN.Name = "lblIN";
            lblIN.Size = new Size(163, 42);
            lblIN.TabIndex = 8;
            lblIN.Text = "Valor INSS";
            lblIN.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblIR
            // 
            lblIR.BorderStyle = BorderStyle.FixedSingle;
            lblIR.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIR.Location = new Point(925, 282);
            lblIR.Name = "lblIR";
            lblIR.Size = new Size(163, 42);
            lblIR.TabIndex = 9;
            lblIR.Text = "Valor IRRF";
            lblIR.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSA
            // 
            lblSA.BorderStyle = BorderStyle.FixedSingle;
            lblSA.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSA.Location = new Point(399, 282);
            lblSA.Name = "lblSA";
            lblSA.Size = new Size(163, 42);
            lblSA.TabIndex = 10;
            lblSA.Text = "Salario Bruto";
            lblSA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCalc
            // 
            btnCalc.BackColor = SystemColors.ScrollBar;
            btnCalc.FlatStyle = FlatStyle.Flat;
            btnCalc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalc.Location = new Point(668, 195);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(163, 59);
            btnCalc.TabIndex = 14;
            btnCalc.Text = "CALCULAR";
            btnCalc.UseVisualStyleBackColor = false;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(1102, 587);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(58, 43);
            btnReset.TabIndex = 15;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnSair
            // 
            btnSair.Location = new Point(1166, 587);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(58, 43);
            btnSair.TabIndex = 16;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // lblRliq
            // 
            lblRliq.Location = new Point(668, 481);
            lblRliq.Name = "lblRliq";
            lblRliq.Size = new Size(163, 49);
            lblRliq.TabIndex = 17;
            lblRliq.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLiq
            // 
            lblLiq.BorderStyle = BorderStyle.FixedSingle;
            lblLiq.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLiq.Location = new Point(668, 428);
            lblLiq.Name = "lblLiq";
            lblLiq.Size = new Size(163, 42);
            lblLiq.TabIndex = 18;
            lblLiq.Text = "Salario Liquido";
            lblLiq.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1460, 642);
            Controls.Add(lblLiq);
            Controls.Add(lblRliq);
            Controls.Add(btnSair);
            Controls.Add(btnReset);
            Controls.Add(btnCalc);
            Controls.Add(lblRR);
            Controls.Add(lblRI);
            Controls.Add(lblSB);
            Controls.Add(lblSA);
            Controls.Add(lblIR);
            Controls.Add(lblIN);
            Controls.Add(txtDepe);
            Controls.Add(lblDepe);
            Controls.Add(txtValor);
            Controls.Add(txtHora);
            Controls.Add(txtNome);
            Controls.Add(lblValor);
            Controls.Add(lbl);
            Controls.Add(lblNome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lbl;
        private Label lblValor;
        private TextBox txtNome;
        private TextBox txtHora;
        private TextBox txtValor;
        private Label lblDepe;
        private TextBox txtDepe;
        private Label lblIN;
        private Label lblIR;
        private Label lblSA;
        private Button btnCalc;
        private Button btnReset;
        private Button btnSair;
        private Label lblSB;
        private Label lblRI;
        private Label lblRR;
        private Label lblRliq;
        private Label lblLiq;
    }
}
