using BabyCareBox.Data;
using BabyCareBox.Services;

namespace BabyCareBox;

public partial class App : Application
{
    private readonly AppDatabase _database;
    private readonly VaccineSeedService _seedService;

    public App(AppDatabase database, VaccineSeedService seedService)
    {
        InitializeComponent();

        _database = database;
        _seedService = seedService;

        // Arranque seguro (sin bloquear UI y capturando errores)
        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        try
        {
            await _database.InitAsync();
            await _seedService.SeedAsync();
        }
        catch (Exception ex)
        {
            // En release, evita crash silencioso. Mínimo: log.
            System.Diagnostics.Debug.WriteLine($"[INIT ERROR] {ex}");
        }
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
