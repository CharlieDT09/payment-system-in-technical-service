namespace Parcial1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btSalir = new System.Windows.Forms.Button();
            this.btCalcular = new System.Windows.Forms.Button();
            this.cbTipoDeFalla = new System.Windows.Forms.ComboBox();
            this.cbTipoDeEquipo = new System.Windows.Forms.ComboBox();
            this.tbHorasTrabajo = new System.Windows.Forms.TextBox();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 64);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(313, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Introduzca su nombre:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btSalir);
            this.groupBox1.Controls.Add(this.btCalcular);
            this.groupBox1.Controls.Add(this.cbTipoDeFalla);
            this.groupBox1.Controls.Add(this.cbTipoDeEquipo);
            this.groupBox1.Controls.Add(this.tbHorasTrabajo);
            this.groupBox1.Controls.Add(this.tbNombre);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(58, 118);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1049, 482);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos de usuario";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btSalir
            // 
            this.btSalir.BackColor = System.Drawing.Color.Red;
            this.btSalir.Location = new System.Drawing.Point(155, 397);
            this.btSalir.Name = "btSalir";
            this.btSalir.Size = new System.Drawing.Size(196, 61);
            this.btSalir.TabIndex = 9;
            this.btSalir.Text = "Salir";
            this.btSalir.UseVisualStyleBackColor = false;
            this.btSalir.Click += new System.EventHandler(this.btSalir_Click);
            // 
            // btCalcular
            // 
            this.btCalcular.BackColor = System.Drawing.Color.RoyalBlue;
            this.btCalcular.Location = new System.Drawing.Point(648, 397);
            this.btCalcular.Name = "btCalcular";
            this.btCalcular.Size = new System.Drawing.Size(196, 61);
            this.btCalcular.TabIndex = 8;
            this.btCalcular.Text = "Calcular";
            this.btCalcular.UseVisualStyleBackColor = false;
            this.btCalcular.Click += new System.EventHandler(this.btCalcular_Click);
            // 
            // cbTipoDeFalla
            // 
            this.cbTipoDeFalla.FormattingEnabled = true;
            this.cbTipoDeFalla.Items.AddRange(new object[] {
            "Hardware",
            "Software",
            "Ambas"});
            this.cbTipoDeFalla.Location = new System.Drawing.Point(278, 241);
            this.cbTipoDeFalla.Name = "cbTipoDeFalla";
            this.cbTipoDeFalla.Size = new System.Drawing.Size(262, 45);
            this.cbTipoDeFalla.TabIndex = 7;
            // 
            // cbTipoDeEquipo
            // 
            this.cbTipoDeEquipo.FormattingEnabled = true;
            this.cbTipoDeEquipo.Items.AddRange(new object[] {
            "Laptop",
            "Desktop",
            "Celular"});
            this.cbTipoDeEquipo.Location = new System.Drawing.Point(293, 147);
            this.cbTipoDeEquipo.Name = "cbTipoDeEquipo";
            this.cbTipoDeEquipo.Size = new System.Drawing.Size(262, 45);
            this.cbTipoDeEquipo.TabIndex = 6;
            // 
            // tbHorasTrabajo
            // 
            this.tbHorasTrabajo.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbHorasTrabajo.Location = new System.Drawing.Point(486, 319);
            this.tbHorasTrabajo.Name = "tbHorasTrabajo";
            this.tbHorasTrabajo.Size = new System.Drawing.Size(242, 43);
            this.tbHorasTrabajo.TabIndex = 5;
            // 
            // tbNombre
            // 
            this.tbNombre.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNombre.Location = new System.Drawing.Point(349, 64);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(242, 43);
            this.tbNombre.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 322);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(404, 38);
            this.label4.TabIndex = 3;
            this.label4.Text = "Cantidad de horas de trabajo:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 241);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(188, 38);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tipo de falla:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 147);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(222, 38);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tipo de equipo:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(351, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(352, 38);
            this.label5.TabIndex = 2;
            this.label5.Text = "Servicios Tenicos Yanguez";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1600, 1041);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbHorasTrabajo;
        private System.Windows.Forms.ComboBox cbTipoDeFalla;
        private System.Windows.Forms.ComboBox cbTipoDeEquipo;
        private System.Windows.Forms.Button btCalcular;
        private System.Windows.Forms.Button btSalir;
        private System.Windows.Forms.Label label5;
    }
}

