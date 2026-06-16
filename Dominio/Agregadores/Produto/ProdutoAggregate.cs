namespace ECommerce.Domain.Agregadores.Produto
{
    public class ProdutoAggregate
    {
        protected ProdutoAggregate()
        {
        }
        public int Id { get; private set; }

        public string Nome { get; private set; }

        public string Descricao { get; private set; }

        public decimal Preco { get; private set; }

        public int SubCategoriaId { get; private set; }

        public SubCategoriaAggregate SubCategoria { get; private set; }

        public EstoqueAggregate Estoque { get; private set; }
    }
}
