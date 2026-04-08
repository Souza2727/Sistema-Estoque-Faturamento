using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using faturamento_service.Data;
using faturamento_service.Models;
using System.Net.Http.Json;

namespace faturamento_service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotasFiscaisController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public NotasFiscaisController(AppDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var notas = _context.NotasFiscais
                .Include(n => n.Itens)
                .ToList();

            return Ok(notas);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var nota = _context.NotasFiscais
                .Include(n => n.Itens)
                .FirstOrDefault(n => n.Id == id);

            if (nota == null)
                return NotFound("Nota fiscal não encontrada.");

            return Ok(nota);
        }

        [HttpPost]
        public IActionResult Post([FromBody] NotaFiscal notaFiscal)
        {
            if (notaFiscal.Itens == null || !notaFiscal.Itens.Any())
                return BadRequest("A nota precisa ter itens.");

            var ultimoNumero = _context.NotasFiscais.Any()
                ? _context.NotasFiscais.Max(n => n.Numero)
                : 0;

            notaFiscal.Numero = ultimoNumero + 1;
            notaFiscal.Status = "Aberta";

            _context.NotasFiscais.Add(notaFiscal);
            _context.SaveChanges();

            return Ok(notaFiscal);
        }

        [HttpPost("{id}/fechar")]
        public async Task<IActionResult> Fechar(int id)
        {
            var notaFiscal = _context.NotasFiscais
                .Include(n => n.Itens)
                .FirstOrDefault(n => n.Id == id);

            if (notaFiscal == null)
                return NotFound("Nota fiscal não encontrada.");

            if (notaFiscal.Status == "Fechada")
                return BadRequest("A nota fiscal já está fechada.");

            foreach (var item in notaFiscal.Itens)
            {
                var request = new
                {
                    quantidade = item.Quantidade
                };

                var response = await _httpClient.PutAsJsonAsync(
                    $"http://localhost:5165/api/Produtos/baixar-estoque/{item.CodigoProduto}",
                    request
                );

                if (!response.IsSuccessStatusCode)
                {
                    var erro = await response.Content.ReadAsStringAsync();
                    return BadRequest($"Erro ao baixar estoque do produto {item.CodigoProduto}: {erro}");
                }
            }

            notaFiscal.Status = "Fechada";
            _context.SaveChanges();

            return Ok(new
            {
                mensagem = "Nota fiscal fechada com sucesso.",
                notaFiscal
            });
        }
    }
}