
using CommunityToolkit.Mvvm.Messaging;
using PoznejHrademMaui.Pages;
using PoznejHrademMaui.Services;

namespace PoznejHrademMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Infocenter.Command = new Command(async () => await Browser.OpenAsync("https://infocentrum.jh.cz/"));
            Routing.RegisterRoute("enigma", typeof(PoznejHrademMaui.Pages.EnigmaPage));
            Application.Current.Resources["EnigmaPage"] = "Formulář";
            WeakReferenceMessenger.Default.Register<ScanQrRequestedMessage>(this, async (r, m) =>
            {
                await Shell.Current.GoToAsync("enigma?camera=true");
            });

        }

        /*public Task GoToEnigmaPage(bool camera)
        {
            return GoToAsync($"enigma?camera={camera}");
        }*/
    }
}
