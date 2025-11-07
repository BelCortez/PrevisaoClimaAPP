using PrevisaoClima.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PrevisaoClima.Service
{
    public class ClimaService
    {
        HttpClient _http = new HttpClient();

        public async Task<List<Clima>> BuscarClima(string cidade)
        {
            try
            {
                var url = $"https://brasilapi.com.br/api/clima/previsao/{cidade}";
                var resposta = await _http.GetFromJsonAsync<Dictionary<string, List<dynamic>>>(url);
                var previsoes = resposta [cidade];
                return previsoes.Take(4).Select(p => new Clima
                
                {
                    Dia = p["data"],
                    Min = p["min"],
                    Max = p["max"],
                    Condicao = p["condicao"]
                }).ToList();
            }
            catch
            {
                return null;
            }
        }
    }
}
