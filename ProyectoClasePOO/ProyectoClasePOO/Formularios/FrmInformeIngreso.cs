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
	public partial class FrmInformeIngreso : Form
	{
		cConexion cn;
		SqlCommand cmd;
		SqlDataAdapter da;
		DataTable dt;
		public FrmInformeIngreso()
		{
			InitializeComponent();
			cn = new cConexion();
		}

		private void FrmInfromeIngreso_Load(object sender, EventArgs e)
		{
			SqlDataAdapter da = new SqlDataAdapter("SELECT cedula AS [Cédula], nombre AS [Nombre], " +
		"telefono AS [Teléfono], direccion AS [Dirección] " +
		"FROM tblCliente ORDER BY nombre", cn.AbrirConexion());
			DataTable dt = new DataTable();
			da.Fill(dt);
			dtgCliente.DataSource = dt;
		}
	}
}
