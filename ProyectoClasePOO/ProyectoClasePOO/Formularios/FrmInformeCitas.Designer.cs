namespace ProyectoClasePOO.Formularios
{
	partial class FrmInformeCitas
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
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.txtCedula = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.dtgCitas = new System.Windows.Forms.DataGridView();
			((System.ComponentModel.ISupportInitialize)(this.dtgCitas)).BeginInit();
			this.SuspendLayout();
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(548, 122);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(123, 20);
			this.txtNombre.TabIndex = 16;
			// 
			// txtCedula
			// 
			this.txtCedula.Location = new System.Drawing.Point(227, 122);
			this.txtCedula.Name = "txtCedula";
			this.txtCedula.Size = new System.Drawing.Size(123, 20);
			this.txtCedula.TabIndex = 15;
			this.txtCedula.Leave += new System.EventHandler(this.txtCedula_Leave);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(426, 113);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(102, 29);
			this.label4.TabIndex = 14;
			this.label4.Text = "Nombre";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(130, 113);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(91, 29);
			this.label3.TabIndex = 13;
			this.label3.Text = "Cedula";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(289, 38);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(188, 29);
			this.label1.TabIndex = 12;
			this.label1.Text = "Listado de citas";
			// 
			// dtgCitas
			// 
			this.dtgCitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dtgCitas.Location = new System.Drawing.Point(158, 191);
			this.dtgCitas.Name = "dtgCitas";
			this.dtgCitas.Size = new System.Drawing.Size(481, 222);
			this.dtgCitas.TabIndex = 11;
			// 
			// FrmInformeCitas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.txtCedula);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.dtgCitas);
			this.Name = "FrmInformeCitas";
			this.Text = "FrmInformeCitas";
			this.Load += new System.EventHandler(this.FrmInformeCitas_Load);
			((System.ComponentModel.ISupportInitialize)(this.dtgCitas)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox txtCedula;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dtgCitas;
	}
}