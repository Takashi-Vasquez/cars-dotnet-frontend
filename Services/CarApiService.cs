using cars_dotnet_frontend.Configuration;
using cars_dotnet_frontend.Models.Cars;
using CarsAPI.Application.DTOs;
using Microsoft.Extensions.Options;

namespace cars_dotnet_frontend.Services
{
    public class CarApiService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public CarApiService(HttpClient http, IOptions<ApiSettings> config)
        {
            _http = http;
            _baseUrl = config.Value.BaseUrl;
        }

        public async Task<List<CarViewModel>> GetAllAsync(string marca, string modelo, int? anio, string tipo)
        {
            try
            {

                var url = $"{_baseUrl}/cars?";

                if (!string.IsNullOrEmpty(marca)) url += $"Marca={marca}&";
                if (!string.IsNullOrEmpty(modelo)) url += $"Modelo={modelo}&";
                if (anio.HasValue) url += $"Anio={anio}&";
                if (!string.IsNullOrEmpty(tipo)) url += $"Tipo={tipo}&";

                var result = await _http.GetFromJsonAsync<ApiResponse<PagedResult<CarViewModel>>>(url);
                return result?.Data.Items ?? new List<CarViewModel>();
            }
            catch (Exception)
            {
                throw new Exception("Ocurrió un error inesperado");
            }
        }

        public async Task<CarViewModel> GetByIdAsync(int id)
        {
            try
            {
                var res = await _http.GetFromJsonAsync<ApiResponse<CarViewModel>>($"{_baseUrl}/cars/{id}");
                return res?.Data;
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task CreateAsync(CarViewModel model)
        {
            try
            {
                await _http.PostAsJsonAsync($"{_baseUrl}/cars", model);
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task UpdateAsync(int id, CarViewModel model)
        {
            try
            {
                await _http.PatchAsJsonAsync($"{_baseUrl}/cars/{id}", model);
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                await _http.DeleteAsync($"{_baseUrl}/cars/{id}");
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }
    }

    public class ApiResponse<T>
    {
        public T Data { get; set; }
    }
}
