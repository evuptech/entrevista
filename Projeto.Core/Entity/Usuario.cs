using Projeto.Core.Infrastructure.Database;
using System.ComponentModel.DataAnnotations;

namespace Projeto.Core.Entity
{
    public class Usuario : IEntity
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Campo obrigatório")]
        [MaxLength(50, ErrorMessage = "O limite máximo de caracteres para o campo foi atingido.")]
        [Display(Name = "Login")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Campo obrigatório")]
        [MaxLength(100, ErrorMessage = "O limite máximo de caracteres para o campo foi atingido.")]
        [Display(Name = "Senha")]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Campo obrigatório")]
        [MaxLength(100, ErrorMessage = "O limite máximo de caracteres para o campo foi atingido.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; }

        [Display(Name = "É Administrador")]
        public bool IsAdministrador { get; set; }

        [Display(Name = "Está Ativo")]
        public bool IsAtivo { get; set; }
    }
}
