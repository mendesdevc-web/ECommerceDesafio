namespace ECommerce.Domain.Agregadores.Pedido
{
    public class PagamentoAggregate
    {
        protected PagamentoAggregate() { }
        public Guid IdPagamento { get; private set; }
        public Guid PedidoId { get; private set; }
        public PedidosAggregate Pedido { get; private set; } = null!;
        public decimal Valor { get; private set; }
        public string FormaPagamento { get; private set; } = string.Empty;
        public string StatusPagamento { get; private set; } = "Pendente";
        public DateTime DataCriacao { get; private set; }
        public DateTime? DataPagamento { get; private set; }

        public PagamentoAggregate(
            Guid pedidoId,
            decimal valor,
            string formaPagamento)
        {
            IdPagamento = Guid.NewGuid();

            PedidoId = pedidoId;
            Valor = valor;
            FormaPagamento = formaPagamento;

            StatusPagamento = "Pendente";
            DataCriacao = DateTime.UtcNow;
        }

        public void AprovarPagamento()
        {
            StatusPagamento = "Aprovado";
            DataPagamento = DateTime.UtcNow;
        }

        public void RecusarPagamento()
        {
            StatusPagamento = "Recusado";
            DataPagamento = DateTime.UtcNow;
        }
    }
}
