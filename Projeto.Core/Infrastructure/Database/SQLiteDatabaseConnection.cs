using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SQLite;

namespace Projeto.Core.Infrastructure.Database
{
    /// <summary>
    /// Implementação concreta para gerenciar conexões SQLite
    /// </summary>
    public class SQLiteDatabaseConnection : IDatabaseConnection
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public SQLiteDatabaseConnection(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection") ?? "Data Source=banco.db";
        }

        /// <summary>
        /// Obtém uma conexão ativa com o banco de dados SQLite
        /// </summary>
        /// <returns>SQLiteConnection ativa</returns>
        public IDbConnection GetConnection()
        {
            var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Obtém a string de conexão configurada
        /// </summary>
        /// <returns>String de conexão</returns>
        public string GetConnectionString()
        {
            return _connectionString;
        }
    }
}
