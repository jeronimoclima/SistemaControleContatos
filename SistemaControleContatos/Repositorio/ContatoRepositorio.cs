using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SistemaControleContatos.Data;
using SistemaControleContatos.Models;

namespace SistemaControleContatos.Repositorio
{
    public class ContatoRepositorio : IContatoInterface
    {
        private readonly BancoContext _context;

        public ContatoRepositorio(BancoContext context)
        {
            _context = context;
        }
        public ContatoModel Adicionar(ContatoModel contato)
        {
            _context.Contatos.Add(contato);
            _context.SaveChanges();
            return contato;
        }

        public bool Apagar(int id)
        {
            var contatoDB = ListarPorId(id);
            if (contatoDB == null) throw new Exception("Houve um erro na deleção do contato.");

            _context.Remove(contatoDB);
            _context.SaveChanges();
            return true;
        }

        public ContatoModel Atualizar(ContatoModel contato)
        {
            var contatoDB = ListarPorId(contato.Id);
            if (contatoDB == null) throw new Exception("Houve um erro na atualização do contato.");

            contatoDB.Nome = contato.Nome;
            contatoDB.Email = contato.Email;
            contatoDB.Celular = contato.Celular;

            _context.Contatos.Update(contatoDB);
            _context.SaveChanges();

            return contatoDB;
           
        }

        public List<ContatoModel> BuscarTodos()
        {
            return _context.Contatos.ToList();
        }

        public ContatoModel ListarPorId(int id)
        {
            var contato = _context.Contatos.FirstOrDefault(x=> x.Id == id);
            return contato;
        }
    }
}
