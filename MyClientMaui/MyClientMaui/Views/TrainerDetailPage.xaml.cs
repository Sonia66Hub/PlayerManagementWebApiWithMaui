using MyClientMaui.ViewModels;

namespace MyClientMaui.Views;

public partial class TrainerDetailPage : ContentPage
{
    // ViewModel Dependency Injected
    public TrainerDetailPage(TrainerDetailViewModel viewModel)
    {
        InitializeComponent();

        // BindingContext ??????? ??? ?????
        BindingContext = viewModel;
    }
}
