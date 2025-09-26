using System;
using System.Data;
using System.Data.SqlClient;

namespace WpfApp1
{
    public class CategoriaRepository
    {
        // 🔹 Cambia la cadena de conexión según tu servidor y base de datos
        private string connectionString = "Server=LAB1502-014\\SQLEXPRESS;Database=Neptuno;User Id=dd;Password=1234567;";


        public void InsertarCategoria(int idCategoria, string nombre, string descripcion, string codigoCategoria)
        {
            try
            {
                // Crear y abrir la conexión
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Crear el comando SQL para llamar al procedimiento almacenado
                    using (SqlCommand command = new SqlCommand("USP_InsertarCategorias", connection))
                    {
                        // Especificar que es un procedimiento almacenado
                        command.CommandType = CommandType.StoredProcedure;

                        // Agregar los parámetros
                        command.Parameters.AddWithValue("@IdCategoria", idCategoria);
                        command.Parameters.AddWithValue("@nombre", nombre);
                        command.Parameters.AddWithValue("@descripcion", descripcion);
                        command.Parameters.AddWithValue("@codigoCategoria", codigoCategoria);

                        // Ejecutar el procedimiento almacenado
                        int rowsAffected = command.ExecuteNonQuery();

                        // Mostrar resultado (en consola o en WPF podrías usar MessageBox)
                        Console.WriteLine("Filas insertadas: " + rowsAffected);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al insertar categoría: " + ex.Message);
            }
        }
    }
}
