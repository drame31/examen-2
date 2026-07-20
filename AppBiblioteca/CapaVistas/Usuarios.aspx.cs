using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppBiblioteca.CapaVistas
{
    public partial class Usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        // Leer: muestra todos los usuarios en el GridView
        protected void LlenarGrid()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("SELECT cedula, nombre, edad FROM Usuario", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        // Consultar: busca un usuario por cedula
        protected void consultarconfiltro()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("SELECT cedula, nombre, edad FROM Usuario WHERE cedula = @cedula", con))
            {
                cmd.Parameters.AddWithValue("@cedula", txtcedula.Text);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        // Crear: inserta un usuario (aca si se pide la cedula porque es la llave primaria)
        protected void IngresarUsuario()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO Usuario (cedula, nombre, edad) VALUES (@cedula, @nombre, @edad)", con))
            {
                cmd.Parameters.AddWithValue("@cedula", txtcedula.Text);
                cmd.Parameters.AddWithValue("@nombre", txtnombre.Text);
                cmd.Parameters.AddWithValue("@edad", txtedad.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LlenarGrid();
        }

        // Actualizar: cambia nombre y edad buscando por cedula
        protected void ActualizarUsuario()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("UPDATE Usuario SET nombre = @nombre, edad = @edad WHERE cedula = @cedula", con))
            {
                cmd.Parameters.AddWithValue("@cedula", txtcedula.Text);
                cmd.Parameters.AddWithValue("@nombre", txtnombre.Text);
                cmd.Parameters.AddWithValue("@edad", txtedad.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LlenarGrid();
        }

        // Eliminar: borra el usuario por cedula
        protected void BorrarUsuario()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Usuario WHERE cedula = @cedula", con))
            {
                cmd.Parameters.AddWithValue("@cedula", txtcedula.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LlenarGrid();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            IngresarUsuario();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarUsuario();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            BorrarUsuario();
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            consultarconfiltro();
        }
    }
}
