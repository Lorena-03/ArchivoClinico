namespace ArchivoClinico
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvPacientes = new DataGridView();
            btnAgregar = new Button();
            btnAbrir = new Button();
            btnBuscar = new Button();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            txtHabitacion = new TextBox();
            txtBuscar = new TextBox();
            txtEdad = new TextBox();
            txtNombre = new TextBox();
            cmbTipoArchivo = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dtpEntrada = new DateTimePicker();
            dtpSalida = new DateTimePicker();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            SuspendLayout();
            // 
            // dgvPacientes
            // 
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPacientes.Location = new Point(47, 181);
            dgvPacientes.MultiSelect = false;
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.RowHeadersWidth = 62;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.Size = new Size(793, 385);
            dgvPacientes.TabIndex = 0;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(941, 199);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(112, 34);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(941, 258);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(112, 34);
            btnAbrir.TabIndex = 2;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(941, 318);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(112, 34);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(941, 375);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(112, 34);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(941, 441);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(112, 34);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(941, 498);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(112, 34);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(203, 92);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(282, 31);
            txtHabitacion.TabIndex = 7;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(203, 129);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(282, 31);
            txtBuscar.TabIndex = 8;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(203, 55);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(282, 31);
            txtEdad.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(203, 12);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(282, 31);
            txtNombre.TabIndex = 10;
            // 
            // cmbTipoArchivo
            // 
            cmbTipoArchivo.FormattingEnabled = true;
            cmbTipoArchivo.Location = new Point(1144, 36);
            cmbTipoArchivo.Name = "cmbTipoArchivo";
            cmbTipoArchivo.Size = new Size(182, 33);
            cmbTipoArchivo.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(89, 15);
            label1.Name = "label1";
            label1.Size = new Size(78, 25);
            label1.TabIndex = 12;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(89, 55);
            label2.Name = "label2";
            label2.Size = new Size(52, 25);
            label2.TabIndex = 13;
            label2.Text = "Edad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(89, 98);
            label3.Name = "label3";
            label3.Size = new Size(97, 25);
            label3.TabIndex = 14;
            label3.Text = "Habitacion";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(89, 135);
            label4.Name = "label4";
            label4.Size = new Size(63, 25);
            label4.TabIndex = 15;
            label4.Text = "Buscar";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1050, 42);
            label5.Name = "label5";
            label5.Size = new Size(72, 25);
            label5.TabIndex = 16;
            label5.Text = "Archivo";
            // 
            // dtpEntrada
            // 
            dtpEntrada.Format = DateTimePickerFormat.Short;
            dtpEntrada.Location = new Point(650, 38);
            dtpEntrada.Name = "dtpEntrada";
            dtpEntrada.Size = new Size(300, 31);
            dtpEntrada.TabIndex = 17;
            // 
            // dtpSalida
            // 
            dtpSalida.Format = DateTimePickerFormat.Short;
            dtpSalida.Location = new Point(650, 98);
            dtpSalida.Name = "dtpSalida";
            dtpSalida.Size = new Size(300, 31);
            dtpSalida.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(553, 44);
            label6.Name = "label6";
            label6.Size = new Size(72, 25);
            label6.TabIndex = 19;
            label6.Text = "Entrada";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(553, 103);
            label7.Name = "label7";
            label7.Size = new Size(59, 25);
            label7.TabIndex = 20;
            label7.Text = "Salida";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 589);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dtpSalida);
            Controls.Add(dtpEntrada);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbTipoArchivo);
            Controls.Add(txtNombre);
            Controls.Add(txtEdad);
            Controls.Add(txtBuscar);
            Controls.Add(txtHabitacion);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnBuscar);
            Controls.Add(btnAbrir);
            Controls.Add(btnAgregar);
            Controls.Add(dgvPacientes);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPacientes;
        private Button btnAgregar;
        private Button btnAbrir;
        private Button btnBuscar;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private TextBox txtHabitacion;
        private TextBox txtBuscar;
        private TextBox txtEdad;
        private TextBox txtNombre;
        private ComboBox cmbTipoArchivo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpEntrada;
        private DateTimePicker dtpSalida;
        private Label label6;
        private Label label7;
    }
}
