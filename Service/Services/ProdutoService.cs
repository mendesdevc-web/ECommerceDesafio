using ECommerce.Domain.Agregadores.Produto;
using ECommerce.Service.Interface;


namespace ECommerce.Service.Servicos
{
    public class ProdutoService : IProdutoService
    {
        public Task<ProdutoAggregate> CreateProduto(ProdutoAggregate produtoAggregate)
        {
            throw new NotImplementedException();
        }

        public Task<ProdutoAggregate> DeleteProduto(ProdutoAggregate produtoAggregate)
        {
            throw new NotImplementedException();
        }

        public Task<ProdutoAggregate> GetProdutoById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ProdutoAggregate>> GetProdutoByNome(string nome)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ProdutoAggregate>> GetProdutos()
        {
            throw new NotImplementedException();
        }

        public Task<ProdutoAggregate> UpdateProduto(ProdutoAggregate produtoAggregate)
        {
            throw new NotImplementedException();
        }
    }
}
    