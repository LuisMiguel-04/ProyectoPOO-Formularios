namespace ProyectoClasePOO.Formularios
{
	partial class FrmInformeOrden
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
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.dtgOrden = new System.Windows.Forms.DataGridView();
			((System.ComponentModel.ISupportInitialize)(this.dtgOrden)).BeginInit();
			this.SuspendLayout();
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(538, 125);
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(123, 20);
			this.txtNombre.TabIndex = 13;
			// 
			// txtCedula
			// 
			this.txtCedula.Location = new System.Drawing.Point(217, 125);
			this.txtCedula.Name = "txtCedula";
			this.txtCedula.Size = new System.Drawing.Size(123, 20);
			this.txtCedula.TabIndex = 12;
			this.txtCedula.Leave += new System.EventHandler(this.txtCedula_Leave);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(416, 116);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(102, 29);
			this.label4.TabIndex = 11;
			this.label4.Text = "Nombre";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(120, 116);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(91, 29);
			this.label3.TabIndex = 9;
			this.label3.Text = "Cedula";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(305, 234);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(0, 29);
			this.label2.TabIndex = 10;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(229, 50);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(362, 29);
			this.label1.TabIndex = 8;
			this.label1.Text = "Listado de ordenens por cliente";
			// 
			// dtgOrden
			// 
			this.dtgOrden.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dtgOrden.Location = new System.Drawing.Point(165, 167);
			this.dtgOrden.Name = "dtgOrden";
			this.dtgOrden.Size = new System.Drawing.Size(481, 222);
			this.dtgOrden.TabIndex = 7;
			// 
			// FrmInformeOrden
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.txtCedula);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.dtgOrden);
			this.Name = "FrmInformeOrden";
			this.Text = "FrmInformeOrden";
			this.Load += new System.EventHandler(this.FrmInformeOrden_Load);
			((System.ComponentModel.ISupportInitialize)(this.dtgOrden)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox txtCedula;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dtgOrden;
	}
}