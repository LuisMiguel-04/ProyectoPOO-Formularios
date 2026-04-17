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
	public partial class FrmMascota : Form
	{
		cConexion cn;
		SqlCommand cmd;
		SqlDataAdapter da;
		DataTable dt, dtBusqueda;

		int i, sw, boton;
		public FrmMascota()
		{
			InitializeComponent();
			sw = 0;
			cn = new cConexion();
		}

		void buscarDatos(String cedulab, string nombreMascotab)
		{
			cmd = new SqlCommand("select especie, raza, fechaNacimiento, sexo from tblMascota where cedula = @cedula and nombreMascota = @nombre", cn.AbrirConexion());
			cmd.Parameters.AddWithValue("@cedula", cedulab.Trim());
			cmd.Parameters.AddWithValue("@nombre", nombreMascotab);
			da = new SqlDataAdapter(cmd);
			dt = new DataTable();
			da.Fill(dt);
			if(dt.Rows.Count > 0)//Pregunta para saber si lo encuentro 
			{
				cmbEspecie.Text = dt.Rows[0][0].ToString();
				txtRaza.Text = dt.Rows[0][1].ToString();
				DateTime fechaDB;
				if (DateTime.TryParse(dt.Rows[0][2].ToString(), out fechaDB)
					&& fechaDB >= dtpFecha.MinDate
					&& fechaDB <= dtpFecha.MaxDate)
				{
					dtpFecha.Value = fechaDB;
				}
				else
				{
					dtpFecha.Value = DateTime.Today;
				}
				txtSexo.Text = dt.Rows[0][3].ToString();
			}
			else
			{
				MessageBox.Show("Mascota no encontrada");
			}
		}
			
		private void cmbNombreM_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (sw == 0)
			{
				MessageBox.Show("Entrada por primera vez");
			}
			else
			{
				buscarDatos(txtCedula.Text, cmbNombreM.Text);
			}
		}

		private void btnGuardar_Click(object sender, EventArgs e)
		{
			if (boton == 1)
			{
				// Ensure the client exists before attempting to insert the mascota
				if (!cargarCliente(txtCedula.Text))
				{
					MessageBox.Show("El cliente no existe. Debe ingresar al cliente antes de registrar la mascota.");
					return;
				}
				MessageBox.Show("Cedula: '" + txtCedula.Text + "' | Nombre: '" + cmbNombreM.Text + "' | Especie: '" + cmbEspecie.Text + "'");

				cmd = new SqlCommand("SELECT COUNT(*) FROM tblMascota WHERE cedula = @cedula AND nombreMascota = @nombre", cn.AbrirConexion());
				cmd.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
				cmd.Parameters.AddWithValue("@nombre", cmbNombreM.Text);
				int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
				if (cantidad > 0)
				{
					MessageBox.Show("La mascota ya está registrada.");
					return;
				}
				cmd = new SqlCommand("INSERT INTO tblMascota (nombreMascota, cedula, especie, raza, fechaNacimiento, sexo) VALUES(@nombre, @cedula, @especie, @raza, @fecha, @sexo)", cn.AbrirConexion());
				cmd.Parameters.AddWithValue("@nombre", cmbNombreM.Text);
				cmd.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
				cmd.Parameters.AddWithValue("@especie", cmbEspecie.Text);
				cmd.Parameters.AddWithValue("@raza", txtRaza.Text);
				cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);
				cmd.Parameters.AddWithValue("@sexo", txtSexo.Text);
				cmd.ExecuteNonQuery();
				MessageBox.Show("Mascota guardada correctamente");
				cargarMascota(txtCedula.Text);
			}

			if (boton == 2)
			{
				cmd = new SqlCommand("UPDATE tblMascota SET especie=@especie, raza=@raza, fechaNacimiento=@fecha, sexo=@sexo WHERE cedula=@cedula AND nombreMascota=@nombre", cn.AbrirConexion());
				cmd.Parameters.AddWithValue("@especie", cmbEspecie.Text);
				cmd.Parameters.AddWithValue("@raza", txtRaza.Text);
				cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);
				cmd.Parameters.AddWithValue("@sexo", txtSexo.Text);
				cmd.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
				cmd.Parameters.AddWithValue("@nombre", cmbNombreM.Text);
				cmd.ExecuteNonQuery();
				MessageBox.Show("Mascota modificada correctamente");
			}

			if (boton == 4)
			{
				var result = MessageBox.Show("¿Realmente desea borrarla?", "Alerta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (result == DialogResult.Yes)
				{
					cmd = new SqlCommand("DELETE FROM tblMascota WHERE cedula=@cedula AND nombreMascota=@nombre", cn.AbrirConexion());
					cmd.Parameters.AddWithValue("@cedula", txtCedula.Text.Trim());
					cmd.Parameters.AddWithValue("@nombre", cmbNombreM.Text);
					cmd.ExecuteNonQuery();
					MessageBox.Show("Mascota retirada");
				}
			}
		}

		List<string> obtenerMascotas(string cedulab)
		{
			List<string> mascotas = new List<string>();
			cmd = new SqlCommand("SELECT nombreMascota FROM tblMascota WHERE cedula = @cedula", cn.AbrirConexion());
			cmd.Parameters.AddWithValue("@cedula", cedulab.Trim());
			SqlDataReader reader = cmd.ExecuteReader();
			while (reader.Read())
			{
				mascotas.Add(reader["nombreMascota"].ToString());
			}
			reader.Close();
			return mascotas;
		}

		void cargarMascota(string cedula)
		{
			cmbNombreM.Items.Clear();
			cmbEspecie.Items.Clear();
			List<string> mascotas = obtenerMascotas(cedula);
			if (mascotas.Count > 0)
			{
				foreach (var mascota in mascotas)
				{
					cmbNombreM.Items.Add(mascota);
					sw = 1;
				}
				cmbNombreM.SelectedIndex = 0;
			}
		}

        private void btnModificacion_Click(object sender, EventArgs e)
        {
			boton = 2;
			txtCedula.Clear();
			txtNombreP.Clear();
			txtRaza.Clear();
			txtSexo.Clear();
			cmbNombreM.Text = "";
			cmbEspecie.Text = "";

			txtCedula.Enabled = true;
			txtRaza.Enabled = true;
			txtSexo.Enabled = true;
			dtpFecha.Enabled = true;
			cmbNombreM.Enabled = true;
			cmbEspecie.Enabled = true;

			txtCedula.Focus();
			btnGuardar.Visible = true;
		}

        private void txtCedula_Leave(object sender, EventArgs e)
        {
			if (!cargarCliente(txtCedula.Text))
			{
				MessageBox.Show("El cliente no existe, debe ingresarlo primero");
				FrmCliente frm = new FrmCliente();
				frm.Show();
				txtCedula.Clear();  
				return;
			}
			cargarMascota(txtCedula.Text);
		}

		bool cargarCliente(string cedulab)
		{
			cmd = new SqlCommand("select nombre from tblCliente where cedula='" + cedulab.Trim() + "'", cn.AbrirConexion());
			da = new SqlDataAdapter(cmd);
			dtBusqueda = new DataTable();
			da.Fill(dtBusqueda);
			if (dtBusqueda.Rows.Count > 0)
			{
				txtNombreP.Text = dtBusqueda.Rows[0][0].ToString();
				return true;
			}
			else
			{
				return false;
			}
		}

		private void btnConsulta_Click(object sender, EventArgs e)
		{
			boton = 3;
			txtCedula.Clear();
			txtNombreP.Clear();
			txtRaza.Clear();
			txtSexo.Clear();
			cmbNombreM.Text = "";
			cmbEspecie.Text = "";

			txtCedula.Enabled = true;
			txtRaza.Enabled = false;
			txtSexo.Enabled = false;
			dtpFecha.Enabled = false;
			cmbNombreM.Enabled = true;
			cmbEspecie.Enabled = false;

			txtCedula.Focus();
		}

		private void btnRetiro_Click(object sender, EventArgs e)
		{
			boton = 4;
			txtCedula.Clear();
			txtNombreP.Clear();
			txtRaza.Clear();
			txtSexo.Clear();
			cmbNombreM.Text = "";
			cmbEspecie.Text = "";

			txtCedula.Enabled = true;
			txtRaza.Enabled = false;
			txtSexo.Enabled = false;
			dtpFecha.Enabled = false;
			cmbNombreM.Enabled = true;
			cmbEspecie.Enabled = false;

			txtCedula.Focus();
		}

		private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
		{

		}

		private void FrmMascota_Leave(object sender, EventArgs e)
		{

		}

		private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
		{

		}

		private void label9_Click(object sender, EventArgs e)
		{

		}

		private void btnIngreso_Click(object sender, EventArgs e)
		{
			boton = 1;
			txtCedula.Clear();
			txtNombreP.Clear();
			txtRaza.Clear();
			txtSexo.Clear();
			cmbNombreM.Text = "";
			cmbEspecie.Text = "";

			txtCedula.Enabled = true;
			txtRaza.Enabled = true;
			txtSexo.Enabled = true;
			dtpFecha.Enabled = true;
			cmbNombreM.Enabled = true;
			cmbEspecie.Enabled = true;

			txtCedula.Focus();
			btnGuardar.Visible = true;
		}
	}
}
