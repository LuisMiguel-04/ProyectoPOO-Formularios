using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProyectoClasePOO.Clases;

namespace ProyectoClasePOO.Formularios
{
	public partial class FrmInformeCitas : Form
	{
		cConexion cn;
		SqlCommand cmd;
		SqlDataAdapter da;
		DataTable dt;
		public FrmInformeCitas()
		{
			InitializeComponent();
			cn = new cConexion();
		}

		private void FrmInformeCitas_Load(object sender, EventArgs e)
		{
			// Carga todas las citas al abrir
			SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tblCitas", cn.AbrirConexion());
			DataTable dt = new DataTable();
			da.Fill(dt);
			dtgCitas.DataSource = dt;
		}

		private void txtCedula_Leave(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtCedula.Text))
			{
				// Si se borra la cédula, mostrar todas las citas
				txtNombre.Clear();
				SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tblCitas", cn.AbrirConexion());
				DataTable dt = new DataTable();
				da.Fill(dt);
				dtgCitas.DataSource = dt;
				return;
			}

			// Buscar nombre del cliente
			SqlCommand cmd = new SqlCommand("SELECT nombre FROM tblCliente WHERE cedula = @cedula", cn.AbrirConexion());
			cmd.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
			SqlDataAdapter daCliente = new SqlDataAdapter(cmd);
			DataTable dtCliente = new DataTable();
			daCliente.Fill(dtCliente);

			if (dtCliente.Rows.Count > 0)
			{
				txtNombre.Text = dtCliente.Rows[0][0].ToString();

				// Filtrar citas por cédula del cliente
				SqlDataAdapter daCitas = new SqlDataAdapter(
					"SELECT * FROM tblCitas WHERE cedula = @cedula", cn.AbrirConexion());
				daCitas.SelectCommand.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
				DataTable dtCitas = new DataTable();
				daCitas.Fill(dtCitas);
				dtgCitas.DataSource = dtCitas;
			}
			else
			{
				MessageBox.Show("El cliente no existe.");
				txtNombre.Clear();
			}
		}
	}
}
