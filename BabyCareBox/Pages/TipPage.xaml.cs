using System.Globalization;
using BabyCareBox.Services;

namespace BabyCareBox.Pages;

public partial class TipPage : ContentPage
{
    private const string TipDateKey = "tip_of_day_date";
    private const string TipTextKey = "tip_of_day_text";

    private static readonly string[] Tips31 =
    [
        "Haz mini-jueguitos con tu bebé: sonrisas y calma garantizadas.",
        "Háblale despacio y con cariño: tu voz le da seguridad.",
        "Si llora, prueba primero contacto y calma antes de cambiar de actividad.",
        "Rutina suave para dormir: luz baja, menos ruido y abrazo tranquilo.",
        "Después de comer, ayúdalo a eructar con palmaditas suaves.",
        "Revisa su pañal con frecuencia: cómodo = feliz.",
        "Un paseo corto con sombra ayuda a relajarlo y mejorar su ánimo.",
        "Tiempo piel con piel: fortalece el vínculo y regula su temperatura.",
        "Observa señales de sueño (bostezos, mirada perdida) y adelántate.",
        "Lava tus manos antes de cargarlo: prevención sencilla y eficaz.",
        "Cántale una canción corta: le calma y estimula su atención.",
        "Masaje suave en piernas y barriguita: ideal para la tarde.",
        "Mantén su ropita cómoda: evita etiquetas o costuras que irriten.",
        "Si está inquieto, cambia de posición: a veces solo necesita variar.",
        "Haz pausas sin pantallas: el bebé disfruta tu presencia real.",
        "Aprovecha su momento tranquilo para mirarlo y sonreírle.",
        "Hidrata su piel si está seca, con movimientos suaves y sin frotar.",
        "Si hay visitas, cuida el ruido: un ambiente sereno lo protege.",
        "Una toma tranquila, sin prisas: mejora la succión y reduce gases.",
        "Mantén su cabecita bien apoyada al cargarlo: comodidad y seguridad.",
        "Ventila la habitación unos minutos al día: aire fresco ayuda mucho.",
        "Evita perfumes fuertes cerca del bebé: su olfato es muy sensible.",
        "Si hace calor, ropa ligera y sombra; si hace frío, abrigo por capas.",
        "Habla de lo que haces: “Ahora te cambio”, “Ahora te abrazo”. Le orienta.",
        "Usa voz suave y pausada: tu tranquilidad se contagia.",
        "Si se sobresalta, vuelve a la calma: abrazo y balanceo suave.",
        "Antes de dormir: pañal limpio, ambiente tibio y rutina repetida.",
        "Juega con gestos: sacar la lengua o hacer caritas le encanta.",
        "Revisa su temperatura tocando su nuca: mejor que manos o pies.",
        "Si está molesto, prueba “pausa + abrazo + balanceo” por 1 minuto.",
        "Recuerda: tu calma se contagia; respira y acompáñalo con paciencia."
    ];

    public TipPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ProgressTracker.MarkVisited("tip");
        LoadTipOfTheDay();
    }

    private void LoadTipOfTheDay()
    {
        var todayKey = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var savedDate = Preferences.Get(TipDateKey, string.Empty);
        var savedTip = Preferences.Get(TipTextKey, string.Empty);

        string tipToShow;

        if (savedDate == todayKey && !string.IsNullOrWhiteSpace(savedTip))
        {
            tipToShow = savedTip;
        }
        else
        {
            tipToShow = GenerateDailyTip(DateTime.Today);
            Preferences.Set(TipDateKey, todayKey);
            Preferences.Set(TipTextKey, tipToShow);
        }

        TipTitleLabel.Text = "Consejo del día";
        TipBodyLabel.Text = tipToShow;
    }

    private static string GenerateDailyTip(DateTime date)
    {
        if (Tips31.Length == 0)
            return "Hoy no hay consejo disponible.";

        var index = (date.DayOfYear - 1) % 31;
        return Tips31[index];
    }
}
