using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Projeto.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly ICrudService<Tarefa> _tarefaService;
        private readonly DatabaseMigrationService _migrationService;

        [BindProperty]
        public List<Tarefa> Tarefas { get; set; }

        public IndexModel(
            ILogger<IndexModel> logger,
            IHostingEnvironment hostingEnvironment,
            ICrudService<Tarefa> tarefaService,
            DatabaseMigrationService migrationService)
        {
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _tarefaService = tarefaService;
            _migrationService = migrationService;
        }

        public void OnGet()
        {
            try
            {
                // Executa migrations pendentes
                _migrationService.RunMigrations();
                
                // Obtém todas as tarefas
                this.Tarefas = _tarefaService.GetAll();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar dados da página inicial");
                this.Tarefas = new List<Tarefa>();
            }
        }

        public ActionResult OnPost()
        {
            try
            {
                // Atualiza todas as tarefas usando o serviço
                foreach (var tarefa in this.Tarefas)
                {
                    _tarefaService.Update(tarefa);
                }

                // Recarrega as tarefas
                this.Tarefas = _tarefaService.GetAll();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar tarefas");
            }

            return Page();
        }
    }
}
