using Npgsql;

var connString = "Host=localhost;Port=5432;Database=SEW;Username=SEW;Password=SEW";

await using var conn = new NpgsqlConnection(connString);
await conn.OpenAsync();

await using var cmd = new NpgsqlCommand("SELECT * FROM public.sampledata", conn);
await using var reader = await cmd.ExecuteReaderAsync();

while (await reader.ReadAsync())
{
    Console.WriteLine($"{reader["id"]} {reader["vorname"]} {reader["nachname"]}");
}