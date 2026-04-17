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
	public partial class FrmInformeVeterinario : Form
	{
		cConexion cn;
		SqlCommand cmd;
		SqlDataAdapter da;
		DataTable dt;
		public FrmInformeVeterinario()
		{
			InitializeComponent();
			cn = new cConexion();
		}

		private void FrmInformeVeterinario_Load(object sender, EventArgs e)
		{
			SqlDataAdapter daVet = new SqlDataAdapter("SELECT cedula, nombre FROM tblVeterinario", cn.AbrirConexion());
			DataTable dtVet = new DataTable();
			daVet.Fill(dtVet);

			cmbVeterinario.DisplayMember = "nombre";
			cmbVeterinario.ValueMember = "cedula";
			cmbVeterinario.DataSource = dtVet;

			dtgVeterinario.DataSource = null;
		}

		private void btnBuscar_Click(object sender, EventArgs e)
		{
			if (cmbVeterinario.SelectedValue == null)
			{
				MessageBox.Show("Seleccione un veterinario.");
				return;
			}

			string cedulaVet = cmbVeterinario.SelectedValue.ToString();
			DateTime fechaDesde = dtpDesde.Value.Date;
			DateTime fechaHasta = dtpHasta.Value.Date;

			if (fechaDesde > fechaHasta)
			{
				MessageBox.Show("La fecha de inicio no puede ser mayor a la fecha fin.");
				return;
			}

			string query = @"SELECT
				c.idCita AS [ID Cita],
				c.FechaCita AS [Fecha],
				c.HoraCita AS [Hora],
				ISNULL(m.nombreMascota, 'Sin mascota') AS [Mascota],
				cl.nombre AS [Propietario]
				FROM tblCitas c
				INNER JOIN tblCliente cl ON c.Cedula = cl.cedula
				LEFT JOIN tblMascota m ON c.IdMascota = m.IdMascota
				WHERE c.CedulaV = @cedulaVet
				AND c.FechaCita BETWEEN @desde AND @hasta
				ORDER BY c.FechaCita, c.HoraCita";


			SqlCommand cmd = new SqlCommand(query, cn.AbrirConexion());
			cmd.Parameters.AddWithValue("@cedulaVet", cedulaVet);
			cmd.Parameters.AddWithValue("@desde", fechaDesde);
			cmd.Parameters.AddWithValue("@hasta", fechaHasta);

			SqlDataAdapter da = new SqlDataAdapter(cmd);
			DataTable dt = new DataTable();
			da.Fill(dt);

			dtgVeterinario.DataSource = dt;

			if (dt.Rows.Count == 0)
				MessageBox.Show("No se encontraron citas para el veterinario en el rango seleccionado.");
		}
	}
}
