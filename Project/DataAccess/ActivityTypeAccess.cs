using Dapper;
using Microsoft.Data.Sqlite;

public class ActivityTypeAccess
{
    private readonly string _connectionString = "Data Source=DataSources/project.db";

    public List<ActivityTypeModel> GetAll()
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.Query<ActivityTypeModel>(
            "SELECT id AS ID, name AS Name FROM ActivityType ORDER BY name").ToList();
    }

    public ActivityTypeModel GetByID(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.QueryFirstOrDefault<ActivityTypeModel>(
            "SELECT id AS ID, name AS Name FROM ActivityType WHERE id = @Id", new { Id = id });
    }

    public ActivityTypeModel GetByName(string name)
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.QueryFirstOrDefault<ActivityTypeModel>(
            "SELECT id AS ID, name AS Name FROM ActivityType WHERE name = @Name", new { Name = name });
    }

    public void Add(string name)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Execute("INSERT INTO ActivityType (name) VALUES (@Name)", new { Name = name });
    }

    public bool IsUsed(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Activity WHERE ActivityTypeId = @Id", new { Id = id }) > 0;
    }

    public bool Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.Execute("DELETE FROM ActivityType WHERE id = @Id", new { Id = id }) > 0;
    }
}
