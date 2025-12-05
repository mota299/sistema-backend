using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProgracaoDozero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class Aula8Controller : ControllerBase
    {
        [Route("olaMundo")]

        [HttpGet]
        public string olaMundo()
        {
            var mensagem = "Olá mundo via API";

            return mensagem;

        }

        [Route("olaMundoPersonalizado")]
        [HttpGet]
        public string olaMundoPersonalizado(string nome)
        {
            var mensagem = "Olá mundo via API " + nome;

            return mensagem;
        }


        [Route("somar")]
        [HttpGet]
        public string Somar(int valor1, int valor2)
        {
            var soma = valor1 + valor2;

            var mensagem = "A soma é " + soma;

            return mensagem;
        }
        [HttpGet]
        [Route("media")]
        public IActionResult Media(decimal numero1, decimal numero2)
        {
            var media = (numero1 + numero2) / 2;

            var mensagem = "A média é " + media;

            return Ok(mensagem);
        }
        [HttpGet]
        [Route("terreno")]
        public IActionResult Terreno(decimal largura, decimal comprimento, decimal valorM2)
        {
            var areaTerreno = largura * comprimento;

            var valorTerreno = areaTerreno * valorM2;

            var mensagem = "A área do terreno é de " + areaTerreno + "m2. O valor do terreno é de R$" + valorM2;

            return Ok(mensagem);
        }
        [HttpGet]
        [Route("troco")]
        public IActionResult Troco(decimal precoUnitario, int quantidade, decimal valorPago)
        {
            var precoTotal = precoUnitario * quantidade;

            var troco = valorPago - precoTotal;

            var mensagem = "O troco do cliente é de R$" + troco;

            return Ok(mensagem);
        }
        [HttpGet]
        [Route("pagamento")]
        public IActionResult Pagamento(decimal horasTrabalho, decimal valorHoras)
        {
            var Hora = horasTrabalho * valorHoras;

            var mensagem = "O pagamento por horas trabalhadas é de R$" + Hora;

            return Ok(mensagem);
        }
    }
}
