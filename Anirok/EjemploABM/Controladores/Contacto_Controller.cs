using EjemploABM.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace EjemploABM.Controladores
{
    internal static class Contacto_Controller
    {
        public static List<Contacto> ObtenerTodos()
        {
            var resultado = new List<Contacto>();
            DB_Controller.AsegurarTablasWeb();
            const string query = "SELECT id, asunto, email, mensaje, fecha, estado FROM dbo.contacto ORDER BY fecha DESC";
            using (var connection = DB_Controller.CrearConexion())
            using (var command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultado.Add(new Contacto
                            {
                                Id = Convert.ToInt32(reader.GetValue(0)),
                                Asunto = reader.IsDBNull(1) ? "" : Convert.ToString(reader.GetValue(1)),
                                Email = reader.IsDBNull(2) ? "" : Convert.ToString(reader.GetValue(2)),
                                Mensaje = reader.IsDBNull(3) ? "" : Convert.ToString(reader.GetValue(3)),
                                Fecha = reader.IsDBNull(4) ? DateTime.MinValue : Convert.ToDateTime(reader.GetValue(4)),
                                Estado = reader.IsDBNull(5) ? "Pendiente" : Convert.ToString(reader.GetValue(5))
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("No se pudieron cargar las consultas. Verificá que exista la tabla contacto.", ex);
                }
            }
            return resultado;
        }
    }
}
