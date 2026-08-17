namespace ProgramacionAvanzada1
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
            this.btn_click1 = new System.Windows.Forms.Button();
            this.datos = new System.Windows.Forms.TextBox();
            this.btn_cancelar = new System.Windows.Forms.Button();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.txt_lastname = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btn_click1
            // 
            this.btn_click1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btn_click1.Location = new System.Drawing.Point(94, 444);
            this.btn_click1.Margin = new System.Windows.Forms.Padding(4);
            this.btn_click1.Name = "btn_click1";
            this.btn_click1.Size = new System.Drawing.Size(324, 77);
            this.btn_click1.TabIndex = 0;
            this.btn_click1.Text = "aceptar";
            this.btn_click1.UseVisualStyleBackColor = false;
            this.btn_click1.Click += new System.EventHandler(this.button1_Click);
            // 
            // datos
            // 
            this.datos.Location = new System.Drawing.Point(237, 360);
            this.datos.Margin = new System.Windows.Forms.Padding(4);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(449, 31);
            this.datos.TabIndex = 1;
            this.datos.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btn_cancelar
            // 
            this.btn_cancelar.BackColor = System.Drawing.Color.IndianRed;
            this.btn_cancelar.Location = new System.Drawing.Point(426, 444);
            this.btn_cancelar.Margin = new System.Windows.Forms.Padding(4);
            this.btn_cancelar.Name = "btn_cancelar";
            this.btn_cancelar.Size = new System.Drawing.Size(324, 77);
            this.btn_cancelar.TabIndex = 2;
            this.btn_cancelar.Text = "cancelar";
            this.btn_cancelar.UseVisualStyleBackColor = false;
            // 
            // txt_name
            // 
            this.txt_name.Location = new System.Drawing.Point(103, 296);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(100, 31);
            this.txt_name.TabIndex = 3;
            this.txt_name.Text = "nombre";
            this.txt_name.TextChanged += new System.EventHandler(this.textBox1_TextChanged_1);
            // 
            // txt_lastname
            // 
            this.txt_lastname.Location = new System.Drawing.Point(103, 360);
            this.txt_lastname.Name = "txt_lastname";
            this.txt_lastname.Size = new System.Drawing.Size(100, 31);
            this.txt_lastname.TabIndex = 4;
            this.txt_lastname.Text = "apellido";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(237, 296);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(449, 31);
            this.textBox1.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProgramacionAvanzada1.Properties.Resources.lena;
            this.ClientSize = new System.Drawing.Size(1264, 821);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.txt_lastname);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.btn_cancelar);
            this.Controls.Add(this.datos);
            this.Controls.Add(this.btn_click1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_click1;
        private System.Windows.Forms.TextBox datos;
        private System.Windows.Forms.Button btn_cancelar;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.TextBox txt_lastname;
        private System.Windows.Forms.TextBox textBox1;
    }
}

