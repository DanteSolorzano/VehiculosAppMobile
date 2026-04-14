using VehiculosMAUI.views;

namespace VehiculosMAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnVehiculosClicked(object sender, EventArgs e)
    {
        // Navega a la lista de vehículos
        await Navigation.PushAsync(new ListaVehiculosPage());
    }

    private async void OnMantenimientosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Mantenimientos());
    }

    private async void OnFallasClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Aviso", "Pantalla de Fallas en construcción", "OK");
    }

    private async void OnCatalogosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Catalogos());
    }
}
