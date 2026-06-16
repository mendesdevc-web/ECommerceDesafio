using ECommerce.Domain.Agregadores.Cliente;
using ECommerce.Domain.Agregadores.Produto;

namespace ECommerce.Domain.Agregadores.Pedido
{
    public class ItensPedidoAggregate
    {
        protected ItensPedidoAggregate()
        {
        }

        public int Id { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public int ProdutoId { get; private set; }
        public ProdutoAggregate Produto { get; private set; } = null!;
        public int PedidoId { get; private set; }
        public PedidoAggregate Pedido { get; private set; } = null!;

        public ItensPedidoAggregate(
           int quantidade,
           decimal precoUnitario,
           int produtoId)
        {
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
            ProdutoId = produtoId;
        }

        public decimal SubTotal()
        {
            return Quantidade * PrecoUnitario;
        }

    }
}
