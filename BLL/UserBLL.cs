using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using DAL;
using Entidades;

namespace BLL
{
    public class UserBLL
    {
        private UserDAL userDAL;
      
        // Constructor
        public UserBLL()
        {
            this.userDAL = new UserDAL();
        }

        // Metodo SELECT
        public DataTable ObtenerUsuariosDataTable()
        {
            return this.userDAL.ObtenerUsuariosDataTable();
        }
        public List<User> ObtenerUsuariosList()
        {
            return this.userDAL.ObtenerUsuariosList();
        }

        // Metodo INSERT
        public int Insertar(User user)
        {
            return userDAL.Insertar(user);
        }

        // Metodo UPDATE
        public bool Actualizar(User user)
        {
            return userDAL.Actualizar(user);
        }
    }
}
