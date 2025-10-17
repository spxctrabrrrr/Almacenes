using AccesoDatoss;
using EntidadesAlmacen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almacenes
{
    public partial class FrmUsuarios : Form
    {
        private Conexion _conexion;
        private Usuario _usuario;
        private const string ConnectionStringName = "MySQLConexion";

        public FrmUsuarios(Usuario usuario)
        {
            InitializeComponent();
            _conexion = new Conexion(ConnectionStringName);
            _usuario = usuario;
        }
        int fila = 0, columna = 0;

        private void DtgDatos_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            fila = e.RowIndex;
            columna = e.ColumnIndex;
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            LblUsuario.Text = _usuario.NombreUsuario;
            productoToolStripMenuItem.Enabled = false;
            usuariosToolStripMenuItem.Enabled = false;
            salirToolStripMenuItem.Enabled = true;
            foreach (var permiso in _usuario.Permisos)
            {
                if (permiso.NombreModulo.Equals("productos", StringComparison.OrdinalIgnoreCase))
                {
                    productoToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }
                else if (permiso.NombreModulo.Equals("usuarios", StringComparison.OrdinalIgnoreCase))
                {
                    usuariosToolStripMenuItem.Enabled = permiso.PermisoLeerAbrir;
                }

            }
            DtgDatos.DataSource = _conexion.Consultar("select * from usuarios;", "usuarios").Tables[0];
            DtgDatos.AutoResizeColumns();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            FrmNuevoUser f = new FrmNuevoUser();
            f.Show();
        }

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            _conexion.Consultar("Select * from usuarios", "usuarios");
            DataSet ds = _conexion.Consultar("SELECT * FROM usuarios;", "usuarios");
            DtgDatos.DataSource = ds.Tables[0];
            DtgDatos.AutoResizeColumns();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void DtgDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = DtgDatos.Rows[e.RowIndex];

                // Crear un objeto Usuario con los datos seleccionados
                Usuario u = new Usuario
                {
                    Id = Convert.ToInt32(fila.Cells["Id"].Value),
                    NombreUsuario = fila.Cells["NombreUsuario"].Value.ToString(),
                    Clave = fila.Cells["Clave"].Value.ToString(),
                    Email = fila.Cells["Email"].Value.ToString()
                };

                // Pasar el objeto al formulario de edición
                FrmNuevoUser frmEditar = new FrmNuevoUser(u);
                frmEditar.ShowDialog();

                // Refrescar los datos después de editar
                DtgDatos.DataSource = _conexion.Consultar("SELECT * FROM usuarios;", "usuarios").Tables[0];
            }
        }

        private void BtnBorrar_Click(object sender, EventArgs e)
        {
            if (DtgDatos.CurrentRow != null)
            {
                int id = Convert.ToInt32(DtgDatos.CurrentRow.Cells["Id"].Value);
                string nombre = DtgDatos.CurrentRow.Cells["NombreUsuario"].Value.ToString();

                // Evitar borrar al usuario en sesión
                if (id == _usuario.Id)
                {
                    MessageBox.Show("No puedes eliminar el usuario que está en sesión.");
                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    $"¿Seguro que deseas eliminar al usuario '{nombre}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resultado == DialogResult.Yes)
                {
                    _conexion.Comando($"DELETE FROM usuarios WHERE Id = {id}");
                    MessageBox.Show("Usuario eliminado correctamente.");

                    // Refrescar datos en el DataGridView
                    DtgDatos.DataSource = _conexion.Consultar("SELECT * FROM usuarios;", "usuarios").Tables[0];
                    DtgDatos.AutoResizeColumns();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un usuario para eliminar.");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}
