using PrevisaoClima.Models;
using PrevisaoClima.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrevisaoClima.ViewModels
{
    public class MainViewModel
    {
        public string Cidade { get; set; }
        public ObservableCollection<Clima> Previsoes { get; set; } = new();

        public Command BuscarCommand { get; }
        ClimaService _service = new ClimaService();

        public MainViewModel()
        {
            BuscarCommand = new Command(async () => await Buscar());
        }

        async Task Buscar()
        {
            Previsoes.Clear();
            var dados = await _service.BuscarClima(Cidade);
            if (dados != null)
                foreach (var item in dados) Previsoes.Add(item);
            else
                await Application.Current.MainPage.DisplayAlert("Erro", "Não foi possível obter o clima.", "OK");
        }
    }
}
