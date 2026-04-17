using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoClasePOO.Formularios
{
    public partial class FrmIngreso : Form
    {
        private Form activeForm = null;
        public FrmIngreso()
        {
            InitializeComponent();
            diseñoPersonal();
        }

        void diseñoPersonal()
        {
			pnlCliente.Visible = false;
			pnlProducto.Visible = false;
			pnlVeterinario.Visible = false;
			pnlMascota.Visible = false;
			pnlOrden.Visible = false;
			pnlCitas.Visible = false;
		}

        void ocultarSubmenu()
        {
			if (pnlCliente.Visible)
				pnlCliente.Visible = false;

			if (pnlProducto.Visible)
				pnlProducto.Visible = false;

			if (pnlVeterinario.Visible)
				pnlVeterinario.Visible = false;

			if (pnlMascota.Visible)
				pnlMascota.Visible = false;

			if (pnlOrden.Visible)
				pnlOrden.Visible = false;

			if (pnlCitas.Visible)
				pnlCitas.Visible = false;
		}

        void mostrarSubmenu(Panel Submenu)
        {
            if (Submenu.Visible == false)
            {
                ocultarSubmenu();
                Submenu.Visible = true;
			}
        }

        private void AbrirenPanel(Form frmHijo)
        {
            if (activeForm != null) 
            {
                activeForm.Close();
            }
            activeForm = frmHijo;
            frmHijo.TopLevel = false;
            frmHijo.FormBorderStyle = FormBorderStyle.None;
            frmHijo.Dock = DockStyle.Fill;
            pnlCentral.Controls.Add(frmHijo);
            pnlCentral.Tag = frmHijo;
            frmHijo.BringToFront();
            frmHijo.Show();
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            mostrarSubmenu(pnlCliente);
        }

        private void btnIngresoC_Click(object sender, EventArgs e)
        {
            AbrirenPanel(new FrmCliente());
            ocultarSubmenu();
        }

        private void btnProducto_Click(object sender, EventArgs e)
        {
            mostrarSubmenu(pnlProducto);
        }

        private void btnIngresoP_Click(object sender, EventArgs e)
        {
            AbrirenPanel(new FrmProductos());
            ocultarSubmenu();
        }

        private void btnVeterinario_Click(object sender, EventArgs e)
        {
            mostrarSubmenu(pnlVeterinario);
        }

        private void btnIngresoV_Click(object sender, EventArgs e)
        {
            AbrirenPanel(new FrmVeterinario());
            ocultarSubmenu();
        }

		private void button1_Click(object sender, EventArgs e)
		{
			mostrarSubmenu(pnlMascota);
		}

		private void btnIngresoM_Click(object sender, EventArgs e)
		{
			AbrirenPanel(new FrmMascota());
			ocultarSubmenu();
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void btnInformeC_Click(object sender, EventArgs e)
		{
			AbrirenPanel(new FrmInformeIngreso());
			ocultarSubmenu();
		}

		private void btnInformeP_Click(object sender, EventArgs e)
		{
			AbrirenPanel(new FrmInformeProducto());
			ocultarSubmenu();
		}

		private void btnInformeV_Click(object sender, EventArgs e)
		{
			AbrirenPanel(new FrmInformeVeterinario());
			ocultarSubmenu();
		}

		private void btnInformeM_Click(object sender, EventArgs e)
		{
			AbrirenPanel(new FrmInformeMascota());
			ocultarSubmenu();
		}

		private void FrmIngreso_Load(object sender, EventArgs e)
		{

		}

		private void button1_Click_1(object sender, EventArgs e)
		{
            AbrirenPanel(new FrmInformeOrden());
            ocultarSubmenu();
		}

		private void btnOrden_Click_1(object sender, EventArgs e)
		{
            mostrarSubmenu(pnlOrden);
		}

		private void btnIngresoOrden_Click(object sender, EventArgs e)
		{
            AbrirenPanel(new FrmOrdenCompra());
            ocultarSubmenu();
		}

		private void btnCitas_Click(object sender, EventArgs e)
		{
            mostrarSubmenu(pnlCitas);
		}

		private void btnInformecitas_Click(object sender, EventArgs e)
		{
            AbrirenPanel(new FrmInformeCitas());
            ocultarSubmenu();
		}

		private void btnCi_Click(object sender, EventArgs e)
		{
            AbrirenPanel(new FrmCitas());  
            ocultarSubmenu();
		}
	}
}
