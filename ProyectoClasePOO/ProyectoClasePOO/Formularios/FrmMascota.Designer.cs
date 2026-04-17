namespace ProyectoClasePOO.Formularios
{
	partial class FrmMascota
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
			this.txtRaza = new System.Windows.Forms.TextBox();
			this.lblraza = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnGuardar = new System.Windows.Forms.Button();
			this.btnIngreso = new System.Windows.Forms.Button();
			this.btnModificacion = new System.Windows.Forms.Button();
			this.btnConsulta = new System.Windows.Forms.Button();
			this.btnRetiro = new System.Windows.Forms.Button();
			this.txtNombreP = new System.Windows.Forms.TextBox();
			this.txtCedula = new System.Windows.Forms.TextBox();
			this.lblEspecie = new System.Windows.Forms.Label();
			this.lblNombreM = new System.Windows.Forms.Label();
			this.lblNombreP = new System.Windows.Forms.Label();
			this.lblCedula = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.lblFechaN = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.cmbEspecie = new System.Windows.Forms.ComboBox();
			this.lblSexo = new System.Windows.Forms.Label();
			this.txtSexo = new System.Windows.Forms.TextBox();
			this.cmbNombreM = new System.Windows.Forms.ComboBox();
			this.dtpFecha = new System.Windows.Forms.DateTimePicker();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// txtRaza
			// 
			this.txtRaza.Enabled = false;
			this.txtRaza.Location = new System.Drawing.Point(147, 335);
			this.txtRaza.Multiline = true;
			this.txtRaza.Name = "txtRaza";
			this.txtRaza.Size = new System.Drawing.Size(166, 22);
			this.txtRaza.TabIndex = 68;
			// 
			// lblraza
			// 
			this.lblraza.AutoSize = true;
			this.lblraza.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.lblraza.Location = new System.Drawing.Point(36, 319);
			this.lblraza.Name = "lblraza";
			this.lblraza.Size = new System.Drawing.Size(87, 43);
			this.lblraza.TabIndex = 67;
			this.lblraza.Text = "Raza:";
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
			this.panel1.Location = new System.Drawing.Point(574, -57);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(299, 638);
			this.panel1.TabIndex = 66;
			// 
			// btnGuardar
			// 
			this.btnGuardar.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGuardar.Location = new System.Drawing.Point(91, 432);
			this.btnGuardar.Name = "btnGuardar";
			this.btnGuardar.Size = new System.Drawing.Size(141, 55);
			this.btnGuardar.TabIndex = 13;
			this.btnGuardar.Text = "Guardar";
			this.btnGuardar.UseVisualStyleBackColor = true;
			this.btnGuardar.Visible = false;
			this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
			// 
			// btnIngreso
			// 
			this.btnIngreso.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnIngreso.Location = new System.Drawing.Point(91, 92);
			this.btnIngreso.Name = "btnIngreso";
			this.btnIngreso.Size = new System.Drawing.Size(141, 51);
			this.btnIngreso.TabIndex = 9;
			this.btnIngreso.Text = "Ingreso";
			this.btnIngreso.UseVisualStyleBackColor = true;
			this.btnIngreso.Click += new System.EventHandler(this.btnIngreso_Click);
			// 
			// btnModificacion
			// 
			this.btnModificacion.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnModificacion.Location = new System.Drawing.Point(91, 175);
			this.btnModificacion.Name = "btnModificacion";
			this.btnModificacion.Size = new System.Drawing.Size(141, 63);
			this.btnModificacion.TabIndex = 10;
			this.btnModificacion.Text = "Modificacion";
			this.btnModificacion.UseVisualStyleBackColor = true;
			this.btnModificacion.Click += new System.EventHandler(this.btnModificacion_Click);
			// 
			// btnConsulta
			// 
			this.btnConsulta.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnConsulta.Location = new System.Drawing.Point(91, 255);
			this.btnConsulta.Name = "btnConsulta";
			this.btnConsulta.Size = new System.Drawing.Size(141, 56);
			this.btnConsulta.TabIndex = 11;
			this.btnConsulta.Text = "Consulta";
			this.btnConsulta.UseVisualStyleBackColor = true;
			this.btnConsulta.Click += new System.EventHandler(this.btnConsulta_Click);
			// 
			// btnRetiro
			// 
			this.btnRetiro.Font = new System.Drawing.Font("Segoe Print", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnRetiro.Location = new System.Drawing.Point(91, 343);
			this.btnRetiro.Name = "btnRetiro";
			this.btnRetiro.Size = new System.Drawing.Size(141, 52);
			this.btnRetiro.TabIndex = 12;
			this.btnRetiro.Text = "Retiro";
			this.btnRetiro.UseVisualStyleBackColor = true;
			this.btnRetiro.Click += new System.EventHandler(this.btnRetiro_Click);
			// 
			// txtNombreP
			// 
			this.txtNombreP.Enabled = false;
			this.txtNombreP.Location = new System.Drawing.Point(331, 163);
			this.txtNombreP.Multiline = true;
			this.txtNombreP.Name = "txtNombreP";
			this.txtNombreP.Size = new System.Drawing.Size(219, 24);
			this.txtNombreP.TabIndex = 59;
			// 
			// txtCedula
			// 
			this.txtCedula.Enabled = false;
			this.txtCedula.Location = new System.Drawing.Point(157, 101);
			this.txtCedula.Multiline = true;
			this.txtCedula.Name = "txtCedula";
			this.txtCedula.Size = new System.Drawing.Size(100, 20);
			this.txtCedula.TabIndex = 77;
			this.txtCedula.Leave += new System.EventHandler(this.txtCedula_Leave);
			// 
			// lblEspecie
			// 
			this.lblEspecie.AutoSize = true;
			this.lblEspecie.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.lblEspecie.Location = new System.Drawing.Point(36, 260);
			this.lblEspecie.Name = "lblEspecie";
			this.lblEspecie.Size = new System.Drawing.Size(116, 43);
			this.lblEspecie.TabIndex = 57;
			this.lblEspecie.Text = "Especie:";
			// 
			// lblNombreM
			// 
			this.lblNombreM.AutoSize = true;
			this.lblNombreM.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.lblNombreM.Location = new System.Drawing.Point(41, 203);
			this.lblNombreM.Name = "lblNombreM";
			this.lblNombreM.Size = new System.Drawing.Size(241, 43);
			this.lblNombreM.TabIndex = 56;
			this.lblNombreM.Text = "Nombre Mascota:";
			// 
			// lblNombreP
			// 
			this.lblNombreP.AutoSize = true;
			this.lblNombreP.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.lblNombreP.Location = new System.Drawing.Point(41, 147);
			this.lblNombreP.Name = "lblNombreP";
			this.lblNombreP.Size = new System.Drawing.Size(272, 43);
			this.lblNombreP.TabIndex = 55;
			this.lblNombreP.Text = "Nombre Propetario:";
			// 
			// lblCedula
			// 
			this.lblCedula.AutoSize = true;
			this.lblCedula.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.lblCedula.Location = new System.Drawing.Point(41, 85);
			this.lblCedula.Name = "lblCedula";
			this.lblCedula.Size = new System.Drawing.Size(110, 43);
			this.lblCedula.TabIndex = 54;
			this.lblCedula.Text = "Cedula:";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe Print", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(192, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(252, 47);
			this.label1.TabIndex = 53;
			this.label1.Text = "Registro Mascota";
			// 
			// lblFechaN
			// 
			this.lblFechaN.AutoSize = true;
			this.lblFechaN.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.lblFechaN.Location = new System.Drawing.Point(36, 406);
			this.lblFechaN.Name = "lblFechaN";
			this.lblFechaN.Size = new System.Drawing.Size(252, 43);
			this.lblFechaN.TabIndex = 69;
			this.lblFechaN.Text = "Fecha Nacimiento:";
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Segoe Print", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.Location = new System.Drawing.Point(324, 383);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(159, 36);
			this.label8.TabIndex = 71;
			this.label8.Text = "dd/mm/aaaa";
			// 
			// cmbEspecie
			// 
			this.cmbEspecie.Enabled = false;
			this.cmbEspecie.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cmbEspecie.FormattingEnabled = true;
			this.cmbEspecie.Location = new System.Drawing.Point(158, 276);
			this.cmbEspecie.Name = "cmbEspecie";
			this.cmbEspecie.Size = new System.Drawing.Size(228, 32);
			this.cmbEspecie.TabIndex = 73;
			// 
			// lblSexo
			// 
			this.lblSexo.AutoSize = true;
			this.lblSexo.Font = new System.Drawing.Font("Segoe Print", 18.25F);
			this.lblSexo.Location = new System.Drawing.Point(36, 478);
			this.lblSexo.Name = "lblSexo";
			this.lblSexo.Size = new System.Drawing.Size(82, 43);
			this.lblSexo.TabIndex = 74;
			this.lblSexo.Text = "Sexo:";
			this.lblSexo.Click += new System.EventHandler(this.label9_Click);
			// 
			// txtSexo
			// 
			this.txtSexo.Enabled = false;
			this.txtSexo.Location = new System.Drawing.Point(146, 494);
			this.txtSexo.Multiline = true;
			this.txtSexo.Name = "txtSexo";
			this.txtSexo.Size = new System.Drawing.Size(166, 22);
			this.txtSexo.TabIndex = 75;
			// 
			// cmbNombreM
			// 
			this.cmbNombreM.Enabled = false;
			this.cmbNombreM.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cmbNombreM.FormattingEnabled = true;
			this.cmbNombreM.Location = new System.Drawing.Point(322, 214);
			this.cmbNombreM.Name = "cmbNombreM";
			this.cmbNombreM.Size = new System.Drawing.Size(228, 32);
			this.cmbNombreM.TabIndex = 76;
			this.cmbNombreM.SelectedIndexChanged += new System.EventHandler(this.cmbNombreM_SelectedIndexChanged);
			// 
			// dtpFecha
			// 
			this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpFecha.Location = new System.Drawing.Point(309, 429);
			this.dtpFecha.Name = "dtpFecha";
			this.dtpFecha.Size = new System.Drawing.Size(200, 20);
			this.dtpFecha.TabIndex = 78;
			this.dtpFecha.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
			// 
			// FrmMascota
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(869, 580);
			this.Controls.Add(this.dtpFecha);
			this.Controls.Add(this.cmbNombreM);
			this.Controls.Add(this.txtSexo);
			this.Controls.Add(this.lblSexo);
			this.Controls.Add(this.cmbEspecie);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.lblFechaN);
			this.Controls.Add(this.txtRaza);
			this.Controls.Add(this.lblraza);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.txtNombreP);
			this.Controls.Add(this.txtCedula);
			this.Controls.Add(this.lblEspecie);
			this.Controls.Add(this.lblNombreM);
			this.Controls.Add(this.lblNombreP);
			this.Controls.Add(this.lblCedula);
			this.Controls.Add(this.label1);
			this.Name = "FrmMascota";
			this.Text = "FrmMascota";
			this.Leave += new System.EventHandler(this.FrmMascota_Leave);
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtRaza;
		private System.Windows.Forms.Label lblraza;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button btnGuardar;
		private System.Windows.Forms.Button btnIngreso;
		private System.Windows.Forms.Button btnModificacion;
		private System.Windows.Forms.Button btnConsulta;
		private System.Windows.Forms.Button btnRetiro;
		private System.Windows.Forms.TextBox txtNombreP;
		private System.Windows.Forms.TextBox txtCedula;
		private System.Windows.Forms.Label lblEspecie;
		private System.Windows.Forms.Label lblNombreM;
		private System.Windows.Forms.Label lblNombreP;
		private System.Windows.Forms.Label lblCedula;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lblFechaN;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.ComboBox cmbEspecie;
		private System.Windows.Forms.Label lblSexo;
		private System.Windows.Forms.TextBox txtSexo;
		private System.Windows.Forms.ComboBox cmbNombreM;
		private System.Windows.Forms.DateTimePicker dtpFecha;
	}
}