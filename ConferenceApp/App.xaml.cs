namespace ConferenceApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
           // MainPage = new HomePage(new LocalDBService());
           MainPage = new NavigationPage(new TopicsPage());
        }

    }
}