using ProjetoEmprestimo.Models;

namespace ProjetoEmprestimo.Repository.Contract
{
    public interface IItemRepository
    {
        // CRUD
        IEnumerable<Itens> ObterTodosItens();
        void Cadastrar(Itens item);
        void Atualizar(Itens item);
        Itens ObterItens(int Id);
        void Excluir(int Id);
    }
}
