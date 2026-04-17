using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace ProyectoClasePOO.Clases
{
    class cConexion
    {

		static private String CadenaConexion = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\luism\OneDrive\Documentos\IUE\POO\ProyectoClasePOO\ProyectoClasePOO\ProyectoClasePOO\dbVeterinaria.mdf";

		// definimos una variable para cargar la base de datos
		private SqlConnection Conexion = new SqlConnection(CadenaConexion);

        // metodo para abrir la base de datos

        public SqlConnection AbrirConexion()
        {
            if (Conexion.State == ConnectionState.Closed)
                
                Conexion.Open();
            return Conexion;
        }

        //Metodo para cerrar la base de datos

        public SqlConnection CerrarConexion()
        {
            if (Conexion.State == ConnectionState.Open)
                Conexion.Close();
            return Conexion;
        }
    }

    
}
