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
    public partial class Reservaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        // Leer: muestra las reservaciones con JOIN para ver los nombres en vez de solo los IDs
        protected void LlenarGrid()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            string sql = "SELECT r.IdLibro, l.nombre AS Libro, r.cedulaUsuario, u.nombre AS Usuario, r.fecha_reserva " +
                         "FROM Reservacion r " +
                         "INNER JOIN Libro l ON r.IdLibro = l.id " +
                         "INNER JOIN Usuario u ON r.cedulaUsuario = u.cedula";
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        // Consultar: busca las reservaciones de un libro
        protected void consultarconfiltro()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            string sql = "SELECT r.IdLibro, l.nombre AS Libro, r.cedulaUsuario, u.nombre AS Usuario, r.fecha_reserva " +
                         "FROM Reservacion r " +
                         "INNER JOIN Libro l ON r.IdLibro = l.id " +
                         "INNER JOIN Usuario u ON r.cedulaUsuario = u.cedula " +
                         "WHERE r.IdLibro = @idlibro";
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@idlibro", txtidlibro.Text);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        // Crear: inserta la reservacion. El IdLibro y la cedula deben existir o la BD la rechaza
        protected void IngresarReservacion()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO Reservacion (IdLibro, cedulaUsuario, fecha_reserva) VALUES (@idlibro, @cedula, @fecha)", con))
            {
                cmd.Parameters.AddWithValue("@idlibro", txtidlibro.Text);
                cmd.Parameters.AddWithValue("@cedula", txtcedula.Text);
                cmd.Parameters.AddWithValue("@fecha", txtfecha.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LlenarGrid();
        }

        // Actualizar: cambia la fecha identificando la reservacion por libro + usuario
        protected void ActualizarReservacion()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("UPDATE Reservacion SET fecha_reserva = @fecha WHERE IdLibro = @idlibro AND cedulaUsuario = @cedula", con))
            {
                cmd.Parameters.AddWithValue("@idlibro", txtidlibro.Text);
                cmd.Parameters.AddWithValue("@cedula", txtcedula.Text);
                cmd.Parameters.AddWithValue("@fecha", txtfecha.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LlenarGrid();
        }

        // Eliminar: borra la reservacion por libro + usuario
        protected void BorrarReservacion()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Reservacion WHERE IdLibro = @idlibro AND cedulaUsuario = @cedula", con))
            {
                cmd.Parameters.AddWithValue("@idlibro", txtidlibro.Text);
                cmd.Parameters.AddWithValue("@cedula", txtcedula.Text);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            LlenarGrid();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lmensaje.Text = "";
            try
            {
                IngresarReservacion();
            }
            catch (SqlException)
            {
                // se cae aca cuando el IdLibro o la cedula no existen (llave foranea)
                lmensaje.Text = "El libro o el usuario no existen. Verifica que esten guardados antes de reservar.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lmensaje.Text = "";
            try
            {
                ActualizarReservacion();
            }
            catch (SqlException)
            {
                lmensaje.Text = "No se pudo actualizar la reservacion.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lmensaje.Text = "";
            BorrarReservacion();
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            lmensaje.Text = "";
            consultarconfiltro();
        }
    }
}
