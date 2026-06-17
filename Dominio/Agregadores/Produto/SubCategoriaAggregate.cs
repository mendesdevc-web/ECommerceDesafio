using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Agregadores.Produto
{
    public class SubCategoriaAggregate
    {
        public SubCategoriaAggregate()
        {
        }

        [Key]
        public int SubCategoriaId { get;  set; }
        public string SubCategoriaNome { get;  set; }
        public int CategoriaId { get;  set; }
        public CategoriaAggregate Categoria { get;  set; }
    }
}
