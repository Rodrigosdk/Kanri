using Npgsql;
using Testcontainers.PostgreSql;

namespace CommonTestUtilities.Database;

// Um único servidor por processo de teste, criado na primeira fixture; cada fixture recebe
// um banco próprio nele. O Testcontainers remove o container quando o processo termina.
public sealed class TestDatabase(string databaseName)
{
    private static readonly SemaphoreSlim StartLock = new(1, 1);
    private static PostgreSqlContainer? _server;

    private readonly string _databaseName = $"{databaseName}_{Guid.NewGuid():N}"[..(databaseName.Length + 9)];

    public string ConnectionString =>
        new NpgsqlConnectionStringBuilder(Server.GetConnectionString()) { Database = _databaseName }.ConnectionString;

    private static PostgreSqlContainer Server =>
        _server ?? throw new InvalidOperationException("Chame StartServerAsync antes de usar o banco de testes.");

    public static async Task StartServerAsync()
    {
        await StartLock.WaitAsync();
        try
        {
            if (_server is not null)
                return;

            var server = new PostgreSqlBuilder("postgres:17-alpine")
                .WithUsername("kanri")
                .WithPassword("test-password")
                .Build();
            await server.StartAsync();
            _server = server;
        }
        finally
        {
            StartLock.Release();
        }
    }
}
