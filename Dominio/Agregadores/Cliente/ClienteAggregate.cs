namespace ECommerce.Domain.Agregadores.Cliente
{
    public class ClienteAggregate
    {
        protected ClienteAggregate()
        {
        }

        public Guid ClienteId { get; private set; }
        public string ClienteName { get; private set; }
        public string ClienteEmail { get; private set; }
        public string ClienteTelefone { get; private set; }
        public string CpfCliente { get; private set; }

        public EnderecoAggregate Endereco { get; private set; } 

    }
}
