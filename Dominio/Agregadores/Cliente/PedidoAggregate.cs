using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Cliente
{
    public class PedidoAggregate
    {
        protected PedidoAggregate()
        {
        }
        public int Id { get; private set; }
        public string Status { get; private set; }
        public int ClienteId { get; private set; }
        public ClienteAggregate Cliente { get; private set; }
        public decimal ValorTotal { get; private set; }
        //public List<ItemPedido> Itens { get; private set; }
        public DateTime DataPedido { get; private set; }
        public EnderecoAggregate EnderecoEntrega { get; private set; }
    }
}
