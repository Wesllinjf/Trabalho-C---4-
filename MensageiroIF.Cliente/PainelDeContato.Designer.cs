namespace MensageiroIF.Cliente
{
    partial class PainelDeContato
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNome = new System.Windows.Forms.Label();
            this.btnFalar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNome.Location = new System.Drawing.Point(10, 18);
            this.lblNome.Margin = new System.Windows.Forms.Padding(3, 0, 5, 0);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(61, 15);
            this.lblNome.TabIndex = 1;
            this.lblNome.Text = "CONTATO";
            this.lblNome.Click += new System.EventHandler(this.CONTATO_Click);
            // 
            // btnFalar
            // 
            this.btnFalar.Location = new System.Drawing.Point(300, 12);
            this.btnFalar.Name = "btnFalar";
            this.btnFalar.Size = new System.Drawing.Size(80, 30);
            this.btnFalar.TabIndex = 2;
            this.btnFalar.TabStop = false;
            this.btnFalar.Text = "FALAR";
            this.btnFalar.UseVisualStyleBackColor = true;
            // 
            // PainelDeContato
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnFalar);
            this.Controls.Add(this.lblNome);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "PainelDeContato";
            this.Size = new System.Drawing.Size(396, 55);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Button btnFalar;
    }
}
