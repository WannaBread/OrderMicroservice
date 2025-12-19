using Npgsql;

namespace Infrastructure.Extensions;

public static class NpgsqlCommandExtensions
{
    public static NpgsqlCommand AddParameter(
        this NpgsqlCommand command,
        string name,
        object? value)
    {
        command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }
}