using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class Conexion : IDisposable
    {
        private SqlConnection conexion;
        private SqlTransaction transaccion;
        private string cadenaConexion;

        public Conexion()
        {
            cadenaConexion = "Server=localhost;Database=EjemploDB;User Id=sa;Password=sapassword;Trusted_Connection=False;Encrypt=True;TrustServerCertificate=True;";
        }

        public Conexion(string cadena)
        {
            cadenaConexion = cadena;
        }

        private SqlConnection ObtenerConexion()
        {
            if (conexion == null)
            {
                conexion = new SqlConnection(cadenaConexion);
            }

            if (conexion.State != ConnectionState.Open)
            {
                conexion.Open();
            }

            return conexion;
        }

        public void CerrarConexion()
        {
            if (conexion != null && conexion.State == ConnectionState.Open)
            {
                conexion.Close();
            }
        }

        // Método para ejecutar consultas SELECT y retornar DataTable
        public DataTable EjecutarConsulta(string consulta, SqlParameter[] parametros = null)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlCommand comando = new SqlCommand(consulta, ObtenerConexion()))
                {
                    if (parametros != null)
                    {
                        comando.Parameters.AddRange(parametros);
                    }

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
                    {
                        adaptador.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar consulta: " + ex.Message);
            }
            finally
            {
                CerrarConexion();
            }

            return dataTable;
        }

        // Método para ejecutar consultas SELECT y retornar List de objetos (usando reflexión)
        public List<T> EjecutarConsulta<T>(string consulta, Func<IDataReader, T> mapper, SqlParameter[] parametros = null) where T : class
        {
            Console.WriteLine(consulta);
            List<T> lista = new List<T>();

            try
            {
                using (SqlCommand comando = new SqlCommand(consulta, ObtenerConexion()))
                {
                    if (parametros != null)
                    {
                        comando.Parameters.AddRange(parametros);
                    }

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(mapper(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar consulta: " + ex.Message);
            }
            finally
            {
                CerrarConexion();
            }

            return lista;
        }

        // Método para ejecutar comandos INSERT, UPDATE, DELETE
        public int EjecutarComando(string comandoSql, SqlParameter[] parametros = null)
        {
            int filasAfectadas = 0;

            try
            {
                using (SqlCommand comando = new SqlCommand(comandoSql, ObtenerConexion()))
                {
                    if (parametros != null)
                    {
                        comando.Parameters.AddRange(parametros);
                    }

                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar comando: " + ex.Message);
            }
            finally
            {
                CerrarConexion();
            }

            return filasAfectadas;
        }

        // Método para ejecutar consultas escalares (retornan un solo valor)
        public object EjecutarEscalar(string consulta, SqlParameter[] parametros = null)
        {
            object resultado = null;

            try
            {
                using (SqlCommand comando = new SqlCommand(consulta, ObtenerConexion()))
                {
                    if (parametros != null)
                    {
                        comando.Parameters.AddRange(parametros);
                    }

                    resultado = comando.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar escalar: " + ex.Message);
            }
            finally
            {
                CerrarConexion();
            }

            return resultado;
        }

        // Métodos para manejo de transacciones
        public void IniciarTransaccion()
        {
            transaccion = ObtenerConexion().BeginTransaction();
        }

        public void ConfirmarTransaccion()
        {
            transaccion?.Commit();
            transaccion = null;
        }

        public void RevertirTransaccion()
        {
            transaccion?.Rollback();
            transaccion = null;
        }

        // Implementación de IDisposable
        public void Dispose()
        {
            if (transaccion != null)
            {
                transaccion.Dispose();
                transaccion = null;
            }

            if (conexion != null)
            {
                if (conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
                conexion.Dispose();
                conexion = null;
            }
        }
    }
}
