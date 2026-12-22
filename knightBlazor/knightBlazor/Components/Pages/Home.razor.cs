using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace knightBlazor.Components.Pages; // Garde ton namespace actuel

public partial class Home : IAsyncDisposable
{
    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private IJSObjectReference? _jsModule;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            // Vérifie le chemin selon ton dossier (ex: ./Components/Pages/Home.razor.js ou ./Pages/Home.razor.js)
            _jsModule = await JS.InvokeAsync<IJSObjectReference>("import", "./Components/Pages/Home.razor.js");
            await _jsModule.InvokeVoidAsync("startHomeMusic");
        }
    }

    private async Task Start()
    {
        if (_jsModule is not null)
        {
            // lance le bruitage de départ
            await _jsModule.InvokeVoidAsync("playStartSound");
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_jsModule is not null)
        {
            try
            {
                await _jsModule.InvokeVoidAsync("stopHomeMusic");
                await _jsModule.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Ignoré si l'utilisateur ferme l'onglet
            }
        }
    }
}
