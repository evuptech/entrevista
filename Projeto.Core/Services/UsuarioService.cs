using Projeto.Core.Entity;
using Projeto.Core.Infrastructure.Database;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Projeto.Core.Services
{
    public class UsuarioService : BaseCrudService<Usuario>
    {
        public UsuarioService(IDatabaseConnection databaseConnection) : base(databaseConnection)
        {
        }

        public override Usuario GetById(int id)
        {
            var sql = "SELECT Id, Login, Senha, Nome, IsAdministrador, IsAtivo FROM Usuarios WHERE Id = @Id";
            return QueryFirstOrDefault<Usuario>(sql, new { Id = id });
        }

        public override void Insert(Usuario entity)
        {
            var sql = @"INSERT INTO Usuarios (Login, Senha, Nome, IsAdministrador, IsAtivo) 
                       VALUES (@Login, @Senha, @Nome, @IsAdministrador, @IsAtivo)";
            
            entity.Senha = HashPassword(entity.Senha);
            Execute(sql, entity);
        }

        public override void Update(Usuario entity)
        {
            var sql = @"UPDATE Usuarios 
                       SET Login = @Login, Senha = @Senha, Nome = @Nome, 
                           IsAdministrador = @IsAdministrador, IsAtivo = @IsAtivo 
                       WHERE Id = @Id";
            
            if (!string.IsNullOrEmpty(entity.Senha))
            {
                entity.Senha = HashPassword(entity.Senha);
            }
            
            Execute(sql, entity);
        }

        public override void Delete(Usuario entity)
        {
            var sql = "DELETE FROM Usuarios WHERE Id = @Id";
            Execute(sql, new { entity.Id });
        }

        public override List<Usuario> GetAll()
        {
            var sql = "SELECT Id, Login, Senha, Nome, IsAdministrador, IsAtivo FROM Usuarios ORDER BY Nome";
            return Query<Usuario>(sql);
        }

        public List<Usuario> GetUsuariosAtivos()
        {
            var sql = "SELECT Id, Login, Nome, IsAdministrador, IsAtivo FROM Usuarios WHERE IsAtivo = 1 ORDER BY Nome";
            return Query<Usuario>(sql);
        }

        public Usuario Authenticate(string login, string senha)
        {
            var sql = "SELECT Id, Login, Senha, Nome, IsAdministrador, IsAtivo FROM Usuarios WHERE Login = @Login AND IsAtivo = 1";
            var usuario = QueryFirstOrDefault<Usuario>(sql, new { Login = login });

            if (usuario != null)
            {
                var hashedPassword = HashPassword(senha);
                if (hashedPassword == usuario.Senha)
                {
                    return usuario; // Retorna o usuário se a senha estiver correta
                }
            }

            return null; // Retorna nulo se o usuário não for encontrado ou a senha estiver incorreta
        }

        public bool LoginExists(string login, int? excludeId = null)
        {
            string sql;
            object parameters;
            
            if (excludeId.HasValue)
            {
                sql = "SELECT COUNT(1) FROM Usuarios WHERE Login = @Login AND Id != @ExcludeId";
                parameters = new { Login = login, ExcludeId = excludeId.Value };
            }
            else
            {
                sql = "SELECT COUNT(1) FROM Usuarios WHERE Login = @Login";
                parameters = new { Login = login };
            }
            
            var count = QueryFirstOrDefault<int>(sql, parameters);
            return count > 0;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
