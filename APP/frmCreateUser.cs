using BLL;
using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace APP
{
    public partial class frmCreateUser : Form
    {
        public frmCreateUser()
        {
            InitializeComponent();
            LlenarEstado();
        }

        public void LlenarEstado()
        {
            cboxActive.Items.Add("Activo");
            cboxActive.Items.Add("Inactivo");
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            User newUser = new User()
            {
                Email = txtEmail.Text,
                Passwd = txtPasswd.Text,
                Active = cboxActive.SelectedItem.ToString().Equals("Activo") ? true : false
            };
            int Id = new UserBLL().Insertar(newUser);
            MessageBox.Show($"El Id del nuevo usuario es: {Id}");
            this.Close();
        }
    }
}
