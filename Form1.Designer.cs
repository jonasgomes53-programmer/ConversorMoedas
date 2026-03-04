namespace Conversor_de_moedas
{
    partial class frm2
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

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm2));
            this.txtvalor1 = new System.Windows.Forms.TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txtvalor2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txttexto = new System.Windows.Forms.TextBox();
            this.pctimage1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pctimage1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtvalor1
            // 
            this.txtvalor1.Location = new System.Drawing.Point(61, 216);
            this.txtvalor1.Name = "txtvalor1";
            this.txtvalor1.Size = new System.Drawing.Size(71, 20);
            this.txtvalor1.TabIndex = 0;
            this.txtvalor1.TextChanged += new System.EventHandler(this.txtvalor1_TextChanged);
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(81, 197);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(30, 16);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "BRL";
            // 
            // txtvalor2
            // 
            this.txtvalor2.Location = new System.Drawing.Point(561, 216);
            this.txtvalor2.Name = "txtvalor2";
            this.txtvalor2.ReadOnly = true;
            this.txtvalor2.Size = new System.Drawing.Size(76, 20);
            this.txtvalor2.TabIndex = 2;
            this.txtvalor2.TextChanged += new System.EventHandler(this.txtvalor2_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(583, 197);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "USD";
            // 
            // txttexto
            // 
            this.txttexto.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttexto.Location = new System.Drawing.Point(219, 12);
            this.txttexto.Name = "txttexto";
            this.txttexto.Size = new System.Drawing.Size(290, 29);
            this.txttexto.TabIndex = 4;
            this.txttexto.Text = "CONVERSOR DE MOEDAS";
            this.txttexto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pctimage1
            // 
            this.pctimage1.Image = ((System.Drawing.Image)(resources.GetObject("pctimage1.Image")));
            this.pctimage1.Location = new System.Drawing.Point(304, 162);
            this.pctimage1.Name = "pctimage1";
            this.pctimage1.Size = new System.Drawing.Size(100, 103);
            this.pctimage1.TabIndex = 5;
            this.pctimage1.TabStop = false;
            this.pctimage1.Click += new System.EventHandler(this.pctimage1_Click);
            // 
            // frm2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pctimage1);
            this.Controls.Add(this.txttexto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtvalor2);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.txtvalor1);
            this.Name = "frm2";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pctimage1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtvalor1;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txtvalor2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txttexto;
        private System.Windows.Forms.PictureBox pctimage1;
    }
}

