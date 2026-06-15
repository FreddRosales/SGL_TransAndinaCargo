namespace SGL_TransAndinaCargo
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCodigoCata = new System.Windows.Forms.TextBox();
            this.cmbOrigen = new System.Windows.Forms.ComboBox();
            this.cmbDestino = new System.Windows.Forms.ComboBox();
            this.btnInsertarCata = new System.Windows.Forms.Button();
            this.btnBuscarCata = new System.Windows.Forms.Button();
            this.btnEliminarCata = new System.Windows.Forms.Button();
            this.btnVerArbol = new System.Windows.Forms.Button();
            this.btnMostrarNi = new System.Windows.Forms.Button();
            this.btnMostrarRamas = new System.Windows.Forms.Button();
            this.lstResultado = new System.Windows.Forms.ListBox();
            this.cmbCosto = new System.Windows.Forms.ComboBox();
            this.lblCosto = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Origen:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Destino:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(14, 197);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 19);
            this.label5.TabIndex = 4;
            this.label5.Text = "Costo:";
            // 
            // txtCodigoCata
            // 
            this.txtCodigoCata.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodigoCata.Location = new System.Drawing.Point(84, 30);
            this.txtCodigoCata.Name = "txtCodigoCata";
            this.txtCodigoCata.Size = new System.Drawing.Size(177, 27);
            this.txtCodigoCata.TabIndex = 5;
            // 
            // cmbOrigen
            // 
            this.cmbOrigen.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOrigen.FormattingEnabled = true;
            this.cmbOrigen.Items.AddRange(new object[] {
            "Cajamarca",
            "Arequipa",
            "Lima",
            "Chiclayo",
            "Huaráz",
            "Piura",
            "Trujillo",
            "Loreto"});
            this.cmbOrigen.Location = new System.Drawing.Point(84, 85);
            this.cmbOrigen.Name = "cmbOrigen";
            this.cmbOrigen.Size = new System.Drawing.Size(198, 27);
            this.cmbOrigen.TabIndex = 10;
            // 
            // cmbDestino
            // 
            this.cmbDestino.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDestino.FormattingEnabled = true;
            this.cmbDestino.Items.AddRange(new object[] {
            "Cajamarca",
            "Arequipa",
            "Lima",
            "Chiclayo",
            "Huaráz",
            "Piura",
            "Trujillo",
            "Loreto"});
            this.cmbDestino.Location = new System.Drawing.Point(98, 139);
            this.cmbDestino.Name = "cmbDestino";
            this.cmbDestino.Size = new System.Drawing.Size(195, 27);
            this.cmbDestino.TabIndex = 11;
            // 
            // btnInsertarCata
            // 
            this.btnInsertarCata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnInsertarCata.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsertarCata.Location = new System.Drawing.Point(16, 305);
            this.btnInsertarCata.Name = "btnInsertarCata";
            this.btnInsertarCata.Size = new System.Drawing.Size(112, 50);
            this.btnInsertarCata.TabIndex = 12;
            this.btnInsertarCata.Text = "Insertar";
            this.btnInsertarCata.UseVisualStyleBackColor = false;
            this.btnInsertarCata.Click += new System.EventHandler(this.btnInsertarCata_Click);
            // 
            // btnBuscarCata
            // 
            this.btnBuscarCata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnBuscarCata.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarCata.Location = new System.Drawing.Point(149, 305);
            this.btnBuscarCata.Name = "btnBuscarCata";
            this.btnBuscarCata.Size = new System.Drawing.Size(112, 50);
            this.btnBuscarCata.TabIndex = 13;
            this.btnBuscarCata.Text = "Buscar";
            this.btnBuscarCata.UseVisualStyleBackColor = false;
            this.btnBuscarCata.Click += new System.EventHandler(this.btnBuscarCata_Click);
            // 
            // btnEliminarCata
            // 
            this.btnEliminarCata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnEliminarCata.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminarCata.Location = new System.Drawing.Point(283, 305);
            this.btnEliminarCata.Name = "btnEliminarCata";
            this.btnEliminarCata.Size = new System.Drawing.Size(112, 50);
            this.btnEliminarCata.TabIndex = 14;
            this.btnEliminarCata.Text = "Eliminar";
            this.btnEliminarCata.UseVisualStyleBackColor = false;
            this.btnEliminarCata.Click += new System.EventHandler(this.btnEliminarCata_Click);
            // 
            // btnVerArbol
            // 
            this.btnVerArbol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnVerArbol.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerArbol.Location = new System.Drawing.Point(421, 305);
            this.btnVerArbol.Name = "btnVerArbol";
            this.btnVerArbol.Size = new System.Drawing.Size(112, 50);
            this.btnVerArbol.TabIndex = 15;
            this.btnVerArbol.Text = "VerArbol";
            this.btnVerArbol.UseVisualStyleBackColor = false;
            this.btnVerArbol.Click += new System.EventHandler(this.btnVerArbol_Click);
            // 
            // btnMostrarNi
            // 
            this.btnMostrarNi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnMostrarNi.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarNi.Location = new System.Drawing.Point(16, 375);
            this.btnMostrarNi.Name = "btnMostrarNi";
            this.btnMostrarNi.Size = new System.Drawing.Size(120, 66);
            this.btnMostrarNi.TabIndex = 16;
            this.btnMostrarNi.Text = "Mostrar Niveles";
            this.btnMostrarNi.UseVisualStyleBackColor = false;
            this.btnMostrarNi.Click += new System.EventHandler(this.btnMostrarNi_Click);
            // 
            // btnMostrarRamas
            // 
            this.btnMostrarRamas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnMostrarRamas.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarRamas.Location = new System.Drawing.Point(149, 375);
            this.btnMostrarRamas.Name = "btnMostrarRamas";
            this.btnMostrarRamas.Size = new System.Drawing.Size(120, 66);
            this.btnMostrarRamas.TabIndex = 17;
            this.btnMostrarRamas.Text = "Mostrar Ramas";
            this.btnMostrarRamas.UseVisualStyleBackColor = false;
            this.btnMostrarRamas.Click += new System.EventHandler(this.btnMostrarRamas_Click);
            // 
            // lstResultado
            // 
            this.lstResultado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lstResultado.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstResultado.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstResultado.FormattingEnabled = true;
            this.lstResultado.ItemHeight = 19;
            this.lstResultado.Location = new System.Drawing.Point(577, 54);
            this.lstResultado.Name = "lstResultado";
            this.lstResultado.Size = new System.Drawing.Size(603, 361);
            this.lstResultado.TabIndex = 18;
            // 
            // cmbCosto
            // 
            this.cmbCosto.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCosto.FormattingEnabled = true;
            this.cmbCosto.Items.AddRange(new object[] {
            "Distancia Corta",
            "Distancia Mediana",
            "Distancia Larga"});
            this.cmbCosto.Location = new System.Drawing.Point(84, 194);
            this.cmbCosto.Name = "cmbCosto";
            this.cmbCosto.Size = new System.Drawing.Size(241, 27);
            this.cmbCosto.TabIndex = 19;
            this.cmbCosto.SelectedIndexChanged += new System.EventHandler(this.cmbCosto_SelectedIndexChanged);
            // 
            // lblCosto
            // 
            this.lblCosto.AutoSize = true;
            this.lblCosto.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCosto.Location = new System.Drawing.Point(344, 197);
            this.lblCosto.Name = "lblCosto";
            this.lblCosto.Size = new System.Drawing.Size(0, 19);
            this.lblCosto.TabIndex = 20;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1213, 461);
            this.Controls.Add(this.lblCosto);
            this.Controls.Add(this.cmbCosto);
            this.Controls.Add(this.lstResultado);
            this.Controls.Add(this.btnMostrarRamas);
            this.Controls.Add(this.btnMostrarNi);
            this.Controls.Add(this.btnVerArbol);
            this.Controls.Add(this.btnEliminarCata);
            this.Controls.Add(this.btnBuscarCata);
            this.Controls.Add(this.btnInsertarCata);
            this.Controls.Add(this.cmbDestino);
            this.Controls.Add(this.cmbOrigen);
            this.Controls.Add(this.txtCodigoCata);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form5";
            this.Text = "Catálogo de Rutas";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCodigoCata;
        private System.Windows.Forms.ComboBox cmbOrigen;
        private System.Windows.Forms.ComboBox cmbDestino;
        private System.Windows.Forms.Button btnInsertarCata;
        private System.Windows.Forms.Button btnBuscarCata;
        private System.Windows.Forms.Button btnEliminarCata;
        private System.Windows.Forms.Button btnVerArbol;
        private System.Windows.Forms.Button btnMostrarNi;
        private System.Windows.Forms.Button btnMostrarRamas;
        private System.Windows.Forms.ListBox lstResultado;
        private System.Windows.Forms.ComboBox cmbCosto;
        private System.Windows.Forms.Label lblCosto;
    }
}