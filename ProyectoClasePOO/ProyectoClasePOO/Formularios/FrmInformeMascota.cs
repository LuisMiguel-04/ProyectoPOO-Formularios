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
	public partial class FrmInformeMascota : Form
	{
		cConexion cn;
		SqlCommand cmd;
		SqlDataAdapter da;
		DataTable dt;	
		public FrmInformeMascota()
		{
			InitializeComponent();
			cn = new cConexion();	
		}

		private void FrmInformeMascota_Leave(object sender, EventArgs e)
		{
			
		}

		private void FrmInformeMascota_Load(object sender, EventArgs e)
		{
			SqlDataAdapter da = new SqlDataAdapter(
			@"SELECT m.nombreMascota AS [Nombre Mascota],
                     m.especie       AS [Especie],
                     m.raza          AS [Raza],
                     m.sexo          AS [Sexo],
                     m.fechaNacimiento AS [Fecha Nacimiento],
                     cl.nombre       AS [Propietario],
                     cl.cedula       AS [Cédula Propietario]
              FROM tblMascota m
              INNER JOIN tblCliente cl ON m.cedula = cl.cedula
              ORDER BY cl.nombre, m.nombreMascota",
			cn.AbrirConexion());
			DataTable dt = new DataTable();
			da.Fill(dt);
			dtgMascota.DataSource = dt;
		}

		private void txtCedula_Leave(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtCedula.Text))
			{
				FrmInformeMascota_Load(sender, e);
				txtNombre.Clear();
				return;
			}

			SqlCommand cmd = new SqlCommand(
				"SELECT nombre FROM tblCliente WHERE cedula = @cedula",
				cn.AbrirConexion());
			cmd.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
			SqlDataAdapter daCliente = new SqlDataAdapter(cmd);
			DataTable dtCliente = new DataTable();
			daCliente.Fill(dtCliente);

			if (dtCliente.Rows.Count > 0)
			{
				txtNombre.Text = dtCliente.Rows[0][0].ToString();

				SqlDataAdapter da = new SqlDataAdapter(
					@"SELECT m.nombreMascota AS [Nombre Mascota],
                         m.especie       AS [Especie],
                         m.raza          AS [Raza],
                         m.sexo          AS [Sexo],
                         m.fechaNacimiento AS [Fecha Nacimiento]
                  FROM tblMascota m
                  WHERE m.cedula = @cedula
                  ORDER BY m.nombreMascota",
					cn.AbrirConexion());
				da.SelectCommand.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
				DataTable dt = new DataTable();
				da.Fill(dt);
				dtgMascota.DataSource = dt;
			}
			else
			{
				MessageBox.Show("El cliente no existe.");
				txtNombre.Clear();
			}
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}
	}
}
