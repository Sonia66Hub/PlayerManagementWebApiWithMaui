using MyClientMaui.ViewModels;

namespace MyClientMaui.Views;

public partial class TrainersPage : ContentPage
{
    public TrainersPage(TrainersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TrainersViewModel viewModel)
        {
            await viewModel.LoadTrainersCommand.ExecuteAsync(null);
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is TrainersViewModel viewModel)
        {
            viewModel.Dispose();
        }
    }
}