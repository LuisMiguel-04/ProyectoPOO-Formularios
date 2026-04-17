namespace ProyectoClasePOO.Formularios
{
	partial class FrmInformeIngreso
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
			this.label1 = new System.Windows.Forms.Label();
			this.dtgCliente = new System.Windows.Forms.DataGridView();
			((System.ComponentModel.ISupportInitialize)(this.dtgCliente)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(265, 83);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(222, 29);
			this.label1.TabIndex = 3;
			this.label1.Text = "Listado de clietnes";
			// 
			// dtgCliente
			// 
			this.dtgCliente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dtgCliente.Location = new System.Drawing.Point(160, 146);
			this.dtgCliente.Name = "dtgCliente";
			this.dtgCliente.Size = new System.Drawing.Size(481, 222);
			this.dtgCliente.TabIndex = 2;
			// 
			// FrmInfromeIngreso
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.dtgCliente);
			this.Name = "FrmInfromeIngreso";
			this.Text = "FrmInfromeIngreso";
			this.Load += new System.EventHandler(this.FrmInfromeIngreso_Load);
			((System.ComponentModel.ISupportInitialize)(this.dtgCliente)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dtgCliente;
	}
}