using Microsoft.AspNetCore.Mvc;
using SistemaControleContatos.Models;
using SistemaControleContatos.Repositorio;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SistemaControleContatos.Controllers
{
    public class ContatoController : Controller
    {
        private readonly IContatoInterface _context;

        public ContatoController(IContatoInterface context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
           var contatos = _context.BuscarTodos();
            return View(contatos);
        }

        public IActionResult Criar()
        {
            return View();
        }

        public IActionResult Editar(int id)
        {
            var contato = _context.ListarPorId(id);
            return View(contato);
        }

        public IActionResult apagarConfirmacao(int id)
        {
            var contato = _context.ListarPorId(id);
            return View(contato);
        }

        [HttpPost]
        public IActionResult Criar(ContatoModel contato)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    _context.Adicionar(contato);
                    TempData["MensagemSucesso"] = "Contato cadastrado com sucesso.";


                    return RedirectToAction("Index");
                }

                return View(contato);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, nao conseguimos cadastrar, detalhe do erro:{erro.Message}.";

                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Alterar(ContatoModel contato)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Atualizar(contato);
                    TempData["MensagemSucesso"] = "Contato Atualizado com sucesso!";
                    return RedirectToAction("Index");
                }

                return View("Editar", contato);
            }
            catch (Exception erro)
            {
                TempData["MensagemErro"] = $"Ops, nao conseguimos atualizar, detalhe do erro:{erro.Message}.";

                return RedirectToAction("Index");
            }
           
          
        }

        public IActionResult Apagar(int id)
        {

            try
            {
               bool apagado =  _context.Apagar(id);

                if (apagado)
                {
                    TempData["MensagemSucesso"] = "Contato apagado com sucesso!";
                }
                else
                {
                    TempData["MensagemErro"] = "Ops, não conseguimos apagar com sucesso!";
                }
                    return RedirectToAction("Index");
            }
            catch (Exception erro) 
            {
                TempData["MensagemErro"] = $"Ops, nao conseguimos apagar, detalhe do erro:{erro.Message}.";
                return RedirectToAction("Index");
            }
           
        }
    }
}
