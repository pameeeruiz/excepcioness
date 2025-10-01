namespace excepcioness
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txbCambio = new System.Windows.Forms.TextBox();
            this.btnDolar = new System.Windows.Forms.Button();
            this.btnbolivares = new System.Windows.Forms.Button();
            this.btnYens = new System.Windows.Forms.Button();
            this.btnEuro = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(162, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "CASA DE CAMBIO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(69, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ingresa pesos (MXN):";
            // 
            // txbCambio
            // 
            this.txbCambio.Location = new System.Drawing.Point(192, 102);
            this.txbCambio.Name = "txbCambio";
            this.txbCambio.Size = new System.Drawing.Size(100, 20);
            this.txbCambio.TabIndex = 2;
            // 
            // btnDolar
            // 
            this.btnDolar.Location = new System.Drawing.Point(35, 174);
            this.btnDolar.Name = "btnDolar";
            this.btnDolar.Size = new System.Drawing.Size(86, 27);
            this.btnDolar.TabIndex = 3;
            this.btnDolar.Text = "Dolares";
            this.btnDolar.UseVisualStyleBackColor = true;
            this.btnDolar.Click += new System.EventHandler(this.btnDolar_Click);
            // 
            // btnbolivares
            // 
            this.btnbolivares.Location = new System.Drawing.Point(131, 174);
            this.btnbolivares.Name = "btnbolivares";
            this.btnbolivares.Size = new System.Drawing.Size(86, 27);
            this.btnbolivares.TabIndex = 4;
            this.btnbolivares.Text = "Bolivares";
            this.btnbolivares.UseVisualStyleBackColor = true;
            this.btnbolivares.Click += new System.EventHandler(this.btnbolivares_Click);
            // 
            // btnYens
            // 
            this.btnYens.Location = new System.Drawing.Point(228, 174);
            this.btnYens.Name = "btnYens";
            this.btnYens.Size = new System.Drawing.Size(86, 27);
            this.btnYens.TabIndex = 5;
            this.btnYens.Text = "Yenes";
            this.btnYens.UseVisualStyleBackColor = true;
            this.btnYens.Click += new System.EventHandler(this.btnYens_Click);
            // 
            // btnEuro
            // 
            this.btnEuro.Location = new System.Drawing.Point(329, 174);
            this.btnEuro.Name = "btnEuro";
            this.btnEuro.Size = new System.Drawing.Size(75, 27);
            this.btnEuro.TabIndex = 6;
            this.btnEuro.Text = "Euros";
            this.btnEuro.UseVisualStyleBackColor = true;
            this.btnEuro.Click += new System.EventHandler(this.btnEuro_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(329, 12);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(439, 237);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnEuro);
            this.Controls.Add(this.btnYens);
            this.Controls.Add(this.btnbolivares);
            this.Controls.Add(this.btnDolar);
            this.Controls.Add(this.txbCambio);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txbCambio;
        private System.Windows.Forms.Button btnDolar;
        private System.Windows.Forms.Button btnbolivares;
        private System.Windows.Forms.Button btnYens;
        private System.Windows.Forms.Button btnEuro;
        private System.Windows.Forms.Button btnSalir;
    }
}

