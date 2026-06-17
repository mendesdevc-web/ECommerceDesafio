using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Produto
{
    public class EstoqueAggregate
    {
        public EstoqueAggregate()
        {
        }
        public int Id { get; set; }
        public int Quantidade { get; set; }
        public int ProdutoId { get; set; }
        public ProdutoAggregate Produto { get; private set; }
    }
}
