using Dapper;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Infrastructure.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Projeto.Core.Services
{
    /// <summary>
    /// Serviço para gerenciar operações CRUD de clientes
    /// </summary>
    public class ClienteService : BaseCrudService<Cliente>
    {
        public ClienteService(IDatabaseConnection databaseConnection) : base(databaseConnection){ }

        private void Validate(Cliente entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (string.IsNullOrWhiteSpace(entity.Nome))
                throw new BusinessException("Nome do cliente é obrigatório");

            if (string.IsNullOrWhiteSpace(entity.Email))
                throw new BusinessException("E-mail do cliente é obrigatório");

            if (entity.DataNascimento == default)
                throw new BusinessException("Data de nascimento do cliente é obrigatória");

            // Verifica se já existe cliente com o mesmo e-mail
            var existingCliente = QueryFirstOrDefault<Cliente>("SELECT id FROM cliente WHERE email = @Email AND id != @Id", 
                new { entity.Email, entity.Id });

            if (existingCliente != null)
            {
                throw new BusinessException("O e-mail informado já está cadastrado");
            }
        }

        public override void Delete(Cliente entity)
        {
            if (entity?.Id <= 0)
                throw new ArgumentException("ID do cliente é obrigatório para exclusão");

            Execute("DELETE FROM cliente WHERE id = @Id", new { entity.Id });
        }

        public override Cliente GetById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID deve ser maior que zero");

            return QueryFirstOrDefault<Cliente>(@"
                SELECT c.id, c.nome, c.data_nascimento as DataNascimento, c.email, c.telefone, c.cidade, c.genero, 
                       c.usuario_responsavel_id as UsuarioResponsavelId,
                       u.id as 'UsuarioResponsavel.Id', u.nome as 'UsuarioResponsavel.Nome'
                FROM cliente c
                LEFT JOIN usuarios u ON c.usuario_responsavel_id = u.id
                WHERE c.id = @Id", new { Id = id });
        }

        public override void Insert(Cliente entity)
        {
            Validate(entity);
            Execute("INSERT INTO cliente (nome, data_nascimento, email, telefone, cidade, genero, usuario_responsavel_id) " +
                "VALUES(@Nome, @DataNascimento, @Email, @Telefone, @Cidade, @Genero, @UsuarioResponsavelId)", entity);
        }

        public override void Update(Cliente entity)
        {
            Validate(entity);
            Execute("UPDATE cliente SET " +
                "nome = @Nome, " +
                "data_nascimento = @DataNascimento, " +
                "email = @Email, " +
                "telefone = @Telefone, " +
                "cidade = @Cidade, " +
                "genero = @Genero, " +
                "usuario_responsavel_id = @UsuarioResponsavelId WHERE id = @Id", entity);
        }

        /// <summary>
        ///     Obtém todos os clientes
        /// </summary>
        /// <returns>Lista de todos os clientes</returns>
        public override List<Cliente> GetAll()
        {
            var sql = @"
                SELECT 
                    c.id, c.nome, c.data_nascimento AS DataNascimento, c.email, c.telefone, c.cidade, c.genero,
                    u.Id, u.Nome
                FROM 
                    cliente c
                LEFT JOIN 
                    usuarios u ON c.usuario_responsavel_id = u.id
                ORDER BY 
                    c.nome";

            using var connection = _databaseConnection.GetConnection();

            // Usa o multi-mapeamento do Dapper para preencher o objeto aninhado
            var clientes = connection.Query<Cliente, Usuario, Cliente>(
                sql,
                (cliente, usuario) =>
                {
                    cliente.UsuarioResponsavel = usuario;
                    return cliente;
                },
                splitOn: "Id" // Divide o resultado da linha onde a coluna 'Id' do usuário é encontrada
            ).ToList();

            return clientes;
        }
    }
}
