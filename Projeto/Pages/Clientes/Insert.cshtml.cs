using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Infrastructure.Exceptions;
using Projeto.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Projeto.Pages.Clientes
{
    public class InsertModel : PageModel
    {
        [BindProperty]
        public Cliente Cliente { get; set; } = new Cliente();

        private readonly ICrudService<Cliente> _clienteService;
        private readonly UsuarioService _usuarioService;

        public InsertModel(ICrudService<Cliente> clienteService, UsuarioService usuarioService)
        {
            this._clienteService = clienteService;
            this._usuarioService = usuarioService;
        }

        public string Erro { get; set; }

        public List<SelectListItem> Generos { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Masculino", Text = "Masculino" },
            new SelectListItem { Value = "Feminino", Text = "Feminino" },
        };

        public List<SelectListItem> Usuarios { get; set; }

        public void OnGet()
        {
            Usuarios = _usuarioService.GetUsuariosAtivos()
                .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Nome })
                .ToList();
        }

        public IActionResult OnPost()
        {
            try
            {
                _clienteService.Insert(Cliente);
                TempData["MensagemSucesso"] = "Registro inserido com sucesso!";
                return RedirectToPage("./Index");
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Ocorreu um erro ao salvar o cliente: " + ex.Message);
                return Page();
            }
        }
    }
}
