using ECommerce.Domain.Agregadores.Cliente;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Pedido
{
    public class PedidosAggregate
    {
        protected PedidosAggregate() { }
        public int IdPedido { get; private set; }
        public DateTime DataPedido { get; private set; }
        public Guid ClienteId { get; private set; }
        public ClienteAggregate ClientePedido { get; private set; } = null!;
        public string StatusPedido { get; private set; } = string.Empty;
        public List<ItensPedidoAggregate> ItensPedido { get; private set; }
            = new List<ItensPedidoAggregate>();
        public decimal ValorTotalPedido { get; private set; }

        // 🔥 SNAPSHOT (ENDEREÇO COPIADO NO MOMENTO DA COMPRA)
        public EnderecoEntregaAggregate EnderecoEntregaPedido { get; private set; } = null!;

        public PedidosAggregate(Guid clienteId, EnderecoEntregaAggregate enderecoEntrega)
        {
            ClienteId = clienteId;
            EnderecoEntregaPedido = enderecoEntrega;
            DataPedido = DateTime.UtcNow;
        }
    }
}
