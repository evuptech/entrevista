using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Services;
using System.ComponentModel.DataAnnotations;

namespace Projeto.Pages.Usuarios
{
    [Authorize(Policy = "AdminOnly")]
    public class InsertModel : PageModel
    {
        private readonly UsuarioService _usuarioService;

        public InsertModel(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [BindProperty]
        public Usuario Usuario { get; set; }

        public void OnGet()
        {
            Usuario = new Usuario
            {
                IsAtivo = true,
                IsAdministrador = false
            };
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Verifica se o login já existe
            if (_usuarioService.LoginExists(Usuario.Login))
            {
                ModelState.AddModelError("Usuario.Login", "Este login já está em uso");
                return Page();
            }

            try
            {
                _usuarioService.Insert(Usuario);
                return RedirectToPage("./Index");
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return Page();
            }
        }
    }
}
