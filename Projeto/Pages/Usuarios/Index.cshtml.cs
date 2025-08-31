using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using System.Collections.Generic;

namespace Projeto.Pages.Usuarios
{
    [Authorize(Policy = "AdminOnly")]
    public class IndexModel : PageModel
    {
        private readonly ICrudService<Usuario> _usuarioService;

        public IndexModel(ICrudService<Usuario> usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public List<Usuario> Usuarios { get; set; }

        public void OnGet()
        {
            Usuarios = _usuarioService.GetAll();
        }
    }
}
