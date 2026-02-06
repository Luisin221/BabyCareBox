using System.Text.Json;
using BabyCareBox.Data;
using BabyCareBox.Models;

namespace BabyCareBox.Services;

public class VaccineSeedService
{
    private readonly AppDatabase _database;

    public VaccineSeedService(AppDatabase database)
    {
        _database = database;
    }

    public async Task SeedAsync()
    {
        // Verificar si ya hay datos
        var count = await _database.Connection
            .Table<VaccineDoseDefinition>()
            .CountAsync();

        if (count > 0)
            return;

        // Leer JSON desde Resources/Raw
        using var stream = await FileSystem.OpenAppPackageFileAsync("vaccines_msp_ec_2025.json");
        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();

        var vaccines = JsonSerializer.Deserialize<List<VaccineDoseDefinition>>(json);

        if (vaccines == null)
            return;

        await _database.Connection.InsertAllAsync(vaccines);
    }
}
