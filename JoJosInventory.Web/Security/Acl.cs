namespace JoJosInventory.Web.Security;

/// <summary>
/// Los códigos ACL de la tabla <c>ACL</c>. Son los mismos 9 que usa el escritorio.
/// <para>
/// En el escritorio estos códigos solo deciden si se ve un botón del menú
/// (<c>MainForm.cs</c>), y con una comparación por subcadena sobre la cadena unida por comas.
/// Aquí se emiten como claims individuales y se comparan por token, y cada página lleva su
/// propia policy: la visibilidad del menú deja de ser el control de acceso.
/// </para>
/// </summary>
public static class Acl
{
    public const string AdminUsers = "Au";
    public const string BaseMaterials = "Bm";
    public const string PrintedProducts = "Pp";
    public const string Damaged = "Dm";
    public const string ManufacturingOrders = "Mo";
    public const string CustomerOrders = "Co";
    public const string CategoriesCities = "Cc";
    public const string Customers = "Cu";
    public const string Reports = "Rp";

    /// <summary>Tipo de claim con el que se emite cada código.</summary>
    public const string ClaimType = "acl";

    public static readonly string[] All =
    {
        AdminUsers, BaseMaterials, PrintedProducts, Damaged,
        ManufacturingOrders, CustomerOrders, CategoriesCities, Customers, Reports,
    };
}
