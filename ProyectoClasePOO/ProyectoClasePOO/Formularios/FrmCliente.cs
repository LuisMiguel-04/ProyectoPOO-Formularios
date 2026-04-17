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

namespace ProyectoClasePOO
{
    public partial class FrmCliente : Form
    {
        cConexion cn;//variable para llamar la clase
        SqlCommand cmd;//para llamar los comandos
        SqlDataAdapter da;//se necesita para las consultas
        DataTable dt,dtBusqueda;//Especifica como se van a traer los datos


        int i, contador, boton;//var, indice,contador y boton
        public FrmCliente()
        { 
            InitializeComponent();
            boton = 0;
            cargarClientes();
        }
        void cargarClientes()
        {
            i = 0;
            cn = new cConexion();
            cmd = new SqlCommand("select * from tblCliente", cn.AbrirConexion());
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                llenar(dt, i);
        }
        private void btnPrimero_Click(object sender, EventArgs e)
        {
            i = 0;
            llenar(dt,i);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            i--;
            if(i == -1)
            {
                MessageBox.Show("Estas en el primer cliente");
                i++;
            }
            llenar(dt, i);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            i++;
            if (i == contador) 
            {
                MessageBox.Show("Estas en el ultimo cliente");
                i--;
            }
            llenar(dt, i);
        }

        private void btnUltimo_Click(object sender, EventArgs e)
        {
            i = contador - 1;
            llenar(dt, i);
        }

        void llenar(DataTable dt, int i)
            {
                txtCedula.Text = dt.Rows[i][0].ToString();
                txtNombre.Text = dt.Rows[i][1].ToString();
                txtDireccion.Text = dt.Rows[i][2].ToString();
                txtTelefono.Text = dt.Rows[i][3].ToString();
                contador = dt.Rows.Count;
            }

        void habilita()
        {
            txtCedula.Enabled = true;
            txtDireccion.Enabled = true;
            txtNombre.Enabled = true;
            txtTelefono.Enabled = true;
        }


        void deshabilita()
        {
            txtCedula.Enabled = false;
            txtDireccion.Enabled = false;
            txtNombre.Enabled = false;
            txtTelefono.Enabled = false;
        }

        void Limpiar()
        {
            txtCedula.Clear();
            txtDireccion.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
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

  

        private void txtCedula_Leave(object sender, EventArgs e)
        {
            cmd = new SqlCommand("select * from tblCliente where cedula = '" + txtCedula.Text + "'", cn.AbrirConexion());
            da = new SqlDataAdapter(cmd);
            dtBusqueda = new DataTable();
            da.Fill(dtBusqueda);

            //Ingreso
            if (boton == 1)
            {
                if (dtBusqueda.Rows.Count > 0)
                {
                    MessageBox.Show("El cliente ya existe");
                    llenar(dtBusqueda, 0);
                }
                else
                {
                    btnGuardar.Visible = true;
                }
            }

            //modifca

            if (boton == 2) 
            {
                
                if (dtBusqueda.Rows.Count > 0)
                {
                    llenar(dtBusqueda, 0);
                    btnGuardar.Visible=true;
                }
                else
                {
                    MessageBox.Show("El cliente NO existe");
                }
            
            }

            //consulta
            if (boton == 3) 
            {

                if (dtBusqueda.Rows.Count > 0)
                {
                    llenar(dtBusqueda, 0);
                }
                else
                {
                    MessageBox.Show("El cliente NO existe");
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
                        SqlCommand comando = new SqlCommand("delete from tblCliente where cedula='" + txtCedula.Text + "'", cn.AbrirConexion());
                        comando.ExecuteNonQuery();
                        MessageBox.Show("Cliente retirado");
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if(boton == 1)
            {
                cmd = new SqlCommand("insert into tblCliente values ('" + txtCedula.Text + "','" + txtNombre.Text + "' , '" + txtDireccion.Text + "' , '" + txtTelefono.Text + "')", cn.AbrirConexion());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cliente guardado");
            }

            if (boton == 2) 
            {
                cmd = new SqlCommand("update tblCliente set nombre= '" + txtNombre.Text + "', direccion= '" + txtDireccion.Text + "', telefono= '" + txtTelefono.Text + "' where cedula='" + txtCedula.Text + "'", cn.AbrirConexion());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Cliente modificado");
            }
        }

    }
}
