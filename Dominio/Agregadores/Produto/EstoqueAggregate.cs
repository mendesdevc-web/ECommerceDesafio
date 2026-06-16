using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Produto
{
    public class EstoqueAggregate
    {
        protected EstoqueAggregate()
        {
        }
        public int Id { get; private set; }
        public int Quantidade { get; private set; }
        public int ProdutoId { get; private set; }
        public ProdutoAggregate Produto { get; private set; }
    }
}
