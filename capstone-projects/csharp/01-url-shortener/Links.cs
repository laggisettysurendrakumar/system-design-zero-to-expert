using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

static class LinkRules
{
    public static bool TryDestination(string? value, out string result)
    {
        result = "";
        if (string.IsNullOrEmpty(value) || value.Length > 2048 ||
            value.Any(c => char.IsControl(c) || char.IsWhiteSpace(c) || c == '\\') ||
            !Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https") ||
            uri.Host.Length == 0 || uri.UserInfo.Length != 0)
            return false;
        result = uri.AbsoluteUri;
        return result.Length <= 2048;
    }

    public static bool IsCode(string value) =>
        value.Length == 12 && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}

sealed class SqliteLinkStore(string file)
{
    private readonly string connection = new SqliteConnectionStringBuilder
    {
        DataSource = file,
        Mode = SqliteOpenMode.ReadWriteCreate,
        DefaultTimeout = 2,
        Pooling = false
    }.ToString();

    private SqliteConnection Open()
    {
        var db = new SqliteConnection(connection);
        try { db.Open(); return db; }
        catch { db.Dispose(); throw; }
    }

    public void Initialize()
    {
        using var db = Open();
        using var command = db.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS links (
                code TEXT PRIMARY KEY NOT NULL CHECK(length(code) = 12),
                destination TEXT NOT NULL CHECK(length(destination) BETWEEN 1 AND 2048)
            );
            """;
        command.ExecuteNonQuery();
    }

    public string? Create(string destination)
    {
        using var db = Open();
        using var command = db.CreateCommand();
        command.CommandText = """
            INSERT INTO links(code, destination) VALUES ($code, $destination)
            ON CONFLICT(code) DO NOTHING;
            """;
        command.Parameters.AddWithValue("$destination", destination);
        var key = command.Parameters.Add("$code", SqliteType.Text);
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var candidate = Convert.ToBase64String(RandomNumberGenerator.GetBytes(9))
                .Replace('+', '-').Replace('/', '_');
            key.Value = candidate;
            if (command.ExecuteNonQuery() == 1) return candidate;
        }
        return null;
    }

    public string? Resolve(string code)
    {
        using var db = Open();
        using var command = db.CreateCommand();
        command.CommandText = "SELECT destination FROM links WHERE code = $code;";
        command.Parameters.AddWithValue("$code", code);
        return command.ExecuteScalar() as string;
    }
}
