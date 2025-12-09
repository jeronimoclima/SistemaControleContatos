using SistemaControleContatos.Models;

namespace SistemaControleContatos.Repositorio
{
    public interface IContatoInterface
    {
        ContatoModel Adicionar(ContatoModel contato);

        List<ContatoModel> BuscarTodos();

        ContatoModel ListarPorId(int id);

        ContatoModel Atualizar(ContatoModel contato);

        bool Apagar(int id);
    }
}
