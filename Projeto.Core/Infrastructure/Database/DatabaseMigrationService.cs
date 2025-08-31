using Dapper;
using Projeto.Core.Infrastructure.Database;
using Projeto.Core.Entity;
using System;
using System.Data.SQLite;
using System.IO;
using System.Linq;

namespace Projeto.Core.Infrastructure.Database
{
    /// <summary>
    ///     Serviço para gerenciar migrations do banco de dados
    /// </summary>
    public class DatabaseMigrationService
    {
        private readonly IDatabaseConnection _databaseConnection;
        private readonly ICrudService<Tarefa> _tarefaService;
        private const string DBNAME = "banco.db";

        public DatabaseMigrationService(IDatabaseConnection databaseConnection, ICrudService<Tarefa> tarefaService)
        {
            _databaseConnection = databaseConnection ?? throw new ArgumentNullException(nameof(databaseConnection));
            _tarefaService = tarefaService ?? throw new ArgumentNullException(nameof(tarefaService));
        }

        /// <summary>
        ///     Executa todas as migrations pendentes
        /// </summary>
        public void RunMigrations()
        {
            // Cria o arquivo do banco se não existir
            if (!File.Exists(DBNAME))
            {
                SQLiteConnection.CreateFile(DBNAME);
            }

            using var connection = _databaseConnection.GetConnection() as SQLiteConnection;

            // Cria tabela de migrations se não existir
            var migrationTable = connection.Query<string>("SELECT name FROM sqlite_master WHERE type='table' AND name = 'migration'").FirstOrDefault();
            if (string.IsNullOrEmpty(migrationTable))
            {
                connection.Execute("CREATE TABLE migration (code TEXT PRIMARY KEY)");
            }

            // Executa migrations pendentes
            var migrations = connection.Query<string>("SELECT code FROM migration").ToList();

            // Migrações de criação de tabelas
            if (!migrations.Contains("usuarios"))
            {
                ExecuteMigrationUsuarios(connection);
                connection.Execute("INSERT INTO migration VALUES('usuarios')");
            }
            if (!migrations.Contains("m1"))
            {
                ExecuteMigrationM1(connection);
                connection.Execute("INSERT INTO migration VALUES('m1')");
            }
            if (!migrations.Contains("m2"))
            {
                ExecuteMigrationM2(connection);
                connection.Execute("INSERT INTO migration VALUES('m2')");
            }
            if (!migrations.Contains("tarefa"))
            {
                ExecuteMigrationTarefa(connection);
                connection.Execute("INSERT INTO migration VALUES('tarefa')");
            }
            if (!migrations.Contains("cliente_usuario"))
            {
                ExecuteMigrationClienteUsuario(connection);
                connection.Execute("INSERT INTO migration VALUES('cliente_usuario')");
            }

            // Migrações de dados (seeds)
            if (!migrations.Contains("seed_usuarios"))
            {
                ExecuteSeedUsuarios(connection);
                connection.Execute("INSERT INTO migration VALUES('seed_usuarios')");
            }
            if (!migrations.Contains("seed1"))
            {
                ExecuteSeedData(connection);
                connection.Execute("INSERT INTO migration VALUES('seed1')");
            }
        }

        private void ExecuteMigrationM1(SQLiteConnection connection)
        {
            connection.Execute(
                @"CREATE TABLE cliente (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nome TEXT NOT NULL,
                    data_nascimento DATETIME NOT NULL,
                    telefone TEXT NOT NULL,
                    cidade TEXT NOT NULL,
                    genero TEXT NOT NULL
                )");
        }

        private void ExecuteMigrationM2(SQLiteConnection connection)
        {
            connection.Execute("ALTER TABLE cliente ADD email TEXT");
        }

        private void ExecuteMigrationTarefa(SQLiteConnection connection)
        {
            connection.Execute(
                @"CREATE TABLE tarefa (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    tipo TEXT NOT NULL,
                    descricao TEXT NOT NULL,
                    concluida INTEGER NOT NULL
                )");
        }

        private void ExecuteSeedData(SQLiteConnection connection)
        {
            string sql = "INSERT INTO cliente (nome, data_nascimento, email, telefone, cidade, genero) Values (@Nome, @DataNascimento, @Email, @Telefone, @Cidade, @Genero);";

            var clientes = new[]
            {
                new { Nome = "Joaquim Ferreira", Email = "joaquim.ferreira@evup.com.br", DataNascimento = new DateTime(1990, 01, 17), Telefone = "11 99876-5432", Cidade = "São Paulo", Genero = "Masculino" },
                new { Nome = "Maria Fernandes", Email = "maria.fernandes@evup.com.br", DataNascimento = new DateTime(1993, 03, 21), Telefone = "21 98765-4321", Cidade = "Rio de Janeiro", Genero = "Feminino" },
                new { Nome = "Guilmar Moreira", Email = "joaquimguilmar.moreira@evup.com.br", DataNascimento = new DateTime(1994, 05, 05), Telefone = "31 97654-3210", Cidade = "Belo Horizonte", Genero = "Masculino" },
                new { Nome = "Robson Silvano", Email = "robson.silvano@evup.com.br", DataNascimento = new DateTime(2000, 05, 10), Telefone = "41 96543-2109", Cidade = "Curitiba", Genero = "Masculino" },
                new { Nome = "Anderson da Silva", Email = "anderson.silva@evup.com.br", DataNascimento = new DateTime(2001, 08, 17), Telefone = "51 95432-1098", Cidade = "Porto Alegre", Genero = "Masculino" },
                new { Nome = "Elaine Juscen", Email = "elaine.juscen@evup.com.br", DataNascimento = new DateTime(2001, 10, 21), Telefone = "85 94321-0987", Cidade = "Fortaleza", Genero = "Feminino" },
                new { Nome = "Beatriz Filippa", Email = "beatriz.filippa@evup.com.br", DataNascimento = new DateTime(2002, 01, 11), Telefone = "61 93210-9876", Cidade = "Brasília", Genero = "Feminino" },
                new { Nome = "Dorotti Galvão", Email = "dorotti.galvao@evup.com.br", DataNascimento = new DateTime(2002, 02, 01), Telefone = "71 92109-8765", Cidade = "Salvador", Genero = "Feminino" },
            };

            connection.Execute(sql, clientes);

            var tarefas = new[]
            {
                new { Tipo = "💄style", Descricao = "O formulário de edição de clientes está sendo exibido na direita da tela. Coloque-o logo abaixo do título;" },
                new { Tipo = "💄style", Descricao = "No formulário de exclusão de clientes, altere a cor do botão de azul para vermelho;" },
                new { Tipo = "🐛bug", Descricao = "Na edição do cadastro de clientes, o campo e-mail está com uma restrição para aceitar apenas 12 caracteres, aumente para 120;" },
                new { Tipo = "🐛bug", Descricao = "Na listagem do cadastro de clientes, a edição está apresentando um comportamento estranho, os dados apresentados nem sempre representam o registro selecionado. Corrija esse problema;" },
                new { Tipo = "🐛bug", Descricao = "Na edição do cadastro de clientes, o campo data de nascimento não está sendo atualizado. Corrija este problema;" },
                new { Tipo = "✨feature", Descricao = "O cadastro de clientes está incompleto, inclua os campos telefone, cidade e gênero;" },
                new { Tipo = "✨feature", Descricao = "Inclua as colunas faltantes na exibição da listagem de clientes (data de nascimento, telefone, cidade e gênero);" },
                new { Tipo = "♻️refactor", Descricao = "As migrations (controle de criação e atualização das tabelas do banco de dados) estão em um local inapropriado no código fonte. Faça um melhor gerenciamento para isso;" },
                new { Tipo = "♻️refactor", Descricao = "Encapsule todo código fonte inerente a regras de negócio dentro de classes de serviço (reaproveite o máximo de código que puder);" },
                new { Tipo = "♻️refactor", Descricao = "A conexão com o banco de dados em toda a aplicação está sendo feita de forma redundante. Faça um melhor gerenciamento para isso;" },
                new { Tipo = "♻️refactor", Descricao = "Aplique injeção de dependência para fornecer os serviços para a aplicação;" },
                new { Tipo = "✨feature", Descricao = "Inclua a funcionalidade para cadastrar um novo cliente;" },
                new { Tipo = "💡comments", Descricao = "Existem TODOs (tarefas pendentes) espalhadas pelo código fonte (bem como adicionar comentários em classes ou tratar algum erro). Localize esses itens e implemente a solução;" },
                new { Tipo = "✨feature", Descricao = "Crie um sistema de log para a aplicação. Grave todas as vezes que um registro for alterado no sistema;" },
                new { Tipo = "✨feature", Descricao = "Crie um cadastro de usuários para o sistema. O cadastro deve ter login, senha, nome, se é administrador ou não e se está ativo ou inativo. (não é necessário implementar edição ou exclusão de registros);" },
                new { Tipo = "✨feature", Descricao = "Crie um campo de usuário responsável no cadastro de clientes, deve ser do tipo seleção e refletir os dados do cadastro de usuários;" },
                new { Tipo = "✨feature", Descricao = "Implemente o login da aplicação, fazendo a autenticação dos usuários com base no cadastro de usuários;" },
                new { Tipo = "✨feature", Descricao = "Garanta que apenas usuários administradores possam dar manutenção no cadastro de usuários;" }
            };

            connection.Execute("INSERT INTO tarefa (tipo, descricao, concluida) VALUES(@Tipo, @Descricao, @Concluida)",
                tarefas.Select(t => new { t.Tipo, t.Descricao, Concluida = false }));
        }

        private void ExecuteMigrationUsuarios(SQLiteConnection connection)
        {
            connection.Execute(
                @"CREATE TABLE Usuarios (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    Senha TEXT NOT NULL,
                    Nome TEXT NOT NULL,
                    IsAdministrador INTEGER NOT NULL DEFAULT 0,
                    IsAtivo INTEGER NOT NULL DEFAULT 1
                )");
        }

        private void ExecuteMigrationClienteUsuario(SQLiteConnection connection)
        {
            connection.Execute("ALTER TABLE cliente ADD usuario_responsavel_id INTEGER REFERENCES usuarios(id)");
        }

        private void ExecuteSeedUsuarios(SQLiteConnection connection)
        {
            var usuarios = new[]
            {
                new { Login = "admin", Senha = "admin", Nome = "Administrador", IsAdministrador = true, IsAtivo = true },
                new { Login = "usuario1", Senha = "123456", Nome = "Usuário Padrão", IsAdministrador = false, IsAtivo = true }
            };

            foreach (var usuario in usuarios)
            {
                var hashedPassword = HashPassword(usuario.Senha);
                connection.Execute(
                    "INSERT INTO Usuarios (Login, Senha, Nome, IsAdministrador, IsAtivo) VALUES (@Login, @Senha, @Nome, @IsAdministrador, @IsAtivo)",
                    new { usuario.Login, Senha = hashedPassword, usuario.Nome, usuario.IsAdministrador, usuario.IsAtivo });
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}