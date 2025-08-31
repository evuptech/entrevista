using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Services;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;

namespace Projeto.Pages.Clientes
{
    public class EditModel : PageModel
    {
        private readonly ICrudService<Cliente> _clienteService;
        private readonly UsuarioService _usuarioService;

        [BindProperty]
        public Cliente Cliente { get; set; }

        public string Erro { get; set; }

        public List<SelectListItem> Generos { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Masculino", Text = "Masculino" },
            new SelectListItem { Value = "Feminino", Text = "Feminino" },
        };

        public List<SelectListItem> Usuarios { get; set; }

        public EditModel(ICrudService<Cliente> clienteService, UsuarioService usuarioService)
        {
            _clienteService = clienteService;
            _usuarioService = usuarioService;
        }

        public void OnGet(int id)
        {
            this.Cliente = _clienteService.GetById(id);
            
            if (this.Cliente == null)
            {
                // Cliente não encontrado
                this.Erro = "Cliente não encontrado";
            }

            // Carrega as listas de seleção
            Usuarios = _usuarioService.GetUsuariosAtivos()
                .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Nome })
                .ToList();
        }

        public IActionResult OnPost(int id)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Page();
                }

                // Atualiza o ID do cliente para garantir que está correto
                this.Cliente.Id = id;
                
                // Atualiza o cliente usando o serviço
                _clienteService.Update(this.Cliente);

                // TODO: exibir mensagem de "Registro atualizado com sucesso."

                return RedirectToPage("./Index");
            }
            catch (System.Exception ex)
            {
                this.Erro = ex.Message;
            }

            return Page();
        }
    }
}
