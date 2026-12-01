using CadastroFaculdade.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;

namespace CadastroFaculdade.Data
{
    public static class DatabaseInitializer
    {
        public static bool Initialize(string connectionString, string? bootstrapUsername, string? bootstrapPassword)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS produto (
                        codigo INTEGER PRIMARY KEY AUTOINCREMENT,
                        nome TEXT NOT NULL,
                        preco TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS funcionario (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        usuario TEXT NOT NULL UNIQUE,
                        senha_hash TEXT NOT NULL
                    );";
                command.ExecuteNonQuery();
            }

            var hasUsername = !string.IsNullOrWhiteSpace(bootstrapUsername);
            var hasPassword = !string.IsNullOrWhiteSpace(bootstrapPassword);
            if (hasUsername != hasPassword)
            {
                throw new InvalidOperationException(
                    "Configure BootstrapEmployee:Username e BootstrapEmployee:Password juntos para criar o funcionário inicial.");
            }

            if (!hasUsername)
            {
                return false;
            }

            if (bootstrapPassword!.Length < 10)
            {
                throw new InvalidOperationException("A senha inicial do funcionário deve ter pelo menos 10 caracteres.");
            }

            var employee = new Funcionario { Usuario = bootstrapUsername!.Trim() };
            employee.SenhaHash = new PasswordHasher<Funcionario>().HashPassword(employee, bootstrapPassword);

            using var insert = connection.CreateCommand();
            insert.CommandText = @"
                INSERT INTO funcionario (usuario, senha_hash)
                VALUES (@usuario, @senhaHash)
                ON CONFLICT(usuario) DO UPDATE SET senha_hash = excluded.senha_hash;";
            insert.Parameters.AddWithValue("@usuario", employee.Usuario);
            insert.Parameters.AddWithValue("@senhaHash", employee.SenhaHash);
            insert.ExecuteNonQuery();

            return true;
        }
    }
}
