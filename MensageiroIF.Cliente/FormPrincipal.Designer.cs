namespace MensageiroIF.Cliente
{
    partial class FormPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.flpContatos = new System.Windows.Forms.FlowLayoutPanel();
            this.timerReceber = new System.Windows.Forms.Timer(this.components);
            this.lblOnline = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.tabConversas = new System.Windows.Forms.TabControl();
            this.tabConversa = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lstAvisos = new System.Windows.Forms.ListBox();
            this.grpAvisos = new System.Windows.Forms.GroupBox();
            this.tabConversas.SuspendLayout();
            this.grpAvisos.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpContatos
            // 
            this.flpContatos.AutoScroll = true;
            this.flpContatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpContatos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpContatos.Location = new System.Drawing.Point(15, 80);
            this.flpContatos.Name = "flpContatos";
            this.flpContatos.Size = new System.Drawing.Size(415, 270);
            this.flpContatos.TabIndex = 0;
            this.flpContatos.WrapContents = false;
            // 
            // timerReceber
            // 
            this.timerReceber.Interval = 500;
            // 
            // lblOnline
            // 
            this.lblOnline.AutoSize = true;
            this.lblOnline.Location = new System.Drawing.Point(15, 50);
            this.lblOnline.Name = "lblOnline";
            this.lblOnline.Size = new System.Drawing.Size(79, 13);
            this.lblOnline.TabIndex = 1;
            this.lblOnline.Text = "Usuários online";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(15, 15);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(97, 13);
            this.lblUsuario.TabIndex = 2;
            this.lblUsuario.Text = "Usuário conectado";
            // 
            // tabConversas
            // 
            this.tabConversas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabConversas.Controls.Add(this.tabConversa);
            this.tabConversas.Controls.Add(this.tabPage2);
            this.tabConversas.Location = new System.Drawing.Point(445, 50);
            this.tabConversas.Name = "tabConversas";
            this.tabConversas.SelectedIndex = 0;
            this.tabConversas.Size = new System.Drawing.Size(665, 430);
            this.tabConversas.TabIndex = 0;
            // 
            // tabConversa
            // 
            this.tabConversa.Location = new System.Drawing.Point(4, 22);
            this.tabConversa.Name = "tabConversa";
            this.tabConversa.Padding = new System.Windows.Forms.Padding(3);
            this.tabConversa.Size = new System.Drawing.Size(657, 404);
            this.tabConversa.TabIndex = 0;
            this.tabConversa.Text = "tabPage1";
            this.tabConversa.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(657, 404);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lstAvisos
            // 
            this.lstAvisos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstAvisos.FormattingEnabled = true;
            this.lstAvisos.Location = new System.Drawing.Point(3, 16);
            this.lstAvisos.Name = "lstAvisos";
            this.lstAvisos.Size = new System.Drawing.Size(326, 105);
            this.lstAvisos.TabIndex = 0;
            this.lstAvisos.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // grpAvisos
            // 
            this.grpAvisos.Controls.Add(this.lstAvisos);
            this.grpAvisos.Location = new System.Drawing.Point(18, 356);
            this.grpAvisos.Name = "grpAvisos";
            this.grpAvisos.Size = new System.Drawing.Size(332, 124);
            this.grpAvisos.TabIndex = 3;
            this.grpAvisos.TabStop = false;
            this.grpAvisos.Text = "Avisos do sistema";
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 511);
            this.Controls.Add(this.grpAvisos);
            this.Controls.Add(this.tabConversas);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblOnline);
            this.Controls.Add(this.flpContatos);
            this.MinimumSize = new System.Drawing.Size(1150, 550);
            this.Name = "FormPrincipal";
            this.tabConversas.ResumeLayout(false);
            this.grpAvisos.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpContatos;
        private System.Windows.Forms.Timer timerReceber;
        private System.Windows.Forms.Label lblOnline;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TabControl tabConversas;
        private System.Windows.Forms.TabPage tabConversa;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox grpAvisos;
        private System.Windows.Forms.ListBox lstAvisos;
    }
}
