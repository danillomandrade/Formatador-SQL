namespace FormatadorSQLPro
{
    partial class FormatadorSqlPro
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
            this.btn_formatar = new System.Windows.Forms.Button();
            this.btn_limpar = new System.Windows.Forms.Button();
            this.btn_salvar = new System.Windows.Forms.Button();
            this.sqlinput = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // btn_formatar
            // 
            this.btn_formatar.Location = new System.Drawing.Point(20, 12);
            this.btn_formatar.Name = "btn_formatar";
            this.btn_formatar.Size = new System.Drawing.Size(96, 65);
            this.btn_formatar.TabIndex = 1;
            this.btn_formatar.Text = "Formatar";
            this.btn_formatar.UseVisualStyleBackColor = true;
            this.btn_formatar.Click += new System.EventHandler(this.btn_formatar_Click_1);
            // 
            // btn_limpar
            // 
            this.btn_limpar.Location = new System.Drawing.Point(122, 12);
            this.btn_limpar.Name = "btn_limpar";
            this.btn_limpar.Size = new System.Drawing.Size(73, 65);
            this.btn_limpar.TabIndex = 2;
            this.btn_limpar.Text = "Limpar";
            this.btn_limpar.UseVisualStyleBackColor = true;
            this.btn_limpar.Click += new System.EventHandler(this.btn_limpar_Click);
            // 
            // btn_salvar
            // 
            this.btn_salvar.Location = new System.Drawing.Point(201, 12);
            this.btn_salvar.Name = "btn_salvar";
            this.btn_salvar.Size = new System.Drawing.Size(73, 65);
            this.btn_salvar.TabIndex = 3;
            this.btn_salvar.Text = "Salvar";
            this.btn_salvar.UseVisualStyleBackColor = true;
            this.btn_salvar.Click += new System.EventHandler(this.btn_salvar_Click);
            // 
            // sqlinput
            // 
            this.sqlinput.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sqlinput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sqlinput.Location = new System.Drawing.Point(20, 83);
            this.sqlinput.Name = "sqlinput";
            this.sqlinput.Size = new System.Drawing.Size(768, 360);
            this.sqlinput.TabIndex = 4;
            this.sqlinput.Text = "";
            // 
            // FormatadorSqlPro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 455);
            this.Controls.Add(this.sqlinput);
            this.Controls.Add(this.btn_salvar);
            this.Controls.Add(this.btn_limpar);
            this.Controls.Add(this.btn_formatar);
            this.Name = "FormatadorSqlPro";
            this.Text = "Formatador SQL Pro";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_formatar;
        private System.Windows.Forms.Button btn_limpar;
        private System.Windows.Forms.Button btn_salvar;
        private System.Windows.Forms.RichTextBox sqlinput;
    }
}

