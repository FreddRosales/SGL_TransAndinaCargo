namespace SGL_TransAndinaCargo
{
    partial class Form6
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            this.lblCiudad = new System.Windows.Forms.Label();
            this.txtCiudad = new System.Windows.Forms.TextBox();
            this.tPCiudad = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tPConexion = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.txtDistancia = new System.Windows.Forms.TextBox();
            this.cmbDestino = new System.Windows.Forms.ComboBox();
            this.lblOrigen = new System.Windows.Forms.Label();
            this.cmbOrigen = new System.Windows.Forms.ComboBox();
            this.lblDestino = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lstCiudades = new System.Windows.Forms.ListBox();
            this.btnAgregarCiudad = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lstConexion = new System.Windows.Forms.ListBox();
            this.cmbCiudadI = new System.Windows.Forms.ComboBox();
            this.cmbCiudadD = new System.Windows.Forms.ComboBox();
            this.lstResultado = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnBFS = new System.Windows.Forms.Button();
            this.btnDFS = new System.Windows.Forms.Button();
            this.btnRutaCorta = new System.Windows.Forms.Button();
            this.tPCiudad.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tPConexion.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCiudad
            // 
            this.lblCiudad.AutoSize = true;
            this.lblCiudad.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCiudad.Location = new System.Drawing.Point(9, 14);
            this.lblCiudad.Name = "lblCiudad";
            this.lblCiudad.Size = new System.Drawing.Size(66, 19);
            this.lblCiudad.TabIndex = 0;
            this.lblCiudad.Text = "Ciudad:";
            // 
            // txtCiudad
            // 
            this.txtCiudad.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCiudad.Location = new System.Drawing.Point(81, 11);
            this.txtCiudad.Name = "txtCiudad";
            this.txtCiudad.Size = new System.Drawing.Size(152, 27);
            this.txtCiudad.TabIndex = 4;
            // 
            // tPCiudad
            // 
            this.tPCiudad.Controls.Add(this.tabPage1);
            this.tPCiudad.Controls.Add(this.tPConexion);
            this.tPCiudad.Controls.Add(this.tabPage3);
            this.tPCiudad.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tPCiudad.Location = new System.Drawing.Point(-1, -1);
            this.tPCiudad.Name = "tPCiudad";
            this.tPCiudad.SelectedIndex = 0;
            this.tPCiudad.Size = new System.Drawing.Size(1177, 446);
            this.tPCiudad.TabIndex = 8;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage1.Controls.Add(this.btnAgregarCiudad);
            this.tabPage1.Controls.Add(this.lstCiudades);
            this.tabPage1.Controls.Add(this.lblCiudad);
            this.tabPage1.Controls.Add(this.txtCiudad);
            this.tabPage1.Location = new System.Drawing.Point(4, 28);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1169, 414);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Ciudades";
            // 
            // tPConexion
            // 
            this.tPConexion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tPConexion.Controls.Add(this.lstConexion);
            this.tPConexion.Controls.Add(this.btnAgregar);
            this.tPConexion.Controls.Add(this.txtDistancia);
            this.tPConexion.Controls.Add(this.cmbDestino);
            this.tPConexion.Controls.Add(this.lblOrigen);
            this.tPConexion.Controls.Add(this.cmbOrigen);
            this.tPConexion.Controls.Add(this.lblDestino);
            this.tPConexion.Controls.Add(this.lblPrecio);
            this.tPConexion.Location = new System.Drawing.Point(4, 28);
            this.tPConexion.Name = "tPConexion";
            this.tPConexion.Padding = new System.Windows.Forms.Padding(3);
            this.tPConexion.Size = new System.Drawing.Size(1169, 414);
            this.tPConexion.TabIndex = 1;
            this.tPConexion.Text = "Conexiones";
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage3.Controls.Add(this.btnRutaCorta);
            this.tabPage3.Controls.Add(this.btnDFS);
            this.tabPage3.Controls.Add(this.btnBFS);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Controls.Add(this.lstResultado);
            this.tabPage3.Controls.Add(this.cmbCiudadD);
            this.tabPage3.Controls.Add(this.cmbCiudadI);
            this.tabPage3.Location = new System.Drawing.Point(4, 28);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1169, 414);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Consultas";
            // 
            // txtDistancia
            // 
            this.txtDistancia.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDistancia.Location = new System.Drawing.Point(109, 114);
            this.txtDistancia.Name = "txtDistancia";
            this.txtDistancia.Size = new System.Drawing.Size(123, 27);
            this.txtDistancia.TabIndex = 13;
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
            this.cmbDestino.Location = new System.Drawing.Point(84, 66);
            this.cmbDestino.Name = "cmbDestino";
            this.cmbDestino.Size = new System.Drawing.Size(197, 27);
            this.cmbDestino.TabIndex = 12;
            // 
            // lblOrigen
            // 
            this.lblOrigen.AutoSize = true;
            this.lblOrigen.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrigen.Location = new System.Drawing.Point(9, 24);
            this.lblOrigen.Name = "lblOrigen";
            this.lblOrigen.Size = new System.Drawing.Size(63, 19);
            this.lblOrigen.TabIndex = 8;
            this.lblOrigen.Text = "Origen:";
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
            this.cmbOrigen.Location = new System.Drawing.Point(81, 19);
            this.cmbOrigen.Name = "cmbOrigen";
            this.cmbOrigen.Size = new System.Drawing.Size(200, 27);
            this.cmbOrigen.TabIndex = 11;
            // 
            // lblDestino
            // 
            this.lblDestino.AutoSize = true;
            this.lblDestino.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDestino.Location = new System.Drawing.Point(9, 71);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(69, 19);
            this.lblDestino.TabIndex = 9;
            this.lblDestino.Text = "Destino:";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(9, 117);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(82, 19);
            this.lblPrecio.TabIndex = 10;
            this.lblPrecio.Text = "Distancia:";
            // 
            // lstCiudades
            // 
            this.lstCiudades.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lstCiudades.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstCiudades.FormattingEnabled = true;
            this.lstCiudades.ItemHeight = 19;
            this.lstCiudades.Location = new System.Drawing.Point(434, 45);
            this.lstCiudades.Name = "lstCiudades";
            this.lstCiudades.Size = new System.Drawing.Size(385, 209);
            this.lstCiudades.TabIndex = 5;
            // 
            // btnAgregarCiudad
            // 
            this.btnAgregarCiudad.Location = new System.Drawing.Point(29, 60);
            this.btnAgregarCiudad.Name = "btnAgregarCiudad";
            this.btnAgregarCiudad.Size = new System.Drawing.Size(127, 45);
            this.btnAgregarCiudad.TabIndex = 6;
            this.btnAgregarCiudad.Text = "Agregar";
            this.btnAgregarCiudad.UseVisualStyleBackColor = true;
            this.btnAgregarCiudad.Click += new System.EventHandler(this.btnAgregarCiudad_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(25, 190);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(129, 46);
            this.btnAgregar.TabIndex = 14;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // lstConexion
            // 
            this.lstConexion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lstConexion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstConexion.FormattingEnabled = true;
            this.lstConexion.ItemHeight = 19;
            this.lstConexion.Location = new System.Drawing.Point(379, 27);
            this.lstConexion.Name = "lstConexion";
            this.lstConexion.Size = new System.Drawing.Size(464, 209);
            this.lstConexion.TabIndex = 15;
            // 
            // cmbCiudadI
            // 
            this.cmbCiudadI.FormattingEnabled = true;
            this.cmbCiudadI.Items.AddRange(new object[] {
            "Cajamarca",
            "Arequipa",
            "Lima",
            "Chiclayo",
            "Huaráz",
            "Piura",
            "Trujillo",
            "Loreto"});
            this.cmbCiudadI.Location = new System.Drawing.Point(166, 30);
            this.cmbCiudadI.Name = "cmbCiudadI";
            this.cmbCiudadI.Size = new System.Drawing.Size(203, 27);
            this.cmbCiudadI.TabIndex = 0;
            // 
            // cmbCiudadD
            // 
            this.cmbCiudadD.FormattingEnabled = true;
            this.cmbCiudadD.Items.AddRange(new object[] {
            "Cajamarca",
            "Arequipa",
            "Lima",
            "Chiclayo",
            "Huaráz",
            "Piura",
            "Trujillo",
            "Loreto"});
            this.cmbCiudadD.Location = new System.Drawing.Point(187, 97);
            this.cmbCiudadD.Name = "cmbCiudadD";
            this.cmbCiudadD.Size = new System.Drawing.Size(203, 27);
            this.cmbCiudadD.TabIndex = 1;
            // 
            // lstResultado
            // 
            this.lstResultado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lstResultado.FormattingEnabled = true;
            this.lstResultado.ItemHeight = 19;
            this.lstResultado.Location = new System.Drawing.Point(441, 18);
            this.lstResultado.Name = "lstResultado";
            this.lstResultado.Size = new System.Drawing.Size(579, 251);
            this.lstResultado.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ciudad de Inicio:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(149, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Ciudad de Destino:";
            // 
            // btnBFS
            // 
            this.btnBFS.Location = new System.Drawing.Point(26, 191);
            this.btnBFS.Name = "btnBFS";
            this.btnBFS.Size = new System.Drawing.Size(105, 44);
            this.btnBFS.TabIndex = 5;
            this.btnBFS.Text = "BFS";
            this.btnBFS.UseVisualStyleBackColor = true;
            this.btnBFS.Click += new System.EventHandler(this.btnBFS_Click);
            // 
            // btnDFS
            // 
            this.btnDFS.Location = new System.Drawing.Point(166, 191);
            this.btnDFS.Name = "btnDFS";
            this.btnDFS.Size = new System.Drawing.Size(105, 44);
            this.btnDFS.TabIndex = 6;
            this.btnDFS.Text = "DFS";
            this.btnDFS.UseVisualStyleBackColor = true;
            this.btnDFS.Click += new System.EventHandler(this.btnDFS_Click);
            // 
            // btnRutaCorta
            // 
            this.btnRutaCorta.Location = new System.Drawing.Point(97, 271);
            this.btnRutaCorta.Name = "btnRutaCorta";
            this.btnRutaCorta.Size = new System.Drawing.Size(134, 60);
            this.btnRutaCorta.TabIndex = 7;
            this.btnRutaCorta.Text = "Ruta más Corta";
            this.btnRutaCorta.UseVisualStyleBackColor = true;
            this.btnRutaCorta.Click += new System.EventHandler(this.btnRutaCorta_Click);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1175, 445);
            this.Controls.Add(this.tPCiudad);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form6";
            this.Text = "Red de Rutas";
            this.Load += new System.EventHandler(this.Form6_Load);
            this.tPCiudad.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tPConexion.ResumeLayout(false);
            this.tPConexion.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblCiudad;
        private System.Windows.Forms.TextBox txtCiudad;
        private System.Windows.Forms.TabControl tPCiudad;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tPConexion;
        private System.Windows.Forms.Button btnAgregarCiudad;
        private System.Windows.Forms.ListBox lstCiudades;
        private System.Windows.Forms.ListBox lstConexion;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.TextBox txtDistancia;
        private System.Windows.Forms.ComboBox cmbDestino;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.ComboBox cmbOrigen;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ListBox lstResultado;
        private System.Windows.Forms.ComboBox cmbCiudadD;
        private System.Windows.Forms.ComboBox cmbCiudadI;
        private System.Windows.Forms.Button btnRutaCorta;
        private System.Windows.Forms.Button btnDFS;
        private System.Windows.Forms.Button btnBFS;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}