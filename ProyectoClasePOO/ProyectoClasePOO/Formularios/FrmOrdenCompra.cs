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
using Word = Microsoft.Office.Interop.Word;

namespace ProyectoClasePOO.Formularios
{
    public partial class FrmOrdenCompra : Form
    {
        cConexion cn;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataTable dt, dtBusqueda;
        int nroOrden;
        Decimal totalF;
        public FrmOrdenCompra()
        {
            InitializeComponent();
            cn = new cConexion();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtCedula_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmOrdenCompra_Load(object sender, EventArgs e)
        {
            dgvSeleccionado.Columns[2].DefaultCellStyle.Format = "C";
            dgvSeleccionado.Columns[4].DefaultCellStyle.Format = "C";
            numeral();
            llenarProducto();
        }

        void numeral()
        {
            // Obtener el siguiente número de orden de forma segura (maneja NULL)
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(idOrden), 0) + 1 FROM tblOrden", cn.AbrirConexion());
                var obj = cmd.ExecuteScalar();
                if (obj != null && int.TryParse(obj.ToString(), out int next))
                {
                    nroOrden = next;
                }
                else
                {
                    nroOrden = 1;
                }
                lblNroOrden.Text = nroOrden.ToString();
            }
            finally
            {
                cn.CerrarConexion();
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            for(int i = dgvProductos.Rows.Count -1; i >= 0; i--)
            {
                DataGridViewRow row = dgvProductos.Rows[i];
                bool seleccionado = Convert.ToBoolean(row.Cells["Elige"].Value);
                if(seleccionado)
                {
                    int n = dgvSeleccionado.Rows.Add();
                    dgvSeleccionado.Rows[n].Cells[0].Value = row.Cells[1].Value.ToString();
                    dgvSeleccionado.Rows[n].Cells[1].Value = row.Cells[2].Value.ToString();
                    dgvSeleccionado.Rows[n].Cells[2].Value = row.Cells[3].Value.ToString();

                    dgvProductos.Rows.RemoveAt(i);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtCedula.Text.Equals(""))
            {
                MessageBox.Show("Ingrese Cedula");
            }
            else
            {
                // Insertar orden usando parámetros y el id ya calculado en nroOrden
                try
                {
                    decimal total = 0;
                    decimal.TryParse(txtTotal.Text, out total);

                    // Determinar si la columna idOrden es IDENTITY
                    int orderId = 0;
                    bool idIsIdentity = false;
                    using (SqlCommand cmdIdentity = new SqlCommand("SELECT COLUMNPROPERTY(OBJECT_ID('dbo.tblOrden'), 'idOrden', 'IsIdentity')", cn.AbrirConexion()))
                    {
                        var res = cmdIdentity.ExecuteScalar();
                        if (res != null && int.TryParse(res.ToString(), out int v) && v == 1)
                        {
                            idIsIdentity = true;
                        }
                    }

                    if (idIsIdentity)
                    {
                        // Insertar sin idOrden y obtener el id generado
                        string sqlOrden = "INSERT INTO tblOrden (Cedula, fechaOrden, Total) VALUES (@cedula, @fecha, @total); SELECT CAST(SCOPE_IDENTITY() AS int);";
                        using (SqlCommand cmd = new SqlCommand(sqlOrden, cn.AbrirConexion()))
                        {
                            cmd.Parameters.AddWithValue("@cedula", txtCedula.Text);
                            cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value);
                            cmd.Parameters.AddWithValue("@total", total);
                            var obj = cmd.ExecuteScalar();
                            if (obj != null && int.TryParse(obj.ToString(), out int newid)) orderId = newid;
                        }
                    }
                    else
                    {
                        // La columna idOrden no es identity: usar nroOrden calculado e insertarlo
                        orderId = nroOrden;
                        string sqlOrden = "INSERT INTO tblOrden (idOrden, Cedula, fechaOrden, Total) VALUES (@idOrden, @cedula, @fecha, @total)";
                        using (SqlCommand cmd = new SqlCommand(sqlOrden, cn.AbrirConexion()))
                        {
                            cmd.Parameters.AddWithValue("@idOrden", orderId);
                            cmd.Parameters.AddWithValue("@cedula", txtCedula.Text);
                            cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Insertar detalles (recorrer filas válidas)
                    string sqlDetalle = "INSERT INTO tblDetalleOrden (IdOrden, idProducto, Cantidad, vlrUnitario) VALUES (@idOrden, @codigo, @cantidad, @valor)";
                    for (int i = 0; i < dgvSeleccionado.Rows.Count; i++)
                    {
                        var row = dgvSeleccionado.Rows[i];
                        if (row.IsNewRow) continue;

                        string codigo = row.Cells[0].Value?.ToString();
                        decimal cantidad = 0;
                        decimal valor = 0;
                        decimal.TryParse(row.Cells[3].Value?.ToString() ?? "0", out cantidad);
                        decimal.TryParse(row.Cells[2].Value?.ToString() ?? "0", System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out valor);

                        using (SqlCommand cmd1 = new SqlCommand(sqlDetalle, cn.AbrirConexion()))
                        {
                            cmd1.Parameters.AddWithValue("@idOrden", orderId);
                            cmd1.Parameters.AddWithValue("@codigo", codigo);
                            cmd1.Parameters.AddWithValue("@cantidad", cantidad);
                            cmd1.Parameters.AddWithValue("@valor", valor);
                            cmd1.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Orden de compra guardada correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                }
                finally
                {
                    cn.CerrarConexion();
                }
            }
        }

        private void dgvSeleccionado_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            decimal cantidad = 0;
            decimal precio_unit = 0;
            decimal precio_total = 0;
            decimal total = 0;

            if (dgvSeleccionado.Columns[e.ColumnIndex].Name == "Cantidad")
            {
                if (dgvSeleccionado.Rows[e.RowIndex].Cells[3].Value != null)
                {
                    decimal.TryParse(dgvSeleccionado.Rows[e.RowIndex].Cells[3].Value.ToString(), out cantidad);

                    decimal.TryParse(dgvSeleccionado.Rows[e.RowIndex].Cells[2].Value.ToString(), System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out precio_unit);
                    precio_total = cantidad * precio_unit;
                    dgvSeleccionado.Rows[e.RowIndex].Cells[4].Value = precio_total;
                }
            }

            foreach(DataGridViewRow row in dgvSeleccionado.Rows)
            {
                if(!row.IsNewRow && row.Cells["Total"].Value != null)
                {
                    decimal valorFila;
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out valorFila);

                    total += valorFila;
                }
            }
            totalF = total;
            txtTotal.Text = total.ToString();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            numeral();
            txtCedula.Clear();
            txtNombreCliente.Clear();
            txtTotal.Clear();
            dgvSeleccionado.Rows.Clear();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            string rutaWord = @"C:\Users\luism\OneDrive\Documentos\IUE\POO\ProyectoClasePOO\ProyectoClasePOO\OrdenCompra.docx";
            string rutaPDF = @"C:\Users\luism\OneDrive\Documentos\IUE\POO\ProyectoClasePOO\ProyectoClasePOO\OrdenCompra.pdf";
            Word.Application wordApp = new Word.Application();
            Word.Document doc = wordApp.Documents.Add();
            //Acceder al encabezado
            Word.Section section = doc.Sections[1];
            Word.HeaderFooter header = section.Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];

            ////Insertar imagen
            Word.InlineShape logo = header.Range.InlineShapes.AddPicture(@"C:\Users\luism\OneDrive\Documentos\IUE\POO\ProyectoClasePOO\ProyectoClasePOO\ProyectoClasePOO\Imagenes\ImagenIngreso.jpg");

            logo.ScaleHeight = 15;
            logo.ScaleWidth = 15;

            ////alineando el logo a la derecha
            header.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;

            //titulo
            wordApp.Selection.Font.Size = 18;
            wordApp.Selection.Font.Bold = 1;
            wordApp.Selection.TypeText("ORDEN DE COMPRA N° " + lblNroOrden.Text);

            //Salto de linea
            wordApp.Selection.TypeParagraph();
            wordApp.Selection.TypeParagraph();

            wordApp.Selection.Font.Size = 12;
            wordApp.Selection.Font.Bold = 0;

            wordApp.Selection.TypeText("Cedula: " + txtCedula.Text);
            wordApp.Selection.TypeParagraph();

            wordApp.Selection.TypeText("Nombre Cliente. " + txtNombreCliente.Text);
            wordApp.Selection.TypeParagraph();
            wordApp.Selection.TypeParagraph();

            //Crear tabla
            int filas = dgvSeleccionado.Rows.Count;
            int columnas = 5;

            Word.Table tabla = doc.Tables.Add(wordApp.Selection.Range, filas, columnas);

            tabla.Cell(1, 1).Range.Text = "Codigo";
            tabla.Cell(1, 2).Range.Text = "Descripcion";
            tabla.Cell(1, 3).Range.Text = "Valor";
            tabla.Cell(1, 4).Range.Text = "Cantidad";
            tabla.Cell(1, 5).Range.Text = "Total";

            for (int i = 0; i < dgvSeleccionado.Rows.Count - 1; i++)
            {
                tabla.Cell(i + 2, 1).Range.Text = dgvSeleccionado.Rows[i].Cells[0].Value.ToString();
                tabla.Cell(i + 2, 2).Range.Text = dgvSeleccionado.Rows[i].Cells[1].Value.ToString();
                tabla.Cell(i + 2, 3).Range.Text = dgvSeleccionado.Rows[i].Cells[2].Value.ToString();
                tabla.Cell(i + 2, 4).Range.Text = dgvSeleccionado.Rows[i].Cells[3].Value.ToString();
                tabla.Cell(i + 2, 5).Range.Text = dgvSeleccionado.Rows[i].Cells[4].Value.ToString();
            } 
            //Guardar Word
            doc.SaveAs(rutaWord);
            //Crear PDF automaticamente
            doc.ExportAsFixedFormat(rutaPDF, Word.WdExportFormat.wdExportFormatPDF);
            wordApp.Visible = true;
            MessageBox.Show("Documento Word y PDf generados correctamente");
        }

        private void txtCedula_Leave(object sender, EventArgs e)
        {
            cmd = new SqlCommand("select nombre from tblCliente where cedula='" + txtCedula.Text + "'", cn.AbrirConexion());
            da = new SqlDataAdapter(cmd);
            dtBusqueda = new DataTable();
            da.Fill(dtBusqueda);
            if (dtBusqueda.Rows.Count > 0)
            {
                txtNombreCliente.Text = dtBusqueda.Rows[0][0].ToString();
               
            }
            else
            {
                MessageBox.Show("El cliente no existe");
            }
        }

       

        void llenarProducto()
        {
            int n = 0;
            SqlCommand cmd = new SqlCommand("select * from tblProducto", cn.AbrirConexion());
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count != 0)
            {
                n = dt.Rows.Count;
                dgvProductos.Rows.Add(n - 1);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dgvProductos.Rows[i].Cells[1].Value = dt.Rows[i][0].ToString();
                    dgvProductos.Rows[i].Cells[2].Value = dt.Rows[i][1].ToString();
                    dgvProductos.Rows[i].Cells[3].Value = dt.Rows[i][2].ToString();
                } 
            }
        }
    }
}
