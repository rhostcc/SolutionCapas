using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Entidades;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class UserDAL
    {
        private Conexion _conex;

        public UserDAL()
        {
            _conex = new Conexion();
        }

        // Obtener todos los usuarios
        public DataTable ObtenerUsuariosDataTable()
        {
            string sql = "SELECT Id, Email, Passwd, Active FROM Users";
            return _conex.EjecutarConsulta(sql);
        }
        public List<User> ObtenerUsuariosList()
        {
            string sql = "SELECT Id, Email, Passwd, Active FROM Users";
            return _conex.EjecutarConsulta<User>(sql, reader => new User()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Email = reader["Email"].ToString(),
                Passwd = reader["Passwd"].ToString(),
                Active = Convert.ToBoolean(reader["Active"])
            });
        }

        // Insertar Datos
        public int Insertar(User user)
        {
            string sql = @"INSERT INTO Users (Email, Passwd, Active)
                            VALUES (@Email, @Passwd, @Active); SELECT SCOPE_IDENTITY();";
            SqlParameter[] parametros =
            {
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@Passwd", user.Passwd),
                new SqlParameter("@Active", user.Active)
            };
            object respuesta = _conex.EjecutarEscalar(sql, parametros);
            return Convert.ToInt32(respuesta);
        }

        // Actualizar datos
        public bool Actualizar(User user)
        {
            string sql = @"UPDATE Users SET Email=@Email, Passwd=@Passwd, Active=@Active WHERE Id=@Id";
            SqlParameter[] parametros =
            {
                new SqlParameter("@Id", user.Id),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@Passwd", user.Passwd),
                new SqlParameter("@Active", user.Active)
            };
            int filasAfectadas = _conex.EjecutarComando(sql, parametros);
            return filasAfectadas > 0;
        }
    }
}
