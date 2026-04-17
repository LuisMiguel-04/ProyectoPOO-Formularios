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
using Microsoft.Office.Interop.Word;
using ProyectoClasePOO.Clases;

namespace ProyectoClasePOO.Formularios
{
	public partial class FrmCitas : Form
	{
		cConexion cn;
		SqlCommand cmd;
		int boton;

		public FrmCitas()
		{
			InitializeComponent();
			cn = new cConexion();
			deshabilita();

			this.chlHora.SelectedIndexChanged += new EventHandler(cargarVeterinariosDisponibles);
			this.monthCalendar1.DateChanged += new DateRangeEventHandler(cargarVeterinariosDisponibles);
		}

		void cargarVeterinariosDisponibles(object sender, EventArgs e)
		{
			if (chlHora.SelectedItem == null) return;

			string fecha = monthCalendar1.SelectionStart.ToString("yyyy-MM-dd");
			string hora = chlHora.SelectedItem.ToString();

			try
			{
				string sql = "SELECT cedula, nombre FROM tblVeterinario WHERE cedula NOT IN " +
							"(SELECT CedulaV FROM tblCitas WHERE FechaCita = @fecha AND HoraCita = @hora)";

				using (SqlCommand cmd = new SqlCommand(sql, cn.AbrirConexion()))
				{
					cmd.Parameters.AddWithValue("@fecha", monthCalendar1.SelectionStart.Date);
					cmd.Parameters.AddWithValue("@hora", hora);
					SqlDataAdapter daV = new SqlDataAdapter(cmd);
					DataTable dtV = new DataTable();
					daV.Fill(dtV);

					if (dtV.Rows.Count > 0)
					{
						cmbDisponibilidad.DataSource = dtV;
						cmbDisponibilidad.DisplayMember = "nombre";
						cmbDisponibilidad.ValueMember = "cedula";
					}
					else
					{
						cmbDisponibilidad.DataSource = null;
						cmbDisponibilidad.Text = "No hay disponibles";
					}
				}
			} 
			catch (Exception ex)
			{
				MessageBox.Show("Error disponibilidad: " + ex.Message);
			}
			finally
			{
				cn.CerrarConexion();
			}
		}





		private void cmbMascota_SelectedIndexChanged(object sender, EventArgs e)
		{
			
		}
		private void txtCedula_Leave(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtCedula.Text)) return;
			try
			{
				using (SqlCommand cmd = new SqlCommand("SELECT nombre FROM tblCliente WHERE cedula = @cedula", cn.AbrirConexion()))
				{
					cmd.Parameters.AddWithValue("@cedula", txtCedula.Text);
					var nombre = cmd.ExecuteScalar();
					if (nombre != null)
					{
						txtNombre.Text = nombre.ToString();

						using (SqlCommand cmdM = new SqlCommand("SELECT IdMascota, nombreMascota FROM tblMascota WHERE cedula = @cedula", cn.AbrirConexion()))
						{
							cmdM.Parameters.AddWithValue("@cedula", txtCedula.Text);
							SqlDataAdapter daM = new SqlDataAdapter(cmdM);
							DataTable dtM = new DataTable();
							daM.Fill(dtM);
							cmbMascota.DataSource = dtM;
							cmbMascota.DisplayMember = "nombreMascota";
							cmbMascota.ValueMember = "IdMascota";
						}

						if (boton == 2)
						{
							using (SqlCommand cmdC = new SqlCommand("SELECT TOP 1 * FROM tblCitas WHERE Cedula = @cedula ORDER BY idCita DESC", cn.AbrirConexion()))
							{
								cmdC.Parameters.AddWithValue("@cedula", txtCedula.Text);
								SqlDataAdapter daC = new SqlDataAdapter(cmdC);
								DataTable dtC = new DataTable();
								daC.Fill(dtC);

								if (dtC.Rows.Count > 0)
								{
									habilita();
									btnGuardar.Visible = true;
									cmbMascota.SelectedValue = dtC.Rows[0]["IdMascota"];
									monthCalendar1.SetDate(Convert.ToDateTime(dtC.Rows[0]["FechaCita"]));
									chlHora.SelectedItem = dtC.Rows[0]["HoraCita"].ToString();
								}
							}
						}
					}
				}
			}
			catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
			finally { cn.CerrarConexion(); }
		}

		void habilita()
		{
			txtCedula.Enabled = true;
			cmbMascota.Enabled = true;
			monthCalendar1.Enabled = true;
			chlHora.Enabled = true;
			cmbDisponibilidad.Enabled = true;
		}

		void deshabilita()
		{
			txtCedula.Enabled = false;
			cmbMascota.Enabled = false;
			monthCalendar1.Enabled = false;
			chlHora.Enabled = false;
			cmbDisponibilidad.Enabled = false;
		}

		private void btnIngreso_Click(object sender, EventArgs e)
		{
			boton = 1;
			Limpiar();
			habilita();
			btnGuardar.Visible = true;
			txtCedula.Focus();
		}

		private void btnModificacion_Click(object sender, EventArgs e)
		{
			boton = 1;
			Limpiar();
			habilita();
			btnGuardar.Visible = true;
			txtCedula.Focus();
		}

		private void btnConsulta_Click(object sender, EventArgs e)
		{
			boton = 2;
			Limpiar();
			txtCedula.Enabled = true;
			btnGuardar.Visible = false;
			txtCedula.Focus();
		}

		private void btnRetiro_Click(object sender, EventArgs e)
		{
			boton = 0;
			Limpiar();
			deshabilita();
			txtCedula.Focus();
		}

		private void btnGuardar_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtCedula.Text) || cmbMascota.SelectedValue == null ||
				chlHora.SelectedItem == null || cmbDisponibilidad.SelectedValue == null)
			{
				MessageBox.Show("Faltan datos por completar.");
				return;
			}

			string fecha = monthCalendar1.SelectionStart.ToString("yyyy-MM-dd");
			string hora = chlHora.SelectedItem.ToString();
			string cedulaVet = cmbDisponibilidad.SelectedValue.ToString();

			try
			{
				if (boton == 1) 
				{
					int nextId = 1;
					using (SqlCommand cmdId = new SqlCommand("SELECT ISNULL(MAX(idCita), 0) + 1 FROM tblCitas", cn.AbrirConexion()))
					{
						var obj = cmdId.ExecuteScalar();
						if (obj != null && int.TryParse(obj.ToString(), out int v)) nextId = v;
					}

					string sql = "INSERT INTO tblCitas (idCita, Cedula, IdMascota, FechaCita, HoraCita, CedulaV, Estado) " +
						"VALUES (@idCita, @cedula, @idMascota, @fecha, @hora, @cedulaV, @estado)";
					cmd = new SqlCommand(sql, cn.AbrirConexion());
					cmd.Parameters.AddWithValue("@idCita", nextId);
					cmd.Parameters.AddWithValue("@cedula", txtCedula.Text);
					cmd.Parameters.AddWithValue("@idMascota", cmbMascota.SelectedValue);
					cmd.Parameters.AddWithValue("@fecha", fecha);
					cmd.Parameters.AddWithValue("@hora", hora);
					cmd.Parameters.AddWithValue("@cedulaV", cedulaVet);
					cmd.Parameters.AddWithValue("@estado", 1);
					cmd.ExecuteNonQuery();
					MessageBox.Show("Cita guardada correctamente.");
				}

				if (boton == 2) 
				{
					string sql = "UPDATE tblCitas SET IdMascota=@idMascota, FechaCita=@fecha, HoraCita=@hora, CedulaV=@cedulaV, Estado=1 " +
						"WHERE Cedula=@cedula AND FechaCita=@fecha";
					cmd = new SqlCommand(sql, cn.AbrirConexion());
					cmd.Parameters.AddWithValue("@idMascota", cmbMascota.SelectedValue);
					cmd.Parameters.AddWithValue("@fecha", fecha);
					cmd.Parameters.AddWithValue("@hora", hora);
					cmd.Parameters.AddWithValue("@cedulaV", cedulaVet);
					cmd.Parameters.AddWithValue("@cedula", txtCedula.Text);
					cmd.ExecuteNonQuery();
					MessageBox.Show("Cita modificada con éxito.");
				}

				Limpiar();
				deshabilita();
				btnGuardar.Visible = false;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al guardar: " + ex.Message);
			}
			finally { cn.CerrarConexion(); }
		}

		void Limpiar()
		{
			txtCedula.Clear();
			txtNombre.Clear();
			cmbMascota.DataSource = null;
			cmbDisponibilidad.DataSource = null;
			chlHora.SelectedIndex = -1;
		}

		private void FrmCitas_Load(object sender, EventArgs e)
		{

		}
	}
}
