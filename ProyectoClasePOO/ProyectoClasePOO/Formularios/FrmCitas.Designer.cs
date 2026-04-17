namespace ProyectoClasePOO.Formularios
{
	partial class FrmCitas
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
			this.cmbDisponibilidad = new System.Windows.Forms.ComboBox();
			this.cmbMascota = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.chlHora = new System.Windows.Forms.CheckedListBox();
			this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnGuardar = new System.Windows.Forms.Button();
			this.btnIngreso = new System.Windows.Forms.Button();
			this.btnModificacion = new System.Windows.Forms.Button();
			this.btnConsulta = new System.Windows.Forms.Button();
			this.btnRetiro = new System.Windows.Forms.Button();
			this.label4 = new System.Windows.Forms.Label();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtCedula = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// cmbDisponibilidad
			// 
			this.cmbDisponibilidad.FormattingEnabled = true;
			this.cmbDisponibilidad.Location = new System.Drawing.Point(265, 486);
			this.cmbDisponibilidad.Name = "cmbDisponibilidad";
			this.cmbDisponibilidad.Size = new System.Drawing.Size(262, 21);
			this.cmbDisponibilidad.TabIndex = 49;
			// 
			// cmbMascota
			// 
			this.cmbMascota.FormattingEnabled = true;
			this.cmbMascota.Location = new System.Drawing.Point(212, 230);
			this.cmbMascota.Name = "cmbMascota";
			this.cmbMascota.Size = new System.Drawing.Size(262, 21);
			this.cmbMascota.TabIndex = 48;
			this.cmbMascota.SelectedIndexChanged += new System.EventHandler(this.cmbMascota_SelectedIndexChanged);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.label5.Location = new System.Drawing.Point(63, 470);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(196, 43);
			this.label5.TabIndex = 47;
			this.label5.Text = "Disponibilidad";
			// 
			// chlHora
			// 
			this.chlHora.FormattingEnabled = true;
			this.chlHora.Items.AddRange(new object[] {
            "7:00",
            "8:00",
            "9:00",
            "10:00",
            "11:00",
            "12:00",
            "1:00",
            "2:00",
            "3:00",
            "4:00",
            "5:00",
            "6:00",
            "7:00",
            "8:00",
            "9:00"});
			this.chlHora.Location = new System.Drawing.Point(398, 286);
			this.chlHora.Name = "chlHora";
			this.chlHora.Size = new System.Drawing.Size(73, 154);
			this.chlHora.TabIndex = 46;
			// 
			// monthCalendar1
			// 
			this.monthCalendar1.Location = new System.Drawing.Point(108, 278);
			this.monthCalendar1.Name = "monthCalendar1";
			this.monthCalendar1.TabIndex = 45;
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.btnGuardar);
			this.panel1.Controls.Add(this.btnIngreso);
			this.panel1.Controls.Add(this.btnModificacion);
			this.panel1.Controls.Add(this.btnConsulta);
			this.panel1.Controls.Add(this.btnRetiro);
			this.panel1.Location = new System.Drawing.Point(673, -2);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(293, 573);
			this.panel1.TabIndex = 44;
			// 
			// btnGuardar
			// 
			this.btnGuardar.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGuardar.Location = new System.Drawing.Point(92, 363);
			this.btnGuardar.Name = "btnGuardar";
			this.btnGuardar.Size = new System.Drawing.Size(114, 37);
			this.btnGuardar.TabIndex = 13;
			this.btnGuardar.Text = "Guardar";
			this.btnGuardar.UseVisualStyleBackColor = true;
			this.btnGuardar.Visible = false;
			this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
			// 
			// btnIngreso
			// 
			this.btnIngreso.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnIngreso.Location = new System.Drawing.Point(92, 124);
			this.btnIngreso.Name = "btnIngreso";
			this.btnIngreso.Size = new System.Drawing.Size(114, 37);
			this.btnIngreso.TabIndex = 9;
			this.btnIngreso.Text = "Ingreso";
			this.btnIngreso.UseVisualStyleBackColor = true;
			this.btnIngreso.Click += new System.EventHandler(this.btnIngreso_Click);
			// 
			// btnModificacion
			// 
			this.btnModificacion.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnModificacion.Location = new System.Drawing.Point(92, 180);
			this.btnModificacion.Name = "btnModificacion";
			this.btnModificacion.Size = new System.Drawing.Size(114, 37);
			this.btnModificacion.TabIndex = 10;
			this.btnModificacion.Text = "Modificacion";
			this.btnModificacion.UseVisualStyleBackColor = true;
			this.btnModificacion.Click += new System.EventHandler(this.btnModificacion_Click);
			// 
			// btnConsulta
			// 
			this.btnConsulta.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnConsulta.Location = new System.Drawing.Point(92, 242);
			this.btnConsulta.Name = "btnConsulta";
			this.btnConsulta.Size = new System.Drawing.Size(114, 37);
			this.btnConsulta.TabIndex = 11;
			this.btnConsulta.Text = "Consulta";
			this.btnConsulta.UseVisualStyleBackColor = true;
			this.btnConsulta.Click += new System.EventHandler(this.btnConsulta_Click);
			// 
			// btnRetiro
			// 
			this.btnRetiro.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRetiro.Location = new System.Drawing.Point(92, 303);
			this.btnRetiro.Name = "btnRetiro";
			this.btnRetiro.Size = new System.Drawing.Size(114, 37);
			this.btnRetiro.TabIndex = 12;
			this.btnRetiro.Text = "Retiro";
			this.btnRetiro.UseVisualStyleBackColor = true;
			this.btnRetiro.Click += new System.EventHandler(this.btnRetiro_Click);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.label4.Location = new System.Drawing.Point(63, 214);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(123, 43);
			this.label4.TabIndex = 43;
			this.label4.Text = "Mascota";
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(212, 160);
			this.txtNombre.Multiline = true;
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(262, 24);
			this.txtNombre.TabIndex = 42;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.label3.Location = new System.Drawing.Point(63, 144);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(127, 43);
			this.label3.TabIndex = 41;
			this.label3.Text = "Nombre:";
			// 
			// txtCedula
			// 
			this.txtCedula.Location = new System.Drawing.Point(212, 100);
			this.txtCedula.Multiline = true;
			this.txtCedula.Name = "txtCedula";
			this.txtCedula.Size = new System.Drawing.Size(178, 21);
			this.txtCedula.TabIndex = 40;
			this.txtCedula.Leave += new System.EventHandler(this.txtCedula_Leave);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.label2.Location = new System.Drawing.Point(75, 87);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(110, 43);
			this.label2.TabIndex = 39;
			this.label2.Text = "Cedula:";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe Print", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(271, 35);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(114, 47);
			this.label1.TabIndex = 38;
			this.label1.Text = "Cliente";
			// 
			// FrmCitas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(963, 569);
			this.Controls.Add(this.cmbDisponibilidad);
			this.Controls.Add(this.cmbMascota);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.chlHora);
			this.Controls.Add(this.monthCalendar1);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtCedula);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "FrmCitas";
			this.Text = "FrmCitas";
			this.Load += new System.EventHandler(this.FrmCitas_Load);
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.ComboBox cmbDisponibilidad;
		private System.Windows.Forms.ComboBox cmbMascota;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.CheckedListBox chlHora;
		private System.Windows.Forms.MonthCalendar monthCalendar1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button btnGuardar;
		private System.Windows.Forms.Button btnIngreso;
		private System.Windows.Forms.Button btnModificacion;
		private System.Windows.Forms.Button btnConsulta;
		private System.Windows.Forms.Button btnRetiro;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtCedula;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}