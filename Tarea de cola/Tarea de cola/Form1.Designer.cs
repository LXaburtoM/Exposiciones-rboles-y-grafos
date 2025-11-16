namespace Tarea_de_cola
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabArbol = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnCalcularNivel = new System.Windows.Forms.Button();
            this.btnContarNodos = new System.Windows.Forms.Button();
            this.btnRecorrer = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.tbResultadoRecorrido = new System.Windows.Forms.TextBox();
            this.tbNombreNodo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tvArbol = new System.Windows.Forms.TreeView();
            this.tabGrafo = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tbInfoGrafo = new System.Windows.Forms.TextBox();
            this.btnValidarConexidad = new System.Windows.Forms.Button();
            this.btnMostrarConexiones = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnCalcularRuta = new System.Windows.Forms.Button();
            this.lblResultadoRuta = new System.Windows.Forms.Label();
            this.cbDestino = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbOrigen = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnAgregarRuta = new System.Windows.Forms.Button();
            this.tbDistanciaRuta = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbRutaDestino = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbRutaOrigen = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAgregarEdificio = new System.Windows.Forms.Button();
            this.tbNombreEdificio = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabArbol.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabGrafo.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabArbol);
            this.tabControl1.Controls.Add(this.tabGrafo);
            this.tabControl1.Location = new System.Drawing.Point(51, 24);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(556, 400);
            this.tabControl1.TabIndex = 0;
            // 
            // tabArbol
            // 
            this.tabArbol.Controls.Add(this.groupBox1);
            this.tabArbol.Controls.Add(this.tvArbol);
            this.tabArbol.Location = new System.Drawing.Point(4, 22);
            this.tabArbol.Name = "tabArbol";
            this.tabArbol.Padding = new System.Windows.Forms.Padding(3);
            this.tabArbol.Size = new System.Drawing.Size(548, 374);
            this.tabArbol.TabIndex = 0;
            this.tabArbol.Text = "🌲 Árbol";
            this.tabArbol.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAgregar);
            this.groupBox1.Controls.Add(this.btnCalcularNivel);
            this.groupBox1.Controls.Add(this.btnContarNodos);
            this.groupBox1.Controls.Add(this.btnRecorrer);
            this.groupBox1.Controls.Add(this.btnBuscar);
            this.groupBox1.Controls.Add(this.tbResultadoRecorrido);
            this.groupBox1.Controls.Add(this.tbNombreNodo);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(234, 18);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(269, 315);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Operaciones";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(173, 37);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 9;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnCalcularNivel
            // 
            this.btnCalcularNivel.Location = new System.Drawing.Point(9, 176);
            this.btnCalcularNivel.Name = "btnCalcularNivel";
            this.btnCalcularNivel.Size = new System.Drawing.Size(86, 23);
            this.btnCalcularNivel.TabIndex = 8;
            this.btnCalcularNivel.Text = "Calcular Nivel";
            this.btnCalcularNivel.UseVisualStyleBackColor = true;
            this.btnCalcularNivel.Click += new System.EventHandler(this.btnCalcularNivel_Click);
            // 
            // btnContarNodos
            // 
            this.btnContarNodos.Location = new System.Drawing.Point(19, 137);
            this.btnContarNodos.Name = "btnContarNodos";
            this.btnContarNodos.Size = new System.Drawing.Size(75, 23);
            this.btnContarNodos.TabIndex = 7;
            this.btnContarNodos.Text = "Contar";
            this.btnContarNodos.UseVisualStyleBackColor = true;
            this.btnContarNodos.Click += new System.EventHandler(this.btnContarNodos_Click);
            // 
            // btnRecorrer
            // 
            this.btnRecorrer.Location = new System.Drawing.Point(19, 96);
            this.btnRecorrer.Name = "btnRecorrer";
            this.btnRecorrer.Size = new System.Drawing.Size(75, 23);
            this.btnRecorrer.TabIndex = 6;
            this.btnRecorrer.Text = "Recorrer";
            this.btnRecorrer.UseVisualStyleBackColor = true;
            this.btnRecorrer.Click += new System.EventHandler(this.btnRecorrer_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(173, 67);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 5;
            this.btnBuscar.Text = "Buscar Nodo";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // tbResultadoRecorrido
            // 
            this.tbResultadoRecorrido.Location = new System.Drawing.Point(19, 258);
            this.tbResultadoRecorrido.Multiline = true;
            this.tbResultadoRecorrido.Name = "tbResultadoRecorrido";
            this.tbResultadoRecorrido.ReadOnly = true;
            this.tbResultadoRecorrido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbResultadoRecorrido.Size = new System.Drawing.Size(207, 26);
            this.tbResultadoRecorrido.TabIndex = 3;
            // 
            // tbNombreNodo
            // 
            this.tbNombreNodo.Location = new System.Drawing.Point(6, 58);
            this.tbNombreNodo.Name = "tbNombreNodo";
            this.tbNombreNodo.Size = new System.Drawing.Size(152, 20);
            this.tbNombreNodo.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 233);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Resultado:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre:";
            // 
            // tvArbol
            // 
            this.tvArbol.Location = new System.Drawing.Point(6, 18);
            this.tvArbol.Name = "tvArbol";
            this.tvArbol.Size = new System.Drawing.Size(207, 315);
            this.tvArbol.TabIndex = 0;
            this.tvArbol.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tvArbol_MouseDown);
            // 
            // tabGrafo
            // 
            this.tabGrafo.Controls.Add(this.groupBox4);
            this.tabGrafo.Controls.Add(this.groupBox3);
            this.tabGrafo.Controls.Add(this.groupBox2);
            this.tabGrafo.Location = new System.Drawing.Point(4, 22);
            this.tabGrafo.Name = "tabGrafo";
            this.tabGrafo.Padding = new System.Windows.Forms.Padding(3);
            this.tabGrafo.Size = new System.Drawing.Size(548, 374);
            this.tabGrafo.TabIndex = 1;
            this.tabGrafo.Text = "Grafo";
            this.tabGrafo.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tbInfoGrafo);
            this.groupBox4.Controls.Add(this.btnValidarConexidad);
            this.groupBox4.Controls.Add(this.btnMostrarConexiones);
            this.groupBox4.Location = new System.Drawing.Point(265, 163);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(256, 184);
            this.groupBox4.TabIndex = 2;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Información del Grafo";
            // 
            // tbInfoGrafo
            // 
            this.tbInfoGrafo.Location = new System.Drawing.Point(10, 49);
            this.tbInfoGrafo.Multiline = true;
            this.tbInfoGrafo.Name = "tbInfoGrafo";
            this.tbInfoGrafo.ReadOnly = true;
            this.tbInfoGrafo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbInfoGrafo.Size = new System.Drawing.Size(240, 129);
            this.tbInfoGrafo.TabIndex = 2;
            // 
            // btnValidarConexidad
            // 
            this.btnValidarConexidad.Location = new System.Drawing.Point(127, 20);
            this.btnValidarConexidad.Name = "btnValidarConexidad";
            this.btnValidarConexidad.Size = new System.Drawing.Size(123, 23);
            this.btnValidarConexidad.TabIndex = 1;
            this.btnValidarConexidad.Text = "Validar Conexidad";
            this.btnValidarConexidad.UseVisualStyleBackColor = true;
            this.btnValidarConexidad.Click += new System.EventHandler(this.btnValidarConexidad_Click);
            // 
            // btnMostrarConexiones
            // 
            this.btnMostrarConexiones.Location = new System.Drawing.Point(6, 20);
            this.btnMostrarConexiones.Name = "btnMostrarConexiones";
            this.btnMostrarConexiones.Size = new System.Drawing.Size(115, 23);
            this.btnMostrarConexiones.TabIndex = 0;
            this.btnMostrarConexiones.Text = "Mostrar Conexiones";
            this.btnMostrarConexiones.UseVisualStyleBackColor = true;
            this.btnMostrarConexiones.Click += new System.EventHandler(this.btnMostrarConexiones_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnCalcularRuta);
            this.groupBox3.Controls.Add(this.lblResultadoRuta);
            this.groupBox3.Controls.Add(this.cbDestino);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.cbOrigen);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Location = new System.Drawing.Point(265, 15);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(256, 142);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Calcular Ruta Más Corta";
            // 
            // btnCalcularRuta
            // 
            this.btnCalcularRuta.Location = new System.Drawing.Point(148, 108);
            this.btnCalcularRuta.Name = "btnCalcularRuta";
            this.btnCalcularRuta.Size = new System.Drawing.Size(75, 23);
            this.btnCalcularRuta.TabIndex = 5;
            this.btnCalcularRuta.Text = "Calcular ruta";
            this.btnCalcularRuta.UseVisualStyleBackColor = true;
            this.btnCalcularRuta.Click += new System.EventHandler(this.btnCalcularRuta_Click);
            // 
            // lblResultadoRuta
            // 
            this.lblResultadoRuta.AutoSize = true;
            this.lblResultadoRuta.Location = new System.Drawing.Point(5, 118);
            this.lblResultadoRuta.Name = "lblResultadoRuta";
            this.lblResultadoRuta.Size = new System.Drawing.Size(62, 13);
            this.lblResultadoRuta.TabIndex = 4;
            this.lblResultadoRuta.Text = "Redualtado";
            // 
            // cbDestino
            // 
            this.cbDestino.FormattingEnabled = true;
            this.cbDestino.Location = new System.Drawing.Point(6, 82);
            this.cbDestino.Name = "cbDestino";
            this.cbDestino.Size = new System.Drawing.Size(159, 21);
            this.cbDestino.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 66);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 2;
            this.label8.Text = "Destino";
            // 
            // cbOrigen
            // 
            this.cbOrigen.FormattingEnabled = true;
            this.cbOrigen.Location = new System.Drawing.Point(6, 36);
            this.cbOrigen.Name = "cbOrigen";
            this.cbOrigen.Size = new System.Drawing.Size(163, 21);
            this.cbOrigen.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(38, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Origen";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnAgregarRuta);
            this.groupBox2.Controls.Add(this.tbDistanciaRuta);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cbRutaDestino);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.cbRutaOrigen);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.btnAgregarEdificio);
            this.groupBox2.Controls.Add(this.tbNombreEdificio);
            this.groupBox2.Location = new System.Drawing.Point(9, 97);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(250, 250);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Construir Grafo";
            // 
            // btnAgregarRuta
            // 
            this.btnAgregarRuta.Location = new System.Drawing.Point(116, 224);
            this.btnAgregarRuta.Name = "btnAgregarRuta";
            this.btnAgregarRuta.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarRuta.TabIndex = 9;
            this.btnAgregarRuta.Text = "Distacia";
            this.btnAgregarRuta.UseVisualStyleBackColor = true;
            this.btnAgregarRuta.Click += new System.EventHandler(this.btnAgregarRuta_Click);
            // 
            // tbDistanciaRuta
            // 
            this.tbDistanciaRuta.Location = new System.Drawing.Point(10, 224);
            this.tbDistanciaRuta.Name = "tbDistanciaRuta";
            this.tbDistanciaRuta.Size = new System.Drawing.Size(100, 20);
            this.tbDistanciaRuta.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 204);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Distancia (m)";
            // 
            // cbRutaDestino
            // 
            this.cbRutaDestino.FormattingEnabled = true;
            this.cbRutaDestino.Location = new System.Drawing.Point(6, 165);
            this.cbRutaDestino.Name = "cbRutaDestino";
            this.cbRutaDestino.Size = new System.Drawing.Size(145, 21);
            this.cbRutaDestino.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Conectar Destino";
            // 
            // cbRutaOrigen
            // 
            this.cbRutaOrigen.FormattingEnabled = true;
            this.cbRutaOrigen.Location = new System.Drawing.Point(6, 102);
            this.cbRutaOrigen.Name = "cbRutaOrigen";
            this.cbRutaOrigen.Size = new System.Drawing.Size(145, 21);
            this.cbRutaOrigen.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Conectar Origen:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nombre Edificio";
            // 
            // btnAgregarEdificio
            // 
            this.btnAgregarEdificio.Location = new System.Drawing.Point(157, 34);
            this.btnAgregarEdificio.Name = "btnAgregarEdificio";
            this.btnAgregarEdificio.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarEdificio.TabIndex = 1;
            this.btnAgregarEdificio.Text = "Agregar";
            this.btnAgregarEdificio.UseVisualStyleBackColor = true;
            this.btnAgregarEdificio.Click += new System.EventHandler(this.btnAgregarEdificio_Click);
            // 
            // tbNombreEdificio
            // 
            this.tbNombreEdificio.Location = new System.Drawing.Point(6, 36);
            this.tbNombreEdificio.Name = "tbNombreEdificio";
            this.tbNombreEdificio.Size = new System.Drawing.Size(145, 20);
            this.tbNombreEdificio.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Bisque;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabArbol.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabGrafo.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabArbol;
        private System.Windows.Forms.TabPage tabGrafo;
        private System.Windows.Forms.TreeView tvArbol;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbResultadoRecorrido;
        private System.Windows.Forms.TextBox tbNombreNodo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCalcularNivel;
        private System.Windows.Forms.Button btnContarNodos;
        private System.Windows.Forms.Button btnRecorrer;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnAgregarRuta;
        private System.Windows.Forms.TextBox tbDistanciaRuta;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbRutaDestino;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbRutaOrigen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAgregarEdificio;
        private System.Windows.Forms.TextBox tbNombreEdificio;
        private System.Windows.Forms.TextBox tbInfoGrafo;
        private System.Windows.Forms.Button btnValidarConexidad;
        private System.Windows.Forms.Button btnMostrarConexiones;
        private System.Windows.Forms.Label lblResultadoRuta;
        private System.Windows.Forms.ComboBox cbDestino;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbOrigen;
        private System.Windows.Forms.Button btnCalcularRuta;
        private System.Windows.Forms.Button btnAgregar;
    }
}

