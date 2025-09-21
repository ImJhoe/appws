using AppWS.Models;
using AppWS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace AppWS
{
    public partial class MainPage : ContentPage
    {

        private ApiService _apiService;

        public MainPage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LoadAutos();
        }

        private async Task LoadAutos()
        {
            var autos = await _apiService.GetAutosAsync();
            AutoListView.ItemsSource = autos;
        }

        private async void AddAuto(object sender, EventArgs e)
        {
            string marca = await DisplayPromptAsync("Agregar Auto", "Ingrese la marca:");
            string modelo = await DisplayPromptAsync("Agregar Auto", "Ingrese el modelo:");
            string anioStr = await DisplayPromptAsync("Agregar Auto", "Ingrese el año:");

            if (int.TryParse(anioStr, out int anio))
            {
                var auto = new Auto { Marca = marca, Modelo = modelo, Anio = anio };
                await _apiService.AddAutoAsync(auto);
                await LoadAutos();
            }
            else
            {
                await DisplayAlert("Error", "Año inválido", "OK");
            }
        }

        private async void UpdateAuto(object sender, EventArgs e)
        {
            string idStr = await DisplayPromptAsync("Actualizar Auto", "Ingrese el ID del auto a actualizar:");
            if (!int.TryParse(idStr, out int id))
            {
                await DisplayAlert("Error", "ID inválido", "OK");
                return;
            }

            string marca = await DisplayPromptAsync("Actualizar Auto", "Ingrese la nueva marca:");
            string modelo = await DisplayPromptAsync("Actualizar Auto", "Ingrese el nuevo modelo:");
            string anioStr = await DisplayPromptAsync("Actualizar Auto", "Ingrese el nuevo año:");

            if (int.TryParse(anioStr, out int anio))
            {
                var auto = new Auto { Id = id, Marca = marca, Modelo = modelo, Anio = anio };
                await _apiService.UpdateAutoAsync(auto);
                await LoadAutos();
            }
            else
            {
                await DisplayAlert("Error", "Año inválido", "OK");
            }
        }

        private async void DeleteAuto(object sender, EventArgs e)
        {
            string idStr = await DisplayPromptAsync("Eliminar Auto", "Ingrese el ID del auto a eliminar:");
            if (int.TryParse(idStr, out int id))
            {
                await _apiService.DeleteAutoAsync(id);
                await LoadAutos();
            }
            else
            {
                await DisplayAlert("Error", "ID inválido", "OK");
            }
        }
    }
}