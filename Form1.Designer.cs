namespace Lista_Doble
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
            this.txtDato = new System.Windows.Forms.TextBox();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.btnRecorrerAdelante = new System.Windows.Forms.Button();
            this.btnRecorrerAtras = new System.Windows.Forms.Button();
            this.lstRecorrido = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtDato
            // 
            this.txtDato.Location = new System.Drawing.Point(180, 33);
            this.txtDato.Name = "txtDato";
            this.txtDato.Size = new System.Drawing.Size(100, 22);
            this.txtDato.TabIndex = 0;
            // 
            // btnInsertar
            // 
            this.btnInsertar.Location = new System.Drawing.Point(61, 97);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(93, 70);
            this.btnInsertar.TabIndex = 1;
            this.btnInsertar.Text = "Insertar";
            this.btnInsertar.UseVisualStyleBackColor = true;
            this.btnInsertar.Click += new System.EventHandler(this.btnInsertar_Click);
            // 
            // btnRecorrerAdelante
            // 
            this.btnRecorrerAdelante.Location = new System.Drawing.Point(161, 97);
            this.btnRecorrerAdelante.Name = "btnRecorrerAdelante";
            this.btnRecorrerAdelante.Size = new System.Drawing.Size(102, 70);
            this.btnRecorrerAdelante.TabIndex = 2;
            this.btnRecorrerAdelante.Text = "Recorrer hacia adelante";
            this.btnRecorrerAdelante.UseVisualStyleBackColor = true;
            this.btnRecorrerAdelante.Click += new System.EventHandler(this.btnRecorrerAdelante_Click);
            // 
            // btnRecorrerAtras
            // 
            this.btnRecorrerAtras.Location = new System.Drawing.Point(269, 97);
            this.btnRecorrerAtras.Name = "btnRecorrerAtras";
            this.btnRecorrerAtras.Size = new System.Drawing.Size(83, 70);
            this.btnRecorrerAtras.TabIndex = 3;
            this.btnRecorrerAtras.Text = "Recorrer hacia atras";
            this.btnRecorrerAtras.UseVisualStyleBackColor = true;
            this.btnRecorrerAtras.Click += new System.EventHandler(this.btnRecorrerAtras_Click);
            // 
            // lstRecorrido
            // 
            this.lstRecorrido.FormattingEnabled = true;
            this.lstRecorrido.ItemHeight = 16;
            this.lstRecorrido.Location = new System.Drawing.Point(61, 181);
            this.lstRecorrido.Name = "lstRecorrido";
            this.lstRecorrido.Size = new System.Drawing.Size(291, 164);
            this.lstRecorrido.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(52, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Ingrese el valor ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 357);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstRecorrido);
            this.Controls.Add(this.btnRecorrerAtras);
            this.Controls.Add(this.btnRecorrerAdelante);
            this.Controls.Add(this.btnInsertar);
            this.Controls.Add(this.txtDato);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDato;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.Button btnRecorrerAdelante;
        private System.Windows.Forms.Button btnRecorrerAtras;
        private System.Windows.Forms.ListBox lstRecorrido;
        private System.Windows.Forms.Label label1;
    }
}

