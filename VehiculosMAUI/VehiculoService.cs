using System.Collections.ObjectModel;
using System.Net.Http.Json;
using VehiculosMAUI.Entities;

namespace VehiculosMAUI
{
    public class VehiculoService : IVehiculoService
    {
        private readonly HttpClient _httpClient;

        public VehiculoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ObservableCollection<Vehiculo>> GetAllVehiculosAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("vehiculo");
                if (response.IsSuccessStatusCode)
                {
                    var vehiculos = await response.Content.ReadFromJsonAsync<List<Vehiculo>>();
                    return new ObservableCollection<Vehiculo>(vehiculos ?? new List<Vehiculo>());
                }
                else
                {
                    // Manejar error, por ejemplo, mostrar mensaje
                    return new ObservableCollection<Vehiculo>();
                }
            }
            catch (Exception ex)
            {
                // Log error
                return new ObservableCollection<Vehiculo>();
            }
        }
    }
}