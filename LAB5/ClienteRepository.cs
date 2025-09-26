using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WpfApp1
{
    public class Cliente
    {
        public string IdCliente { get; set; }
        public string NombreCompañia { get; set; }   // ✅ corregido
        public string NombreContacto { get; set; }
        public string CargoContacto { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Region { get; set; }
        public string CodPostal { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
    }

    public class ClienteRepository
    {
        private string connectionString =
            "Server=LAB1502-014\\SQLEXPRESS;Database=Neptuno;User Id=dd;Password=1234567;";

        // INSERTAR
        public void InsertarCliente(string idCliente, string nombreCompañia, string nombreContacto,
                                    string cargoContacto, string direccion, string ciudad,
                                    string region, string codPostal, string pais,
                                    string telefono, string fax)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_InsertarCliente", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@idCliente", idCliente);
                    command.Parameters.AddWithValue("@NombreCompañia", nombreCompañia);   // ✅
                    command.Parameters.AddWithValue("@NombreContacto", (object)nombreContacto ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CargoContacto", (object)cargoContacto ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Direccion", (object)direccion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Ciudad", (object)ciudad ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Region", (object)region ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CodPostal", (object)codPostal ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Pais", (object)pais ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Telefono", (object)telefono ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Fax", (object)fax ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

        // LISTAR
        public List<Cliente> ListarClientes()
        {
            var lista = new List<Cliente>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_ListarClientes", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Cliente
                            {
                                IdCliente = reader["IdCliente"].ToString(),
                                NombreCompañia = reader["NombreCompañia"].ToString(),   // ✅
                                NombreContacto = reader["NombreContacto"].ToString(),
                                CargoContacto = reader["CargoContacto"].ToString(),
                                Direccion = reader["Direccion"].ToString(),
                                Ciudad = reader["Ciudad"].ToString(),
                                Region = reader["Region"].ToString(),
                                CodPostal = reader["CodPostal"].ToString(),
                                Pais = reader["Pais"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Fax = reader["Fax"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        // BUSCAR
        public List<Cliente> BuscarClientesPorNombre(string nombreCompañia)
        {
            var lista = new List<Cliente>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_BuscarClientesPorNombre", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@NombreCompañia", nombreCompañia);   // ✅

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Cliente
                            {
                                IdCliente = reader["IdCliente"].ToString(),
                                NombreCompañia = reader["NombreCompañia"].ToString(),   // ✅
                                NombreContacto = reader["NombreContacto"].ToString(),
                                CargoContacto = reader["CargoContacto"].ToString(),
                                Direccion = reader["Direccion"].ToString(),
                                Ciudad = reader["Ciudad"].ToString(),
                                Region = reader["Region"].ToString(),
                                CodPostal = reader["CodPostal"].ToString(),
                                Pais = reader["Pais"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                Fax = reader["Fax"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        // ACTUALIZAR
        public void ActualizarCliente(string idCliente, string nombreCompañia, string nombreContacto,
                                      string cargoContacto, string direccion, string ciudad,
                                      string region, string codPostal, string pais,
                                      string telefono, string fax)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_ActualizarCliente", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@idCliente", idCliente);
                    command.Parameters.AddWithValue("@NombreCompañia", nombreCompañia);   // ✅
                    command.Parameters.AddWithValue("@NombreContacto", (object)nombreContacto ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CargoContacto", (object)cargoContacto ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Direccion", (object)direccion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Ciudad", (object)ciudad ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Region", (object)region ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CodPostal", (object)codPostal ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Pais", (object)pais ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Telefono", (object)telefono ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Fax", (object)fax ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }

        // ELIMINAR
        public void EliminarCliente(string idCliente)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("USP_EliminarCliente", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@idCliente", idCliente);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
