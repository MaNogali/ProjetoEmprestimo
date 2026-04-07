using ProjetoEmprestimo.Models;
using ProjetoEmprestimo.Repository.Contract;

namespace ProjetoEmprestimo.Repository
{
    public class ItemRepository : IItemRepository
    {
        private readonly string _conexaoMySql;
        public ItemRepository(IConfiguration conf)
        {
            _conexaoMySql = conf.GetConnectionString("ConexaoMySQL");
        }

        public void Atualizar(Itens item)
        {
            throw new NotImplementedException();
        }

        public void Cadastrar(Itens item)
        {
            
        }

        public void Excluir(int Id)
        {
            throw new NotImplementedException();
        }

        public Itens ObterItens(int Id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Itens> ObterTodosItens()
        {
            throw new NotImplementedException();
        }
    }
}

