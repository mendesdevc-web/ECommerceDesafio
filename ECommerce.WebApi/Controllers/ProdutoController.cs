using ECommerce.Data;
using ECommerce.Domain.Agregadores.Produto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly DataContext _ctx;
        public ProdutoController(DataContext ctx)
        {
            _ctx = ctx;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProdutos()
        {
            var produtos = await _ctx.Produtos.ToListAsync();
            return Ok(produtos);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetProdudoId(Guid id)
        {
            var produto = await _ctx.Produtos.FirstOrDefaultAsync(x => x.ProdutoAggregateId == id);

            return Ok(produto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduto([FromBody] ProdutoAggregate produto)
        {
            _ctx.Produtos.Add(produto);
            await _ctx.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProdudoId), new { id = produto.ProdutoAggregateId}, produto);

        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateProduto([FromBody] ProdutoAggregate produtoUpdate,Guid id)
        {
            var produto = _ctx.Produtos.FirstOrDefault(x => x.ProdutoAggregateId == id);
            produto.ProdutoAggregateNome = produtoUpdate.ProdutoAggregateNome;
            produto.ProdutoAggregateDescricao = produtoUpdate.ProdutoAggregateDescricao;
            produto.ProdutoAggregatePreco = produtoUpdate.ProdutoAggregatePreco;

            _ctx.Produtos.Update(produto);
            await _ctx.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteProduto(Guid id)
        {
            var produto = _ctx.Produtos.FirstOrDefault(x => x.ProdutoAggregateId == id);
            _ctx.Produtos.Remove(produto);
            await _ctx.SaveChangesAsync();


            return NoContent();
        }
    }
}
