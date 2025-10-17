using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EntidadesAlmacen;
using LogicaNegocio;

namespace Almacenes
{
    public partial class FrmLogin : Form
    {
        public UsuarioManejador _usuarioManejador;
        
        public FrmLogin()
        {
            InitializeComponent();
            _usuarioManejador = new UsuarioManejador();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = TxtUsuario.Text;
            string clave = TxtPassword.Text;

            var resultado = _usuarioManejador.ValidarLogin(usuario, clave);
            if(resultado.EsValido)
            {
                MenuPrincipal m = new MenuPrincipal(resultado.UsuarioEncontrado);
                m.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(resultado.Mensaje,"Error en login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
