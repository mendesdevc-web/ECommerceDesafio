using ECommerce.Domain.Agregadores.Produto;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly FonteDados _fonteDados;
        public ProdutoController(FonteDados fonteDados)
        {
            _fonteDados = fonteDados;
        }

        [HttpGet]
        public IActionResult GetAllProdutos()
        {
            var produtos = _fonteDados.Produtos;
            return Ok(produtos);
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetProdudoId(int id)
        {
            var produtos = _fonteDados.Produtos;
            var produto = produtos.FirstOrDefault(x => x.ProdutoAggregateId == id);

            if (produto == null)
                return NotFound("Produto nao encontrado");

            return Ok(produto);
        }

        [HttpPost]
        public IActionResult CreateProduto([FromBody] ProdutoAggregate produtoAggregate)
        {
            var produtos = _fonteDados.Produtos;
            produtos.Add(produtoAggregate);

            return CreatedAtAction(nameof(GetProdudoId), new { id = produtoAggregate.ProdutoAggregateId, produtoAggregate });

        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult UpdateProduto([FromBody] ProdutoAggregate produtoUpdate,int id)
        {
            var produtos = _fonteDados.Produtos;
            var produto = produtos.FirstOrDefault(x => x.ProdutoAggregateId == id);

            if (produto == null)
                return NotFound("Produto não encontrato");

            produtos.Remove(produto);
            produtos.Add(produtoUpdate);
            return NoContent();
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteProduto(int id)
        {
            var produtos = _fonteDados.Produtos;
            var produto = produtos.FirstOrDefault(x => x.ProdutoAggregateId == id);

            if (produto == null)
                return NotFound("Produto não encontrato");

            produtos.Remove(produto);
            return NoContent();
        }
    }
}
