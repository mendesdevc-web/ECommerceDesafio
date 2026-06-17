namespace ECommerce.Domain.Agregadores.Produto
{
    public class ProdutoAggregate
    {
        public ProdutoAggregate()
        {
        }

        public Guid? ProdutoAggregateId { get; set; }
        public string ProdutoAggregateNome { get; set; }
        public string ProdutoAggregateDescricao { get; set; }
        public decimal ProdutoAggregatePreco { get; set; }

        public ICollection<CategoriaAggregate>? Categorias { get; set; }
        public ICollection<SubCategoriaAggregate>? SubCategorias { get; set; }
    }
}