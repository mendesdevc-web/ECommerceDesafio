using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Produto
{
    public class CategoriaAggregate
    {
        protected CategoriaAggregate()
        {
        }

        [Key]
        public int CategoriaId { get; private set; }
        public string CategoriaNome { get; private set; }
        public ICollection<SubCategoriaAggregate> SubCategorias { get; private set; }
            = new List<SubCategoriaAggregate>();
    }
}
