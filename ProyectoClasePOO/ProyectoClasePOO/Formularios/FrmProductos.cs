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
    public partial class FrmProductos : Form
    {
        cConexion cn;//variable para llamar la clase
        SqlCommand cmd;//para llamar los comandos
        SqlDataAdapter da;//se necesita para las consultas
        DataTable dt, dtBusqueda;//Especifica como se van a traer los datos

        int i, contador, boton;//var, indice,contador y boton
        public FrmProductos()

        {
            InitializeComponent();
            boton = 0;
            cargarProducto();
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

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            i--;
            if (i == -1)
            {
                MessageBox.Show("Estas en el primer cliente");
                i++;
            }
            llenar(dt, i);
        }

        private void btnPrimero_Click(object sender, EventArgs e)
        {
            i = 0;
            llenar(dt, i);
        }

        void llenar(DataTable dt, int i)
        {
            txtProducto.Text = dt.Rows[i][0].ToString();
            txtDescripcion.Text = dt.Rows[i][1].ToString();
            txtValorUnitario.Text = dt.Rows[i][2].ToString();
            txtExistencia.Text = dt.Rows[i][3].ToString();
            txtStockmax.Text = dt.Rows[i][4].ToString();
            txtStockmin.Text = dt.Rows[i][5].ToString();
            contador = dt.Rows.Count;
        }

        private void btnIngreso_Click(object sender, EventArgs e)
        {

            boton = 1;
            Limpiar();
            habilita();
            txtProducto.Focus();
        }

        private void btnModificacion_Click(object sender, EventArgs e)
        {
            boton = 2;
            Limpiar();
            habilita();
            txtProducto.Focus();
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            boton = 3;
            Limpiar();
            txtProducto.Enabled = true;
            txtProducto.Focus();
        }

        private void btnRetiro_Click(object sender, EventArgs e)
        {
            boton = 4;
            Limpiar();
            txtProducto.Enabled = true;
            txtProducto.Focus();
        }

        private void txtProducto_Leave(object sender, EventArgs e)
        {
            cmd = new SqlCommand("select * from tblProducto where idProducto = '" + txtProducto.Text + "'", cn.AbrirConexion());
            da = new SqlDataAdapter(cmd);
            dtBusqueda = new DataTable();
            da.Fill(dtBusqueda);

            //Ingreso
            if (boton == 1)
            {
                if (dtBusqueda.Rows.Count > 0)
                {
                    MessageBox.Show("El Producto ya existe");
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
                    btnGuardar.Visible = true;
                }
                else
                {
                    MessageBox.Show("El Producto NO existe");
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
                    MessageBox.Show("El Producto NO existe");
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
                        SqlCommand comando = new SqlCommand("delete from tblProducto where idProducto='" + txtProducto.Text + "'", cn.AbrirConexion());
                        comando.ExecuteNonQuery();
                        MessageBox.Show("Producto retirado");
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (boton == 1)
            {
                cmd = new SqlCommand("insert into tblProducto values ('" + txtProducto.Text + "','" + txtDescripcion.Text + "' , '" + Convert.ToDouble(txtValorUnitario.Text) + "' , '" + Convert.ToDouble(txtExistencia.Text) + "', '" + Convert.ToDouble(txtStockmax.Text) + "','" + Convert.ToDouble(txtStockmin.Text) + "')", cn.AbrirConexion());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Producto guardado");
            }

            if (boton == 2)
            {
                cmd = new SqlCommand("update tblProducto set  Descripcion= '" + txtDescripcion.Text + "', vlrUnitario= '" + Convert.ToDouble(txtValorUnitario.Text) + "', Existencias= '" + Convert.ToDouble(txtExistencia.Text) + "', stockMaximo= '" + Convert.ToDouble(txtStockmax.Text) + "', stockMinimo= '" + Convert.ToDouble(txtStockmin.Text) + "' where idProducto='" + txtProducto.Text + "'", cn.AbrirConexion());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Producto modificado");
            }
        }

        void habilita()
        {
            txtProducto.Enabled = true;
            txtDescripcion.Enabled = true;
            txtValorUnitario.Enabled = true;
            txtExistencia.Enabled = true;
            txtStockmax.Enabled = true;
            txtStockmin.Enabled = true;
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        void deshabilita()
        {
            txtProducto.Enabled = false;
            txtDescripcion.Enabled = false;
            txtValorUnitario.Enabled = false;
            txtExistencia.Enabled = false;
            txtStockmax.Enabled = false;
            txtStockmin.Enabled = false;
        }

        void Limpiar()
        {
            txtProducto.Clear();
            txtDescripcion.Clear();
            txtValorUnitario.Clear();
            txtExistencia.Clear();
            txtStockmax.Clear();
            txtStockmin.Clear();
        }
        void cargarProducto()
        {
            i = 0;
            cn = new cConexion();
            cmd = new SqlCommand("select * from tblProducto", cn.AbrirConexion());
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                llenar(dt, i);
        }



    }
}
