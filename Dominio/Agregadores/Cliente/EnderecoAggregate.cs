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
        public Guid IdEndereco { get; private set; }
        public string RuaEndereco { get; private set; } = string.Empty;
        public string NumeroEndereco { get; private set; } = string.Empty;
        public string BairroEndereco { get; private set; } = string.Empty;
        public string CidadeEndereco { get; private set; } = string.Empty;
        public string EstadoEndereco { get; private set; } = string.Empty;
        public string CepEndereco { get; private set; } = string.Empty;
        public Guid ClienteId { get; private set; }
        public ClienteAggregate Cliente { get; private set; } = null!;
    }
}
