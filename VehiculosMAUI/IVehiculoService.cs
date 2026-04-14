using System.Collections.ObjectModel;
using VehiculosMAUI.Entities;

namespace VehiculosMAUI
{
    public interface IVehiculoService
    {
        Task<ObservableCollection<Vehiculo>> GetAllVehiculosAsync();
    }
}