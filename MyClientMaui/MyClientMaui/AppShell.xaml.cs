using MyClientMaui.Views;

namespace MyClientMaui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(TrainerDetailPage), typeof(TrainerDetailPage));
        }
    }
}
