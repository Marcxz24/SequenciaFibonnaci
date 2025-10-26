namespace SequenciaFibonacci
{
    partial class frmSequenciaFibonacci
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSequenciaFibonacci));
            lblTituloPrograma = new Label();
            lblValorSequencia = new Label();
            txtValorSequencia = new TextBox();
            btnVerSequencia = new Button();
            listSequenciaFibonacci = new ListBox();
            btnLimparTela = new Button();
            SuspendLayout();
            // 
            // lblTituloPrograma
            // 
            lblTituloPrograma.AutoSize = true;
            lblTituloPrograma.Font = new Font("Arial Black", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloPrograma.Location = new Point(185, 9);
            lblTituloPrograma.Name = "lblTituloPrograma";
            lblTituloPrograma.Size = new Size(386, 40);
            lblTituloPrograma.TabIndex = 0;
            lblTituloPrograma.Text = "Sequência de Fibonacci";
            // 
            // lblValorSequencia
            // 
            lblValorSequencia.AutoSize = true;
            lblValorSequencia.Location = new Point(33, 112);
            lblValorSequencia.Name = "lblValorSequencia";
            lblValorSequencia.Size = new Size(297, 20);
            lblValorSequencia.TabIndex = 1;
            lblValorSequencia.Text = "Digite o valor da quantidade da Sequência:";
            // 
            // txtValorSequencia
            // 
            txtValorSequencia.Location = new Point(336, 105);
            txtValorSequencia.Name = "txtValorSequencia";
            txtValorSequencia.Size = new Size(430, 27);
            txtValorSequencia.TabIndex = 2;
            // 
            // btnVerSequencia
            // 
            btnVerSequencia.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerSequencia.Location = new Point(261, 138);
            btnVerSequencia.Name = "btnVerSequencia";
            btnVerSequencia.Size = new Size(271, 83);
            btnVerSequencia.TabIndex = 3;
            btnVerSequencia.Text = "Clique Aqui Para Ver a Sequência";
            btnVerSequencia.UseVisualStyleBackColor = true;
            btnVerSequencia.Click += btnVerSequencia_Click;
            // 
            // listSequenciaFibonacci
            // 
            listSequenciaFibonacci.FormattingEnabled = true;
            listSequenciaFibonacci.Location = new Point(12, 227);
            listSequenciaFibonacci.Name = "listSequenciaFibonacci";
            listSequenciaFibonacci.Size = new Size(776, 524);
            listSequenciaFibonacci.TabIndex = 4;
            // 
            // btnLimparTela
            // 
            btnLimparTela.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimparTela.Location = new Point(261, 757);
            btnLimparTela.Name = "btnLimparTela";
            btnLimparTela.Size = new Size(271, 67);
            btnLimparTela.TabIndex = 5;
            btnLimparTela.Text = "Clique Aqui para Limpar a Tela";
            btnLimparTela.UseVisualStyleBackColor = true;
            btnLimparTela.Click += btnLimparTela_Click;
            // 
            // frmSequenciaFibonacci
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 834);
            Controls.Add(btnLimparTela);
            Controls.Add(listSequenciaFibonacci);
            Controls.Add(btnVerSequencia);
            Controls.Add(txtValorSequencia);
            Controls.Add(lblValorSequencia);
            Controls.Add(lblTituloPrograma);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmSequenciaFibonacci";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sequência de Fibonacci";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloPrograma;
        private Label lblValorSequencia;
        private TextBox txtValorSequencia;
        private Button btnVerSequencia;
        private ListBox listSequenciaFibonacci;
        private Button btnLimparTela;
    }
}
