namespace JoJosInventory.Classes
{
    /// <summary>
    /// Helpers de interfaz que solo tienen sentido en la app de escritorio. Se separaron de
    /// <see cref="UtilityClass"/> (ahora en JoJosInventory.Core) porque dependen de WinForms
    /// y habrían impedido compartir esa clase con la web.
    /// </summary>
    public static class UiUtility
    {
        /// <summary>
        /// Handler de KeyPress que solo deja escribir dígitos. Devuelve true para descartar
        /// la tecla, que es lo que espera <c>KeyPressEventArgs.Handled</c>.
        /// </summary>
        public static bool Quantity_KeyPress(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                return true;
            }
            return false;
        }
    }
}
