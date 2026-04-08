using Microsoft.AspNetCore.Mvc;
using estoque_service.Models;
using estoque_service.Data;
using estoque_service.Requests;

namespace estoque_service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Produtos.ToList());
        }

        [HttpPost]
        public IActionResult Post([FromBody] Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Codigo) ||
                string.IsNullOrWhiteSpace(produto.Descricao) ||
                produto.Saldo < 0)
            {
                return BadRequest("Dados do produto inválidos.");
            }

            _context.Produtos.Add(produto);
            _context.SaveChanges();

            return Ok(produto);
        }

        [HttpPut("{codigo}")]
        public IActionResult Put(string codigo, [FromBody] Produto produtoAtualizado)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Codigo == codigo);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            if (string.IsNullOrWhiteSpace(produtoAtualizado.Codigo) ||
                string.IsNullOrWhiteSpace(produtoAtualizado.Descricao) ||
                produtoAtualizado.Saldo < 0)
            {
                return BadRequest("Dados do produto inválidos.");
            }

            produto.Codigo = produtoAtualizado.Codigo;
            produto.Descricao = produtoAtualizado.Descricao;
            produto.Saldo = produtoAtualizado.Saldo;

            _context.SaveChanges();

            return Ok(produto);
        }

        [HttpDelete("{codigo}")]
        public IActionResult Delete(string codigo)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Codigo == codigo);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            _context.Produtos.Remove(produto);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpPut("baixar-estoque/{codigo}")]
        public IActionResult BaixarEstoque(string codigo, [FromBody] BaixaEstoqueRequest request)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.Codigo == codigo);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            if (request.Quantidade <= 0)
            {
                return BadRequest("Quantidade inválida.");
            }

            if (produto.Saldo < request.Quantidade)
            {
                return BadRequest("Saldo insuficiente.");
            }

            produto.Saldo -= request.Quantidade;
            _context.SaveChanges();

            return Ok(produto);
        }
    }
}