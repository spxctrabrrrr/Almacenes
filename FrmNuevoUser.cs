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
using AccesoDatoss;

namespace Almacenes
{
    public partial class FrmNuevoUser : Form
    {
        private Conexion _conexion;
        private const string ConnectionStringName = "MySQLConexion";
        private Usuario _usuarioExistente;
        public FrmNuevoUser()
        {
            InitializeComponent();
            _conexion = new Conexion(ConnectionStringName);

        }

        // Constructor para EDITAR usuario
        public FrmNuevoUser(Usuario usuario) : this()
        {
            _usuarioExistente = usuario;
            TxtNombre.Text = usuario.NombreUsuario;
            TxtClave.Text = usuario.Clave;
            TxtEmail.Text = usuario.Email;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (_usuarioExistente == null)
            {
                // Si no hay usuario existente, insertar uno nuevo
                _conexion.Comando($"INSERT INTO usuarios (NombreUsuario, Clave, Email) VALUES ('{TxtNombre.Text}', '{TxtClave.Text}', '{TxtEmail.Text}')");
                MessageBox.Show("Usuario agregado correctamente");
            }
            else
            {
                // Si hay usuario, actualizarlo
                _conexion.Comando($"UPDATE usuarios SET NombreUsuario = '{TxtNombre.Text}', Clave = '{TxtClave.Text}', Email = '{TxtEmail.Text}' WHERE Id = {_usuarioExistente.Id}");
                MessageBox.Show("Usuario actualizado correctamente");
            }

            Close();
        }
    }
}
