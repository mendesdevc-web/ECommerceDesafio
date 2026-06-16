using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Produto
{
    public class SubCategoriaAggregate
    {
        protected SubCategoriaAggregate()
        {
        }
        public int SubCategoriaId { get; private set; }
        public string SubCategoriaNome { get; private set; }
        public int CategoriaId { get; private set; }
        public CategoriaAggregate Categoria { get; private set; }
    }
}
