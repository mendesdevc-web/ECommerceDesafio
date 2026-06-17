using ECommerce.Domain.Agregadores.Produto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Service.Interface
{
    public interface IProdutoService
    {
        Task<IEnumerable<ProdutoAggregate>> GetProdutos();
        Task<ProdutoAggregate> GetProdutoById(int id);
        Task<IEnumerable<ProdutoAggregate>> GetProdutoByNome(string nome);
        Task<ProdutoAggregate> CreateProduto(ProdutoAggregate produtoAggregate);
        Task<ProdutoAggregate> UpdateProduto(ProdutoAggregate produtoAggregate);
        Task<ProdutoAggregate> DeleteProduto(ProdutoAggregate produtoAggregate);
    }
}
