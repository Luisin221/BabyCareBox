using SQLite;

namespace BabyCareBox.Services;

public class LocalDb
{
    private readonly SQLiteAsyncConnection _db;

    public LocalDb(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<Models.BabyProfile>();
        await _db.CreateTableAsync<Models.VaccineDoseRecord>();
    }

    public Task<int> UpsertBabyAsync(Models.BabyProfile baby)
        => _db.InsertOrReplaceAsync(baby);

    public async Task<Models.BabyProfile?> GetBabyAsync()
    {
        // Asumimos 1 bebé registrado. Si tendrás varios, lo cambiamos.
        return await _db.Table<Models.BabyProfile>().FirstOrDefaultAsync();
    }

    public Task<int> SaveDoseRecordAsync(Models.VaccineDoseRecord rec)
        => _db.InsertOrReplaceAsync(rec);

    public Task<List<Models.VaccineDoseRecord>> GetDoseRecordsAsync()
        => _db.Table<Models.VaccineDoseRecord>().ToListAsync();
}
