using JoJosInventory.Data;

namespace JoJosInventory.Classes
{
    /// <summary>
    /// Operaciones de cuenta (login, cambio de contraseña, recuperación) y, en la app de
    /// escritorio, la sesión del usuario actual.
    /// <para>
    /// La web NO debe usar <see cref="Instance"/> ni las propiedades de identidad de aquí: en
    /// un servidor esos campos estáticos serían compartidos por todas las peticiones. La web
    /// construye esta clase por petición y guarda la identidad en los claims de la cookie.
    /// </para>
    /// </summary>
    public class BcLogin
    {
        private static BcLogin? instance = null;

        // Identidad del usuario. Solo tiene sentido en el escritorio: un proceso, un usuario.
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ACLs { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;

        private readonly DbSingleton myDb;

        public BcLogin(DbSingleton db)
        {
            myDb = db;
        }

        public bool SetUserNameEmail(string UserName, string Email, string id)
        {
            return myDb.SetUserNameEmail(UserName, Email, id);
        }
        public bool SetNewPassword(string id, string password)
        {
            return myDb.SetNewPassword(id, password);
        }

        public string CheckReset(string email, string code)
        {
            return myDb.CheckReset(email, code);
        }
        public bool ForgotPassword(string email)
        {
            Random random = new Random();
            int code = random.Next(100000, 1000000);
            bool f = myDb.ForgotPassword(email, code.ToString());
            if (f) Classes.UtilityClass.SendEmail(email, "Recovery code", code.ToString());
            return f;
        }

        /// <summary>
        /// Valida credenciales y devuelve la identidad, o null. No guarda nada: para eso está
        /// <see cref="SignIn"/>, que es lo que usa el escritorio.
        /// </summary>
        public AuthenticatedUser? Authenticate(string username, string password)
        {
            return myDb.Login(username, password);
        }

        /// <summary>
        /// Autentica y, si las credenciales son válidas, guarda la identidad en esta instancia.
        /// Es el camino del escritorio, donde esta instancia es la sesión del proceso.
        /// </summary>
        public bool SignIn(string username, string password)
        {
            AuthenticatedUser? user = Authenticate(username, password);
            if (user == null) { return false; }

            Id = user.Id;
            Username = user.Username;
            Email = user.Email;
            ACLs = user.ACLs;
            return true;
        }

        /// <summary>Olvida la identidad guardada. El escritorio nunca lo hacía: cerrar sesión era cerrar el proceso.</summary>
        public void SignOut()
        {
            Id = Username = Email = ACLs = string.Empty;
        }

        /// <summary>
        /// Instancia de proceso, para la app de escritorio. La web no debe usarla.
        /// </summary>
        public static BcLogin Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcLogin(DbSingleton.Instance);
                }
                return instance;
            }
        }

    }
}
