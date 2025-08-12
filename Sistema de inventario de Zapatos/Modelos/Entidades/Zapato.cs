using Modelos.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Modelos.Entidades
{
    public class Zapato
    {
        private int idZapato;
        private int idCategoria;
        private string nombre;
        private double precio;
        private string imagenURL;
        private DateTime fechaCreacion;

        public int IdZapato { get => idZapato; set => idZapato = value; }
        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public double Precio { get => precio; set => precio = value; }
        public string ImagenURL { get => imagenURL; set => imagenURL = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }

        public static DataTable cargarZapatos()
        {
            try
            {
                SqlConnection conection = ConexionDB.conectar();
                string cadena = "select * from vistaCategoria;";
                SqlDataAdapter add = new SqlDataAdapter(cadena, conection);
                DataTable tablaVirtual = new DataTable();   
                add.Fill(tablaVirtual);
                return tablaVirtual;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al Cargar datos"+ex);
                return null;
            }

           

        }
        public bool insertarZapatos()
        {

            try
            {
                SqlConnection conexion = ConexionDB.conectar();
                string consultaQuery = "INSERT INTO Zapatos (CategoriaId, Nombre, Precio, ImagenURL, fechaCreacion) values(@CategoriaId, @Nombre, @Precio, @ImagenURL, @fechaCreacion);";
                SqlCommand insertar = new SqlCommand(consultaQuery, conexion);

                insertar.Parameters.AddWithValue("@Nombre", nombre);
                insertar.Parameters.AddWithValue("@CategoriaId", idCategoria);
                insertar.Parameters.AddWithValue("@Precio", precio);
                insertar.Parameters.AddWithValue("@ImagenURL", imagenURL);
                insertar.Parameters.AddWithValue("@fechaCreacion", fechaCreacion);
                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verifica si la consulta Query Esta Correcta" + ex);
                return false;
            }

        }
                    //Metodo de Eliminar Registro
        public bool eliminarZapatos(int id)
        {
            SqlConnection conexion = ConexionDB.conectar();
            string consultaDelete = "Delete from Zapatos  Where id=@id";
            SqlCommand delete = new SqlCommand(consultaDelete, conexion);
            delete.Parameters.AddWithValue("@id",id);
            delete.ExecuteNonQuery();
            if (delete.ExecuteNonQuery()>0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool actualizarZapato()
        {
            try
            {
                SqlConnection conexion = ConexionDB.conectar();
                string consultaUpdate = "UPDATE Zapatos set nombre=@nombre,precio=@precio,categoriaID=@idcategoria, imagenurl=@imagenurl, fechaCreacion=@fecha where id=@id";
                SqlCommand actualizar = new SqlCommand(consultaUpdate, conexion);
                actualizar.Parameters.AddWithValue("@nombre", nombre);
                actualizar.Parameters.AddWithValue("@precio", precio);
                actualizar.Parameters.AddWithValue("@idcategoria", idCategoria);
                actualizar.Parameters.AddWithValue("@imagenurl", imagenURL);
                actualizar.Parameters.AddWithValue("@fecha", fechaCreacion);
                actualizar.Parameters.AddWithValue("@id",IdZapato);
                actualizar.ExecuteNonQuery();
                MessageBox.Show("Datos Actualizados", "Actualizar");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar los datos" + ex);
                return false;
            }
        }

        public static DataTable Buscar(string termino)
        {
            SqlConnection conexion = ConexionDB.conectar();
            string comando = "SELECT zapatos.id, zapatos.nombre, zapatos.precio, zapatos.imagenURL, zapatos.fechaCreacion, categorias.nombre as Categoria FROM Zapatos INNER JOIN Categorias ON Zapatos.CategoriaId = Categorias.Id WHERE zapatos.nombre LIKE @termino";


            SqlDataAdapter adapter = new SqlDataAdapter(comando, conexion);
            adapter.SelectCommand.Parameters.AddWithValue("@termino", "%" + termino + "%");

            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}
