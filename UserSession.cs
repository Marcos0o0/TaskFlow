using System;

namespace TaskFlow
{
    /// <summary>
    /// Clase estática para mantener la sesión del usuario autenticado
    /// </summary>
    public static class UserSession
    {
        public static int IdUsuario { get; set; }
        public static string Username { get; set; }

        /// <summary>
        /// Devuelve true si hay un usuario autenticado
        /// </summary>
        public static bool IsLoggedIn => IdUsuario > 0;

        /// <summary>
        /// Inicia sesión asignando valores
        /// </summary>
        public static void Login(int idUsuario, string username)
        {
            IdUsuario = idUsuario;
            Username = username;
        }

        /// <summary>
        /// Limpia la sesión del usuario
        /// </summary>
        public static void Logout()
        {
            IdUsuario = 0;
            Username = string.Empty;
        }
    }
}
