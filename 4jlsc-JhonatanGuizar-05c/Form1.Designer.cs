namespace _4jlsc_JhonatanGuizar_05c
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
            this.label3 = new System.Windows.Forms.Label();
            this.tbAltura = new System.Windows.Forms.TextBox();
            this.tbRadio = new System.Windows.Forms.TextBox();
            this.tbBase = new System.Windows.Forms.TextBox();
            this.Figuras_geometricas = new System.Windows.Forms.GroupBox();
            this.rbCirculo = new System.Windows.Forms.RadioButton();
            this.rbTriangulo = new System.Windows.Forms.RadioButton();
            this.rbCuadrilatero = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.Figuras_geometricas.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(81, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Altura:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(81, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Base:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(81, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Radio:";
            // 
            // tbAltura
            // 
            this.tbAltura.Location = new System.Drawing.Point(178, 77);
            this.tbAltura.Name = "tbAltura";
            this.tbAltura.Size = new System.Drawing.Size(100, 22);
            this.tbAltura.TabIndex = 3;
            // 
            // tbRadio
            // 
            this.tbRadio.Location = new System.Drawing.Point(178, 133);
            this.tbRadio.Name = "tbRadio";
            this.tbRadio.Size = new System.Drawing.Size(100, 22);
            this.tbRadio.TabIndex = 4;
            // 
            // tbBase
            // 
            this.tbBase.Location = new System.Drawing.Point(178, 105);
            this.tbBase.Name = "tbBase";
            this.tbBase.Size = new System.Drawing.Size(100, 22);
            this.tbBase.TabIndex = 5;
            // 
            // Figuras_geometricas
            // 
            this.Figuras_geometricas.Controls.Add(this.rbCirculo);
            this.Figuras_geometricas.Controls.Add(this.rbTriangulo);
            this.Figuras_geometricas.Controls.Add(this.rbCuadrilatero);
            this.Figuras_geometricas.Location = new System.Drawing.Point(78, 212);
            this.Figuras_geometricas.Name = "Figuras_geometricas";
            this.Figuras_geometricas.Size = new System.Drawing.Size(200, 100);
            this.Figuras_geometricas.TabIndex = 6;
            this.Figuras_geometricas.TabStop = false;
            this.Figuras_geometricas.Text = "Figuras geometricas";
            // 
            // rbCirculo
            // 
            this.rbCirculo.AutoSize = true;
            this.rbCirculo.Location = new System.Drawing.Point(6, 74);
            this.rbCirculo.Name = "rbCirculo";
            this.rbCirculo.Size = new System.Drawing.Size(69, 20);
            this.rbCirculo.TabIndex = 2;
            this.rbCirculo.TabStop = true;
            this.rbCirculo.Text = "Circulo";
            this.rbCirculo.UseVisualStyleBackColor = true;
            // 
            // rbTriangulo
            // 
            this.rbTriangulo.AutoSize = true;
            this.rbTriangulo.Location = new System.Drawing.Point(6, 47);
            this.rbTriangulo.Name = "rbTriangulo";
            this.rbTriangulo.Size = new System.Drawing.Size(85, 20);
            this.rbTriangulo.TabIndex = 1;
            this.rbTriangulo.TabStop = true;
            this.rbTriangulo.Text = "Triangulo";
            this.rbTriangulo.UseVisualStyleBackColor = true;
            // 
            // rbCuadrilatero
            // 
            this.rbCuadrilatero.AutoSize = true;
            this.rbCuadrilatero.Location = new System.Drawing.Point(6, 21);
            this.rbCuadrilatero.Name = "rbCuadrilatero";
            this.rbCuadrilatero.Size = new System.Drawing.Size(101, 20);
            this.rbCuadrilatero.TabIndex = 0;
            this.rbCuadrilatero.TabStop = true;
            this.rbCuadrilatero.Text = "Cuadrilatero";
            this.rbCuadrilatero.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(143, 348);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AccessibleName = "4jLSC";
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(352, 383);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Figuras_geometricas);
            this.Controls.Add(this.tbBase);
            this.Controls.Add(this.tbRadio);
            this.Controls.Add(this.tbAltura);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Actividad 05";
            this.Figuras_geometricas.ResumeLayout(false);
            this.Figuras_geometricas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbAltura;
        private System.Windows.Forms.TextBox tbRadio;
        private System.Windows.Forms.TextBox tbBase;
        private System.Windows.Forms.GroupBox Figuras_geometricas;
        private System.Windows.Forms.RadioButton rbCirculo;
        private System.Windows.Forms.RadioButton rbTriangulo;
        private System.Windows.Forms.RadioButton rbCuadrilatero;
        private System.Windows.Forms.Button button1;
    }
}

