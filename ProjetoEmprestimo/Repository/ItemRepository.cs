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
            using (var conexao = new MySqlConnection(_conexaoMySql))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("insert into itensEmp values(default, @codEmp, @codLivro)", conexao);
                cmd.Parameters.Add("@codEmp", MySqlDbType.VarChar).Value = item.codEmp;
                cmd.Parameters.Add("@codLivro", MySqlDbType.VarChar).Value = item.codLivro;
                cmd.ExecuteNonQuery();
                conexao.Close();
            }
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

