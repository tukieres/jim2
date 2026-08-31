namespace JoJosInventory.Classes
{
    /// <summary>
    /// Identidad devuelta por una autenticación correcta.
    /// <para>
    /// Existe para separar dos cosas que estaban fusionadas: <c>DbSingleton.Login</c> validaba
    /// las credenciales y, desde la capa de datos, escribía directamente en el singleton
    /// <see cref="BcLogin"/>. Eso ata la autenticación a un único usuario por proceso — correcto
    /// en escritorio, imposible en un servidor web con peticiones concurrentes.
    /// </para>
    /// <para>
    /// Ahora la capa de datos devuelve la identidad y quien llama decide dónde guardarla: el
    /// escritorio en <see cref="BcLogin"/>, la web en los claims de la cookie.
    /// </para>
    /// </summary>
    public class AuthenticatedUser
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        /// <summary>Códigos ACL del usuario, separados por coma. Vacío si no tiene rol activo.</summary>
        public string ACLs { get; set; } = string.Empty;

        /// <summary>Los códigos ACL como tokens, sin vacíos. Para comparar por token y no por subcadena.</summary>
        public IEnumerable<string> AclCodes =>
            ACLs.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
