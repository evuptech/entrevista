using Dapper;
using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Projeto.Core.Infrastructure.Database
{
    /// <summary>
    ///     Classe base para serviços CRUD
    /// </summary>
    /// <typeparam name="T">Tipo da entidade</typeparam>
    public abstract class BaseCrudService<T> : ICrudService<T> where T : IEntity
    {
        protected readonly IDatabaseConnection _databaseConnection;

        protected BaseCrudService(IDatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection ?? throw new ArgumentNullException(nameof(databaseConnection));
        }

        /// <summary>
        ///     Consulta que retorna múltiplos resultados
        /// </summary>
        /// <typeparam name="TResult">Tipo do resultado</typeparam>
        /// <param name="sql">SQL da consulta</param>
        /// <param name="param">Parâmetros da consulta</param>
        /// <returns>Lista de resultados</returns>
        protected List<TResult> Query<TResult>(string sql, object param = null)
        {
            using var connection = _databaseConnection.GetConnection();
            return connection.Query<TResult>(sql, param).ToList();
        }

        /// <summary>
        ///     Consulta que retorna um único resultado
        /// </summary>
        /// <typeparam name="TResult">Tipo do resultado</typeparam>
        /// <param name="sql">SQL da consulta</param>
        /// <param name="param">Parâmetros da consulta</param>
        /// <returns>Resultado único ou default</returns>
        protected TResult QueryFirstOrDefault<TResult>(string sql, object param = null)
        {
            using var connection = _databaseConnection.GetConnection();
            return connection.QueryFirstOrDefault<TResult>(sql, param);
        }

        /// <summary>
        ///     Executa os comandos SQL (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="sql">SQL do comando</param>
        /// <param name="param">Parâmetros do comando</param>
        /// <returns>Número de linhas afetadas</returns>
        protected int Execute(string sql, object param = null)
        {
            using var connection = _databaseConnection.GetConnection();
            return connection.Execute(sql, param);
        }

        /// <summary>
        ///     Executa um comando SQL e retorna o ID da última inserção
        /// </summary>
        /// <param name="sql">SQL do comando</param>
        /// <param name="param">Parâmetros do comando</param>
        /// <returns>ID da última inserção</returns>
        protected long ExecuteScalar(string sql, object param = null)
        {
            using var connection = _databaseConnection.GetConnection();
            return connection.ExecuteScalar<long>(sql, param);
        }

        public abstract T GetById(int id);
        public abstract void Insert(T entity);
        public abstract void Update(T entity);
        public abstract void Delete(T entity);
        public abstract List<T> GetAll();
    }
}
