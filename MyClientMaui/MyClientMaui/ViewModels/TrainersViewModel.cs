using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MyClientMaui.Models;
using MyClientMaui.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.Messaging; // Add this using statement
using MyClientMaui.Messages;
using MyClientMaui.Models.DTOs;
namespace MyClientMaui.ViewModels{
    public partial class TrainersViewModel : ObservableObject, IDisposable // Implement IDisposable
    {
        private readonly TrainerApiService _apiService;
        [ObservableProperty]
        private ObservableCollection<TrainerReadDto> trainers;
        [ObservableProperty]
        private bool isLoading;
        [ObservableProperty]
        private TrainerReadDto selectedTrainer;

        partial void OnSelectedTrainerChanged(TrainerReadDto value)
        {
            GoToDetailsCommand.NotifyCanExecuteChanged();
            DeleteTrainerCommand.NotifyCanExecuteChanged();
        }

        public TrainersViewModel(TrainerApiService apiService)
        {
            _apiService = apiService;
            Trainers = new ObservableCollection<TrainerReadDto>();
            LoadTrainersCommand = new AsyncRelayCommand(LoadTrainersAsync);

            // *** REGISTER FOR THE MESSAGE HERE ***
            WeakReferenceMessenger.Default.Register<TrainerSavedMessage>(this, async (recipient, message) =>
            {
                // Ensure the UI update happens on the main thread
                // This is important because the message might be sent from a background thread
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await LoadTrainersCommand.ExecuteAsync(null); // Execute the command to reload candidates
                });
            });
        }

        public IAsyncRelayCommand LoadTrainersCommand { get; }

        private async Task LoadTrainersAsync()
        {
            if (IsLoading) return;
            try
            {
                IsLoading = true;
                SelectedTrainer = null;
                Trainers.Clear();
                var trainerList = await _apiService.GetTrainersAsync();
                foreach (var trainer in trainerList)
                {
                    Trainers.Add(trainer);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading trainers: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to load trainers.", "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task AddNewTrainer()
        {
            await Shell.Current.GoToAsync($"TrainerDetailsPage");
        }

        [RelayCommand(CanExecute = nameof(IsTrainerSelected))]
        private async Task GoToDetails()
        {
            await Shell.Current.GoToAsync($"TrainerDetailsPage?id={SelectedTrainer.TrainerId}");
        }

        [RelayCommand(CanExecute = nameof(IsTrainerSelected))]
        private async Task DeleteTrainer()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert("Confirm", "Are you to delete?", "Yes", "No");
            if (confirm)
            {
                try
                {
                    await _apiService.DeleteTrainerAsync(SelectedTrainer.TrainerId); // ✅ Fixed
                    Trainers.Remove(SelectedTrainer);
                    SelectedTrainer = null;

                    WeakReferenceMessenger.Default.Send(new TrainerSavedMessage(true));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error deleting trainer: {ex.Message}");
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to delete trainer.", "OK");
                }
            }
        }

        [RelayCommand]
        private async Task DeleteTrainerFromItem(TrainerReadDto trainer)
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert("Confirm", $"Are you sure you want to delete {trainer.TrainerName}?", "Yes", "No");
            if (confirm)
            {
                try
                {
                    await _apiService.DeleteTrainerAsync(trainer.TrainerId);
                    Trainers.Remove(trainer);

                    // *** Also send the message if a candidate is deleted from an item in the list ***
                    WeakReferenceMessenger.Default.Send(new TrainerSavedMessage(true));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error deleting trainer: {ex.Message}");
                    await Application.Current.MainPage.DisplayAlert("Error", "Failed to delete trainer.", "OK");
                }
            }
        }

        [RelayCommand]
        private async Task EditTrainerFromItem(TrainerReadDto trainer)
        {
            await Shell.Current.GoToAsync($"TrainerDetailsPage?id={trainer.TrainerId}");
        }

        private bool IsTrainerSelected() => SelectedTrainer != null;

        // *** IMPLEMENT DISPOSE METHOD TO UNREGISTER MESSAGES ***
        public void Dispose()
        {
            // It's good practice to unregister all messages associated with this recipient
            WeakReferenceMessenger.Default.UnregisterAll(this);
        }
    }
}

