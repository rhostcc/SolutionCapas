using BLL;
using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace APP
{
    public partial class frmUpdateUser : Form
    {
        private User updateUser;
        //public frmUpdateUser()
        //{
        //    InitializeComponent();
        //}

        public frmUpdateUser(User user)
        {
            InitializeComponent();
            this.updateUser = user;
            LlenarEstado();
            CargarDatos();
        }

        public void LlenarEstado()
        {
            cboxActive.Items.Add("Activo");
            cboxActive.Items.Add("Inactivo");
        }
        private void CargarDatos()
        {
            txtId.Text = updateUser.Id.ToString();
            txtEmail.Text = updateUser.Email;
            txtPasswd.Text = updateUser.Passwd;
            cboxActive.SelectedIndex = updateUser.Active ? 0 : 1;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            updateUser.Email = txtEmail.Text;
            updateUser.Passwd = txtPasswd.Text;
            updateUser.Active = cboxActive.SelectedItem.Equals("Activo") ? true : false;
            if(new UserBLL().Actualizar(updateUser))
            {
                MessageBox.Show("Modificacion exitosa");
            } else
            {
                MessageBox.Show("Error al modificar");
            }
            this.Close();
        }
    }
}
