using BLL;
using Entidades;
namespace APP
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
            InicializarColumnas();
            LlenarDGV();
            //dgvUsers.DataSource = new UserBLL().ObtenerUsuariosDataTable();
        }
        private void InicializarColumnas()
        {
            dgvUsers.Columns.Add("Id", "ID");
            dgvUsers.Columns.Add("Email", "EMAIL");
            dgvUsers.Columns.Add("Passwd", "PASSWORD");
            dgvUsers.Columns.Add("Active", "STATE");
        }

        private void LlenarDGV()
        {
            dgvUsers.Rows.Clear();
            int index = 0;
            foreach (User usuario in new UserBLL().ObtenerUsuariosList())
            {
                dgvUsers.Rows.Add(usuario.Id, usuario.Email, usuario.Passwd, usuario.Active);
                dgvUsers.Rows[index++].Tag = usuario;
            }
        }

        private void btnMenuCreateUser_Click(object sender, EventArgs e)
        {
            new frmCreateUser().ShowDialog();
            LlenarDGV();
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            User updateUser = (User)dgvUsers.Rows[e.RowIndex].Tag;
            new frmUpdateUser(updateUser).ShowDialog();
            LlenarDGV();
        }
    }
}
