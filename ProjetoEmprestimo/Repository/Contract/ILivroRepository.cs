using ProjetoEmprestimo.Models;

namespace ProjetoEmprestimo.Repository.Contract
{
    public interface ILivroRepository
    {
        //CRUD
        IEnumerable<Livro> ObterTodosLivros();
        void Cadastrar(Livro livro);
        void Atualizar(Livro livro);
        void ObterLivros(int Id);
        void Excluir(int Id);
    }
}
