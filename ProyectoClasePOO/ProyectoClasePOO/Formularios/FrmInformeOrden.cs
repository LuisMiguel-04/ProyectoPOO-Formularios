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
	public partial class FrmInformeOrden : Form
	{
		cConexion cn;
		SqlCommand cmd;
		SqlDataAdapter da, dax;
		DataTable dt;
		public FrmInformeOrden()
		{
			InitializeComponent();
			cn = new cConexion();
		}

		private void FrmInformeOrden_Load(object sender, EventArgs e)
		{
			// Carga todas las órdenes al abrir el formulario
			SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tblOrden", cn.AbrirConexion());
			DataTable dt = new DataTable();
			da.Fill(dt);
			dtgOrden.DataSource = dt;
		}

		private void txtCedula_Leave(object sender, EventArgs e)
		{
			SqlCommand cmd = new SqlCommand("select nombre from tblCliente where cedula ='" + txtCedula.Text + "'", cn.AbrirConexion());
			SqlDataAdapter da = new SqlDataAdapter(cmd);
			DataTable dt = new DataTable();
			da.Fill(dt);
			if (dt.Rows.Count != 0)
			{
				txtNombre.Text = dt.Rows[0][0].ToString();
				SqlDataAdapter dax = new SqlDataAdapter("SELECT * FROM tblOrden where cedula='" + txtCedula.Text + "'", cn.AbrirConexion());
				DataTable dtx = new DataTable();
				dax.Fill(dtx);
				dtgOrden.DataSource = dtx;
			}
		}

		


	}
}
