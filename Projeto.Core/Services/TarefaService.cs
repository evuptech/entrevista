using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Infrastructure.Exceptions;
using System;
using System.Collections.Generic;

namespace Projeto.Core.Services
{
    /// <summary>
    /// Serviço para gerenciar operações CRUD de tarefas
    /// </summary>
    public class TarefaService : BaseCrudService<Tarefa>
    {
        public TarefaService(IDatabaseConnection databaseConnection) : base(databaseConnection)
        {
        }

        public override void Delete(Tarefa entity)
        {
            if (entity?.Id <= 0)
                throw new ArgumentException("ID da tarefa é obrigatório para exclusão");

            Execute("DELETE FROM tarefa WHERE id = @Id", new { entity.Id });
        }

        public override Tarefa GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID deve ser maior que zero");

            return QueryFirstOrDefault<Tarefa>("SELECT id, tipo, descricao, concluida FROM tarefa WHERE id = @Id", new { Id = id });
        }

        public override void Insert(Tarefa entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (string.IsNullOrWhiteSpace(entity.Descricao))
                throw new ArgumentException("Descrição da tarefa é obrigatória");

            if (string.IsNullOrWhiteSpace(entity.Tipo))
                throw new ArgumentException("Tipo da tarefa é obrigatório");

            Execute("INSERT INTO tarefa (tipo, descricao, concluida) VALUES(@Tipo, @Descricao, @Concluida)", entity);
        }

        public override void Update(Tarefa entity)
        {
            if (entity?.Id <= 0)
                throw new ArgumentException("ID da tarefa é obrigatório para atualização");

            if (string.IsNullOrWhiteSpace(entity.Descricao))
                throw new ArgumentException("Descrição da tarefa é obrigatória");

            Execute("UPDATE tarefa SET tipo = @Tipo, descricao = @Descricao, concluida = @Concluida WHERE id = @Id", entity);
        }

        /// <summary>
        /// Obtém todas as tarefas
        /// </summary>
        /// <returns>Lista de todas as tarefas</returns>
        public override List<Tarefa> GetAll()
        {
            return Query<Tarefa>("SELECT id, tipo, descricao, concluida FROM tarefa ORDER BY id");
        }
    }
}
