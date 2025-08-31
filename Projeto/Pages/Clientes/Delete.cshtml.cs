using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Infrastructure.Exceptions;
using System;

namespace Projeto.Pages.Clientes
{
    public class DeleteModel : PageModel
    {
        private readonly ICrudService<Cliente> _clienteService;

        [BindProperty]
        public Cliente Cliente { get; set; }

        public string Erro { get; set; }

        public DeleteModel(ICrudService<Cliente> clienteService)
        {
            _clienteService = clienteService;
        }

        public void OnGet(int id)
        {
            this.Cliente = _clienteService.GetById(id);
            
            if (this.Cliente == null)
            {
                this.Erro = "Cliente não encontrado";
            }
        }

        public IActionResult OnPost(int id)
        {
            try
            {
                if (id == 0)
                {
                    throw new BusinessException("Parâmetro inválido");
                }

                // Cria um objeto cliente com o ID para exclusão
                var cliente = new Cliente { Id = id };
                
                // Exclui o cliente usando o serviço
                _clienteService.Delete(cliente);

                // TODO: exibir mensagem de "Registro excluído com sucesso."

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
