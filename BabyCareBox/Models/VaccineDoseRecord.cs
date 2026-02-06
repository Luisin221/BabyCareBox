using SQLite;

namespace BabyCareBox.Models;

public class VaccineDoseRecord
{
    [PrimaryKey]
    public string Key { get; set; } = ""; // Ej: "2M_HEXA_1"

    public int BabyId { get; set; }

    public string Title { get; set; } = "";
    public DateTime DueDate { get; set; }

    // Para futuro: marcada como aplicada
    public bool Done { get; set; }
    public DateTime? DoneDate { get; set; }
}
