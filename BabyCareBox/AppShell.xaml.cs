using BabyCareBox.Pages;

namespace BabyCareBox;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("diploma", typeof(DiplomaPage));
        // Rutas fuera de la TabBar (pantallas internas)
        Routing.RegisterRoute("menu", typeof(MenuPage));
        Routing.RegisterRoute("tip", typeof(TipPage));
        Routing.RegisterRoute("baby", typeof(BabyProfilePage));
        Routing.RegisterRoute("kit", typeof(KitProductsPage));

        Routing.RegisterRoute("info/breastfeeding", typeof(InfoBreastfeedingPage));
        Routing.RegisterRoute("info/cord", typeof(InfoCordCarePage));
        Routing.RegisterRoute("info/sleep", typeof(InfoSafeSleepPage));
        Routing.RegisterRoute("info/vaccines", typeof(InfoVaccinesPage));
        Routing.RegisterRoute("info/firstaid", typeof(InfoFirstAidPage));
        Routing.RegisterRoute("info/emotional", typeof(InfoEmotionalHealthPage));
    }
}
