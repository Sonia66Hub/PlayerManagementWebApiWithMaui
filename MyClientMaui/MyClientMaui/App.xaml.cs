namespace MyClientMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent(); // এখানে যদি ভুল XAML থাকে, Break() হবে
            MainPage = new AppShell(); // বা নতুন Page
        }
    }

}