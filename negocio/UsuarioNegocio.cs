using datos;
using dominio;
using System;

namespace negocio
{
    public class UsuarioNegocio
    {
        public Usuario Login(string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pass))
            {
                return null;
            }

            UsuarioDatos datosUsuario = new UsuarioDatos();
            Usuario usuario = datosUsuario.Login(user.Trim());

            if (usuario == null)
            {
                return null;
            }

            bool contraseñaCorrecta = SeguridadContraseña.VerificarContraseña(pass, usuario.Contraseña);

            if (contraseñaCorrecta)
            {
                usuario.Contraseña = null;
                return usuario;
            }

            return null;
        }

    }
}