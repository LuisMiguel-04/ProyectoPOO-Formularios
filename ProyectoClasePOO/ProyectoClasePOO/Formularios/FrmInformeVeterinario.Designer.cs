namespace ProyectoClasePOO.Formularios
{
	partial class FrmInformeVeterinario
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
			this.lblTitulo = new System.Windows.Forms.Label();
			this.lblVeterinario = new System.Windows.Forms.Label();
			this.cmbVeterinario = new System.Windows.Forms.ComboBox();
			this.lblDesde = new System.Windows.Forms.Label();
			this.dtpDesde = new System.Windows.Forms.DateTimePicker();
			this.lblHasta = new System.Windows.Forms.Label();
			this.dtpHasta = new System.Windows.Forms.DateTimePicker();
			this.btnBuscar = new System.Windows.Forms.Button();
			this.dtgVeterinario = new System.Windows.Forms.DataGridView();
			((System.ComponentModel.ISupportInitialize)(this.dtgVeterinario)).BeginInit();
			this.SuspendLayout();
			// 
			// lblTitulo
			// 
			this.lblTitulo.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitulo.Location = new System.Drawing.Point(185, 31);
			this.lblTitulo.Name = "lblTitulo";
			this.lblTitulo.Size = new System.Drawing.Size(480, 35);
			this.lblTitulo.TabIndex = 9;
			this.lblTitulo.Text = "Informe de Citas por Veterinario";
			this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblVeterinario
			// 
			this.lblVeterinario.Font = new System.Drawing.Font("Mongolian Baiti", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblVeterinario.Location = new System.Drawing.Point(55, 86);
			this.lblVeterinario.Name = "lblVeterinario";
			this.lblVeterinario.Size = new System.Drawing.Size(110, 25);
			this.lblVeterinario.TabIndex = 10;
			this.lblVeterinario.Text = "Veterinario:";
			// 
			// cmbVeterinario
			// 
			this.cmbVeterinario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbVeterinario.Location = new System.Drawing.Point(175, 84);
			this.cmbVeterinario.Name = "cmbVeterinario";
			this.cmbVeterinario.Size = new System.Drawing.Size(280, 21);
			this.cmbVeterinario.TabIndex = 11;
			// 
			// lblDesde
			// 
			this.lblDesde.Font = new System.Drawing.Font("Mongolian Baiti", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDesde.Location = new System.Drawing.Point(59, 124);
			this.lblDesde.Name = "lblDesde";
			this.lblDesde.Size = new System.Drawing.Size(110, 25);
			this.lblDesde.TabIndex = 12;
			this.lblDesde.Text = "Desde:";
			// 
			// dtpDesde
			// 
			this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpDesde.Location = new System.Drawing.Point(175, 129);
			this.dtpDesde.Name = "dtpDesde";
			this.dtpDesde.Size = new System.Drawing.Size(180, 20);
			this.dtpDesde.TabIndex = 13;
			// 
			// lblHasta
			// 
			this.lblHasta.Font = new System.Drawing.Font("Mongolian Baiti", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblHasta.Location = new System.Drawing.Point(385, 131);
			this.lblHasta.Name = "lblHasta";
			this.lblHasta.Size = new System.Drawing.Size(60, 25);
			this.lblHasta.TabIndex = 14;
			this.lblHasta.Text = "Hasta:";
			// 
			// dtpHasta
			// 
			this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpHasta.Location = new System.Drawing.Point(455, 129);
			this.dtpHasta.Name = "dtpHasta";
			this.dtpHasta.Size = new System.Drawing.Size(180, 20);
			this.dtpHasta.TabIndex = 15;
			// 
			// btnBuscar
			// 
			this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnBuscar.Location = new System.Drawing.Point(675, 121);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(110, 35);
			this.btnBuscar.TabIndex = 16;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.UseVisualStyleBackColor = true;
			this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
			// 
			// dtgVeterinario
			// 
			this.dtgVeterinario.AllowUserToAddRows = false;
			this.dtgVeterinario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dtgVeterinario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dtgVeterinario.Location = new System.Drawing.Point(55, 181);
			this.dtgVeterinario.Name = "dtgVeterinario";
			this.dtgVeterinario.ReadOnly = true;
			this.dtgVeterinario.Size = new System.Drawing.Size(740, 250);
			this.dtgVeterinario.TabIndex = 17;
			// 
			// FrmInformeVeterinario
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(846, 475);
			this.Controls.Add(this.lblTitulo);
			this.Controls.Add(this.lblVeterinario);
			this.Controls.Add(this.cmbVeterinario);
			this.Controls.Add(this.lblDesde);
			this.Controls.Add(this.dtpDesde);
			this.Controls.Add(this.lblHasta);
			this.Controls.Add(this.dtpHasta);
			this.Controls.Add(this.btnBuscar);
			this.Controls.Add(this.dtgVeterinario);
			this.Name = "FrmInformeVeterinario";
			this.Text = "FrmInformeVeterinario";
			this.Load += new System.EventHandler(this.FrmInformeVeterinario_Load);
			((System.ComponentModel.ISupportInitialize)(this.dtgVeterinario)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.Label lblVeterinario;
		private System.Windows.Forms.ComboBox cmbVeterinario;
		private System.Windows.Forms.Label lblDesde;
		private System.Windows.Forms.DateTimePicker dtpDesde;
		private System.Windows.Forms.Label lblHasta;
		private System.Windows.Forms.DateTimePicker dtpHasta;
		private System.Windows.Forms.Button btnBuscar;
		private System.Windows.Forms.DataGridView dtgVeterinario;
	}
}