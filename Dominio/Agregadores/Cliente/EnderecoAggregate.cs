using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Cliente
{
    public class EnderecoAggregate
    {
        protected EnderecoAggregate() { }

        public Guid EnderecoId { get; private set; }

        public string Rua { get; private set; }
        public string Numero { get; private set; }
        public string Bairro { get; private set; }
        public string Cidade { get; private set; }
        public string Estado { get; private set; }
        public string Cep { get; private set; }

        public int ClienteId { get; private set; }

        public ClienteAggregate Cliente { get; private set; }
    }
}
