using ECommerce.Domain.Agregadores.Produto;
using ECommerce.Domain.Agregadores.Usuario;

namespace ECommerce.WebApi
{
    public class FonteDados
    {
        public FonteDados()
        {
            Produtos = GetProdutos();
        }

        public List<ProdutoAggregate> Produtos { get; set; }
        private List<ProdutoAggregate> GetProdutos()
        {
            return new List<ProdutoAggregate>
            {
                new ProdutoAggregate
                {
                    ProdutoAggregateId = 1,
                    ProdutoAggregateNome = "Mouse",
                    ProdutoAggregateDescricao = "Mouse gamer",
                    ProdutoAggregatePreco = 150.00m,
                    ProdutoAggregateSubCategoriaId = 1,
                    ProdutoAggregateSubCategoria = new SubCategoriaAggregate(),
                    ProdutoAggregateEstoque = new EstoqueAggregate()
                },
                new ProdutoAggregate
                {
                     ProdutoAggregateId = 2,
                     ProdutoAggregateNome = "Teclado",
                     ProdutoAggregateDescricao = "Teclado mecânico",
                     ProdutoAggregatePreco = 300.00m,
                     ProdutoAggregateSubCategoriaId = 1,
                     ProdutoAggregateSubCategoria = new SubCategoriaAggregate(),
                     ProdutoAggregateEstoque = new EstoqueAggregate()
                }
            };
        }
    }
}