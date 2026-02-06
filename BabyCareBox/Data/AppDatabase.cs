using SQLite;
using BabyCareBox.Models;

namespace BabyCareBox.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection _db;

    public AppDatabase(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<BabyProfile>();
        await _db.CreateTableAsync<VaccineDoseDefinition>();
        await _db.CreateTableAsync<VaccineDoseRecord>();

        await _db.ExecuteAsync(
            "CREATE UNIQUE INDEX IF NOT EXISTS IX_DoseRecord_Baby_DoseDef ON VaccineDoseRecord(BabyId, DoseDefinitionId)");
    }

    public SQLiteAsyncConnection Connection => _db;
}
