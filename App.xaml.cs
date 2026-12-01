using CourtGame.Services;

namespace CourtGame
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            DataRepository.Init();
            MainPage = new AppShell();
        }
    }
}
