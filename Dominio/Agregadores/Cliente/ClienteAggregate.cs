using ECommerce.Domain.Agregadores.Pedido;
using ECommerce.Domain.Agregadores.Produto;

namespace ECommerce.Domain.Agregadores.Cliente
{
    public class ClienteAggregate
    {
        protected ClienteAggregate() { }
        public Guid IdCliente { get; private set; }
        public string NomeCliente { get; private set; } = string.Empty;
        public string EmailCliente { get; private set; } = string.Empty;
        public string CpfCliente { get; private set; } = string.Empty;
        public string? TelefoneCliente { get; private set; }
        // Endereço atual do cliente (pode mudar)
        public EnderecoAggregate? Endereco { get; private set; }
        public ClienteAggregate(string nome, string email, string cpf)
        {
            NomeCliente = nome;
            EmailCliente = email;
            CpfCliente = cpf;
        }
        public ICollection<PedidosAggregate> PedidosCliente { get; set; } = new List<PedidosAggregate>();
    }
}
