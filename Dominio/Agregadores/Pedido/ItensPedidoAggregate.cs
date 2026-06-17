using ECommerce.Domain.Agregadores.Produto;

namespace ECommerce.Domain.Agregadores.Pedido
{
    public class ItensPedidoAggregate
    {
        protected ItensPedidoAggregate()
        {
        }
        public int IdItensPedido { get; private set; }
        public int QuantidadeItensPedido { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public int ProdutoId { get; private set; }
        public ProdutoAggregate Produto { get; private set; } = null!;
        public int PedidoId { get; private set; }
        public PedidosAggregate Pedido { get; private set; } = null!;

        public ItensPedidoAggregate(
           int quantidade,
           decimal precoUnitario,
           int produtoId)
        {
            QuantidadeItensPedido = quantidade;
            PrecoUnitario = precoUnitario;
            ProdutoId = produtoId;
        }

        public decimal SubTotal()
        {
            return QuantidadeItensPedido * PrecoUnitario;
        }

    }
}
