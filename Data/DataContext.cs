using ECommerce.Domain.Agregadores.Produto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<ProdutoAggregate> Produtos { get; set; }
        public DbSet<CategoriaAggregate> Categorias { get; set; }
        public DbSet<SubCategoriaAggregate> SubCategorias { get; set; }
    }
}
