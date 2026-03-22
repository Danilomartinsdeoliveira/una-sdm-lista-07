using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EcoTrackApi.Controllers
{
    [Route("[controller]")]
    public class SustentabilidadeController : ControllerBase
    {
        private static readonly string[] Dicas = new[]
        {
            "Reduza o consumo de energia em casa, desligando aparelhos eletrônicos quando não estiverem em uso.",
            "Opte por transporte sustentável, como caminhar, andar de bicicleta ou usar transporte público.",
            "Adote práticas de reciclagem e compostagem para reduzir a quantidade de resíduos enviados para aterros sanitários.",
            "Consuma alimentos locais e sazonais para reduzir a pegada de carbono associada ao transporte de alimentos.",
            "Plante árvores ou participe de programas de reflorestamento para ajudar a absorver dióxido de carbono da atmosfera."
        };

       [HttpGet]
        public string Get()
        {
            var random = new Random();
            return Dicas[random.Next(Dicas.Length)];
        }
    }
}