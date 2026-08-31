using MudBlazor;
using JoJosInventory.Web.Components.Shared;

namespace JoJosInventory.Web;

public static class DialogExtensions
{
    /// <summary>
    /// Pide confirmación y devuelve true si el usuario acepta. Reemplaza a
    /// IDialogService.ShowMessageBox, que MudBlazor 9 ya no expone.
    /// </summary>
    public static async Task<bool> ConfirmAsync(
        this IDialogService dialogs, string title, string message, string confirmText = "Confirmar")
    {
        var parametros = new DialogParameters<ConfirmDialog>
        {
            { x => x.Message, message },
            { x => x.ConfirmText, confirmText },
        };
        var dlg = await dialogs.ShowAsync<ConfirmDialog>(title, parametros);
        var resultado = await dlg.Result;
        return resultado is { Canceled: false };
    }
}
