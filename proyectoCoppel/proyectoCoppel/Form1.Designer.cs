using System;
using System.Windows.Forms;

namespace proyectoCoppel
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
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.groupbox = new System.Windows.Forms.GroupBox();
            this.rdbVespertino = new System.Windows.Forms.RadioButton();
            this.rdbMatutino = new System.Windows.Forms.RadioButton();
            this.listEstados = new System.Windows.Forms.ListBox();
            this.textDireccion = new System.Windows.Forms.TextBox();
            this.textFecha = new System.Windows.Forms.TextBox();
            this.textNombre = new System.Windows.Forms.TextBox();
            this.Direccion = new System.Windows.Forms.Label();
            this.Fecha = new System.Windows.Forms.Label();
            this.Nombre = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupbox.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnGuardar);
            this.groupBox1.Controls.Add(this.groupbox);
            this.groupBox1.Controls.Add(this.listEstados);
            this.groupBox1.Controls.Add(this.textDireccion);
            this.groupBox1.Controls.Add(this.textFecha);
            this.groupBox1.Controls.Add(this.textNombre);
            this.groupBox1.Controls.Add(this.Direccion);
            this.groupBox1.Controls.Add(this.Fecha);
            this.groupBox1.Controls.Add(this.Nombre);
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(748, 324);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos del Alumno";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(573, 245);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupbox
            // 
            this.groupbox.Controls.Add(this.rdbVespertino);
            this.groupbox.Controls.Add(this.rdbMatutino);
            this.groupbox.Location = new System.Drawing.Point(544, 29);
            this.groupbox.Name = "groupbox";
            this.groupbox.Size = new System.Drawing.Size(200, 100);
            this.groupbox.TabIndex = 7;
            this.groupbox.TabStop = false;
            this.groupbox.Text = "Horario";
            // 
            // rdbVespertino
            // 
            this.rdbVespertino.AutoSize = true;
            this.rdbVespertino.Location = new System.Drawing.Point(29, 59);
            this.rdbVespertino.Name = "rdbVespertino";
            this.rdbVespertino.Size = new System.Drawing.Size(75, 17);
            this.rdbVespertino.TabIndex = 1;
            this.rdbVespertino.TabStop = true;
            this.rdbVespertino.Text = "Vespertino";
            this.rdbVespertino.UseVisualStyleBackColor = true;
            // 
            // rdbMatutino
            // 
            this.rdbMatutino.AutoSize = true;
            this.rdbMatutino.Location = new System.Drawing.Point(29, 29);
            this.rdbMatutino.Name = "rdbMatutino";
            this.rdbMatutino.Size = new System.Drawing.Size(66, 17);
            this.rdbMatutino.TabIndex = 0;
            this.rdbMatutino.TabStop = true;
            this.rdbMatutino.Text = "Matutino";
            this.rdbMatutino.UseVisualStyleBackColor = true;
            // 
            // listEstados
            // 
            this.listEstados.FormattingEnabled = true;
            this.listEstados.Items.AddRange(new object[] {
            "Aguascalientes",
            "Baja California",
            "Baja California Sur",
            "Campeche",
            "Chiapas",
            "Chihuahua",
            "Ciudad de México",
            "Coahuila",
            "Colima",
            "Durango",
            "Estado de México",
            "Guanajuato",
            "Guerrero",
            "Hidalgo",
            "Jalisco",
            "Michoacán",
            "Morelos",
            "Nayarit",
            "Nuevo León",
            "Oaxaca",
            "Puebla",
            "Querétaro",
            "Quintana Roo",
            "San Luis Potosí",
            "Sinaloa",
            "Sonora",
            "Tabasco",
            "Tamaulipas",
            "Tlaxcala",
            "Veracruz",
            "Yucatán",
            "Zacatecas"});
            this.listEstados.Location = new System.Drawing.Point(6, 185);
            this.listEstados.Name = "listEstados";
            this.listEstados.Size = new System.Drawing.Size(120, 95);
            this.listEstados.TabIndex = 6;
            // 
            // textDireccion
            // 
            this.textDireccion.Location = new System.Drawing.Point(217, 142);
            this.textDireccion.Name = "textDireccion";
            this.textDireccion.Size = new System.Drawing.Size(145, 20);
            this.textDireccion.TabIndex = 5;
            // 
            // textFecha
            // 
            this.textFecha.Location = new System.Drawing.Point(217, 81);
            this.textFecha.Name = "textFecha";
            this.textFecha.Size = new System.Drawing.Size(145, 20);
            this.textFecha.TabIndex = 4;
            // 
            // textNombre
            // 
            this.textNombre.Location = new System.Drawing.Point(217, 21);
            this.textNombre.Name = "textNombre";
            this.textNombre.Size = new System.Drawing.Size(145, 20);
            this.textNombre.TabIndex = 3;
            this.textNombre.TextChanged += new System.EventHandler(this.textnNombre_TextChanged);
            // 
            // Direccion
            // 
            this.Direccion.AutoSize = true;
            this.Direccion.Location = new System.Drawing.Point(6, 149);
            this.Direccion.Name = "Direccion";
            this.Direccion.Size = new System.Drawing.Size(52, 13);
            this.Direccion.TabIndex = 2;
            this.Direccion.Text = "Direccion";
            this.Direccion.Click += new System.EventHandler(this.label3_Click);
            // 
            // Fecha
            // 
            this.Fecha.AutoSize = true;
            this.Fecha.Location = new System.Drawing.Point(6, 88);
            this.Fecha.Name = "Fecha";
            this.Fecha.Size = new System.Drawing.Size(108, 13);
            this.Fecha.TabIndex = 1;
            this.Fecha.Text = "Fecha de Nacimiento";
            // 
            // Nombre
            // 
            this.Nombre.AutoSize = true;
            this.Nombre.Location = new System.Drawing.Point(6, 29);
            this.Nombre.Name = "Nombre";
            this.Nombre.Size = new System.Drawing.Size(91, 13);
            this.Nombre.TabIndex = 0;
            this.Nombre.Text = "Nombre Completo";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Expediente del alumno";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupbox.ResumeLayout(false);
            this.groupbox.PerformLayout();
            this.ResumeLayout(false);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Obtener los valores de las cajas de texto
            string nombre = Nombre.Text;
            string fecha = Fecha.Text;
            string direccion = Direccion.Text;

            // 2. Obtener el estado seleccionado (con validación para que no falle si está vacío)
            string estado = "";
            if (listEstados.SelectedItem != null)
            {
                estado = listEstados.SelectedItem.ToString();
            }
            else
            {
                estado = "Sin estado";
            }

            // 3. Obtener el horario de los radio buttons
            string horario = "No definido";
            if (rdbMatutino.Checked) horario = "Matutino";
            if (rdbVespertino.Checked) horario = "Vespertino";

            // 4. Mostrar el mensaje final
            var dialogResult = MessageBox.Show("¡Expediente Guardado Correctamente!\n\n");
        }
        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label Fecha;
        private System.Windows.Forms.Label Nombre;
        private System.Windows.Forms.Label Direccion;
        private System.Windows.Forms.TextBox textDireccion;
        private System.Windows.Forms.TextBox textFecha;
        private System.Windows.Forms.TextBox textNombre;
        private System.Windows.Forms.ListBox listEstados;
        private System.Windows.Forms.GroupBox groupbox;
        private System.Windows.Forms.RadioButton rdbVespertino;
        private System.Windows.Forms.RadioButton rdbMatutino;
        private System.Windows.Forms.Button btnGuardar;
    }
}

