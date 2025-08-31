using System.Data;

namespace Projeto.Core.Infrastructure.Database
{
    /// <summary>
    /// Interface para gerenciar conexões de banco de dados de forma centralizada
    /// </summary>
    public interface IDatabaseConnection
    {
        /// <summary>
        /// Obtém uma conexão ativa com o banco de dados
        /// </summary>
        /// <returns>IDbConnection ativa</returns>
        IDbConnection GetConnection();
        
        /// <summary>
        /// Obtém a string de conexão configurada
        /// </summary>
        /// <returns>String de conexão</returns>
        string GetConnectionString();
    }
}
