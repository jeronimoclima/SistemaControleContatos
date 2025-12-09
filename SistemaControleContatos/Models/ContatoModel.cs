using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace SistemaControleContatos.Models
{
    public class ContatoModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Digite o nome do Contato!")]
        public string Nome { get; set; }

       [Required(ErrorMessage = "Digite o e-mail do Contato!")]
        [EmailAddress(ErrorMessage ="O e-mail nao e valido!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Digite o celular do Contato!")]
        [Phone(ErrorMessage ="o celular não é valido!")]
        public string Celular { get; set; }

    }
}
