namespace ECommerce.Domain.Agregadores.Produto
{
    public class ProdutoAggregate
    {
        public ProdutoAggregate()
        {
        }
        public int ProdutoAggregateId { get;  set; }
        public string ProdutoAggregateNome { get;  set; }
        public string ProdutoAggregateDescricao { get;  set; }
        public decimal ProdutoAggregatePreco { get;  set; }
        public int ProdutoAggregateSubCategoriaId { get;  set; }
        public SubCategoriaAggregate ProdutoAggregateSubCategoria { get;  set; }
        public EstoqueAggregate ProdutoAggregateEstoque { get;  set; }
    }
}
