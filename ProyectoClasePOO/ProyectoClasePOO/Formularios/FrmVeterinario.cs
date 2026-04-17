using ProyectoClasePOO.Clases;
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

namespace ProyectoClasePOO.Formularios
{
	public partial class FrmVeterinario : Form
	{
		cConexion cn;//variable para llamar la clase
		SqlCommand cmd;//para llamar los comandos
		SqlDataAdapter da;//se necesita para las consultas
		DataTable dt, dtBusqueda;//Especifica como se van a traer los datos

		int i, contador, boton;//var, indice,contador y boton


		public FrmVeterinario()
		{
			InitializeComponent();
			boton = 0;
			cargarVeterinario();
		}
		void habilita()
		{
			txtCedula.Enabled = true;
			txtNombre.Enabled = true;
			txtTelefono.Enabled = true;
			txtEspecialidad.Enabled = true;
			txtSalario.Enabled = true;
		}

		void llenar(DataTable dt, int i)
		{
			txtCedula.Text = dt.Rows[i]["cedula"].ToString();
			txtNombre.Text = dt.Rows[i]["nombre"].ToString();
			txtTelefono.Text = dt.Rows[i]["telefono"].ToString();
			txtEspecialidad.Text = dt.Rows[i]["especialidad"].ToString();
			txtSalario.Text = dt.Rows[i]["salario"].ToString();
			contador = dt.Rows.Count;
		}

		void deshabilita()
		{
			txtCedula.Enabled = false;
			txtNombre.Enabled = false;
			txtTelefono.Enabled = false;
			txtEspecialidad.Enabled = false;
			txtSalario.Enabled = false;

		}
		void Limpiar()
		{
			txtCedula.Clear();
			txtNombre.Clear();
			txtTelefono.Clear();
			txtEspecialidad.Clear();
			txtSalario.Clear();

		}
		void cargarVeterinario()
		{
			i = 0;
			cn = new cConexion();
			cmd = new SqlCommand("select * from tblVeterinario", cn.AbrirConexion());
			da = new SqlDataAdapter(cmd);
			dt = new DataTable();
			da.Fill(dt);
			if (dt.Rows.Count > 0)
				llenar(dt, i);
		}
		private void btnSiguiente_Click(object sender, EventArgs e)
		{
			i++;
			if (i == contador)
			{
				MessageBox.Show("Estas en el ultimo veterinario");
				i--;
			}
			llenar(dt, i);
		}
		private void btnUltimo_Click(object sender, EventArgs e)
		{
			i = contador - 1;
			llenar(dt, i);
		}
		private void btnAnterior_Click(object sender, EventArgs e)
		{
			i--;
			if (i == -1)
			{
				MessageBox.Show("estas en el primer veterinario");
				i++;
			}
			llenar(dt, i);
		}


		private void btnPrimero_Click(object sender, EventArgs e)
		{
			i = 0;
			llenar(dt, i);
		}


		private void txtCedula_Leave(object sender, EventArgs e)
		{
			cn = new cConexion(); 
			cmd = new SqlCommand("select * from tblVeterinario where cedula = '" + txtCedula.Text + "'", cn.AbrirConexion());
			da = new SqlDataAdapter(cmd);
			dtBusqueda = new DataTable();
			da.Fill(dtBusqueda);


			if (boton == 1)
			{
				if (dtBusqueda.Rows.Count > 0)
				{
					MessageBox.Show("El veterinario ya existe");
					llenar(dtBusqueda, 0);
				}
				else
				{
					btnGuardar.Visible = true;
				}
			}


			if (boton == 2)
			{

				if (dtBusqueda.Rows.Count > 0)
				{
					llenar(dtBusqueda, 0);
					btnGuardar.Visible = true;
				}
				else
				{
					MessageBox.Show("El veterinario NO existe");
				}

			}

			if (boton == 3)
			{

				if (dtBusqueda.Rows.Count > 0)
				{
					llenar(dtBusqueda, 0);
				}
				else
				{
					MessageBox.Show("El veterinario NO existe");
				}
			}

			if (boton == 4)
			{
				if (dtBusqueda.Rows.Count > 0)
				{
					llenar(dtBusqueda, 0);
					var result = MessageBox.Show("Realmente desea borrarlo?", "Mensaje de Alerta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
					if (result == DialogResult.Yes)
					{
						SqlConnection conexion = cn.AbrirConexion(); 
						SqlCommand comando = new SqlCommand("delete from tblVeterinario where Cedula='" + txtCedula.Text + "'", conexion); 
						comando.ExecuteNonQuery();
						MessageBox.Show("Veterinario retirado"); 
						conexion.Close(); 
					}
				}
			}
		}



		private void btnGuardar_Click(object sender, EventArgs e)
		{
			if (boton == 1)
			{
				SqlConnection conexion = cn.AbrirConexion();
				cmd = new SqlCommand("INSERT INTO tblVeterinario (cedula, nombre, telefono, especialidad, salario) " + "VALUES ('" + txtCedula.Text + "', '" + txtNombre.Text + "', '" + txtTelefono.Text + "', '" + txtEspecialidad.Text + "', " + Convert.ToDouble(txtSalario.Text).ToString().Replace(",", ".") + ")",conexion);
				cmd.ExecuteNonQuery(); 
				conexion.Close();      
				MessageBox.Show("Veterinario guardado");
				cargarVeterinario();   
				btnGuardar.Visible = false;
			}

			if (boton == 2)
			{
				SqlConnection conexion = cn.AbrirConexion();
				cmd = new SqlCommand("UPDATE tblVeterinario SET Nombre='" + txtNombre.Text + "', Telefono='" + txtTelefono.Text + "', Especialidad='" + txtEspecialidad.Text + "', Salario=" + Convert.ToDouble(txtSalario.Text).ToString().Replace(",", ".") + " WHERE Cedula='" + txtCedula.Text + "'", conexion);
				cmd.ExecuteNonQuery();
				conexion.Close();
				MessageBox.Show("Veterinario modificado");
				cargarVeterinario();   // ← recargar datos
				btnGuardar.Visible = false;
			}
		}

		private void btnIngreso_Click(object sender, EventArgs e)
		{
			boton = 1;
			Limpiar();
			habilita();
			txtCedula.Focus();
		}

		private void btnModificacion_Click(object sender, EventArgs e)
		{
			boton = 2;
			Limpiar();
			habilita();
			txtCedula.Focus();
		}

		private void btnConsulta_Click(object sender, EventArgs e)
		{
			boton = 3;
			Limpiar();
			txtCedula.Enabled = true;
			txtCedula.Focus();
		}

		private void btnRetiro_Click(object sender, EventArgs e)
		{
			boton = 4;
			Limpiar();
			txtCedula.Enabled = true;
			txtCedula.Focus();
		}
	}
}