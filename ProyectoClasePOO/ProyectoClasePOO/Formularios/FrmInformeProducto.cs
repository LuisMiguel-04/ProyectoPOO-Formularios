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
	public partial class FrmInformeProducto : Form
	{
		cConexion cn;
		SqlCommand cmd;
		SqlDataAdapter da;
		DataTable dt;
		public FrmInformeProducto()
		{
			InitializeComponent();
			cn = new cConexion();
		}

		private void FrmInformeProducto_Load(object sender, EventArgs e)
		{
			SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tblProducto", cn.AbrirConexion());
			DataTable dt = new DataTable();
			da.Fill(dt);
			dtgProducto.DataSource = dt;
		}

		private void dtgProducto_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}
	}
}
