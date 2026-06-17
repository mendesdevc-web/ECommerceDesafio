namespace ECommerce.Domain.Agregadores.Pedido
{
    public class EnderecoEntregaAggregate
    {
        protected EnderecoEntregaAggregate() { }

        public Guid IdEnderecoEntrega { get; private set; }
        public string Rua { get; private set; } = string.Empty;
        public string Numero { get; private set; } = string.Empty;
        public string Bairro { get; private set; } = string.Empty;
        public string Cidade { get; private set; } = string.Empty;
        public string Estado { get; private set; } = string.Empty;
        public string Cep { get; private set; } = string.Empty;

        public EnderecoEntregaAggregate(
            string rua,
            string numero,
            string bairro,
            string cidade,
            string estado,
            string cep)
        {
            if (string.IsNullOrWhiteSpace(rua))
                throw new Exception("Rua é obrigatória");

            if (string.IsNullOrWhiteSpace(numero))
                throw new Exception("Número é obrigatório");

            if (string.IsNullOrWhiteSpace(cidade))
                throw new Exception("Cidade é obrigatória");

            if (string.IsNullOrWhiteSpace(cep))
                throw new Exception("CEP é obrigatório");

            IdEnderecoEntrega = Guid.NewGuid();

            Rua = rua;
            Numero = numero;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
            Cep = cep;
        }
    }
}
