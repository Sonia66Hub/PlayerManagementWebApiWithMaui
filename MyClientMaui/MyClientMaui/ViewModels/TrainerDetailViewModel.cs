using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyClientMaui.Models;
using MyClientMaui.Services;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.Messaging;
using MyClientMaui.Messages;
using MyClientMaui.Models.DTOs;
namespace MyClientMaui.ViewModels
{
    [QueryProperty(nameof(TrainerId), "id")]
    public partial class TrainerDetailViewModel : ObservableObject
    {
        private readonly TrainerApiService _apiService;
        private readonly SkillApiService _skillApiService;
        [ObservableProperty]
        private int trainerId;
        [ObservableProperty]
        private string trainerName;
        [ObservableProperty]
        private DateTime dateOfBirth = DateTime.Today;
        [ObservableProperty]
        private string mobileNo;
        [ObservableProperty]
        private string email;
        [ObservableProperty]
        private string picture;
        [ObservableProperty]
        private bool isExperienced;
        [ObservableProperty]
        private ObservableCollection<SkillReadDto> availableSkills;
        [ObservableProperty]
        private SkillReadDto selectedAvailableSkill;
        [ObservableProperty]
        private int currentSkillExperience;
        [ObservableProperty]
        private ObservableCollection<TrainerSkillDto> trainerSkills;
        [ObservableProperty]
        private ImageSource imageSource;
        private Stream _selectedPictureStream;

        public TrainerDetailViewModel(TrainerApiService apiService, SkillApiService skillApiService)
        {
            _apiService = apiService;
            _skillApiService = skillApiService;
            TrainerSkills = new ObservableCollection<TrainerSkillDto>();
            AvailableSkills = new ObservableCollection<SkillReadDto>();
            LoadAvailableSkills();
        }

        public TrainerDetailViewModel()
        {
        }

        partial void OnTrainerIdChanged(int value)
        {
            if (value > 0) { LoadTrainer(value); }
            else
            {
                TrainerName = string.Empty;
                DateOfBirth = DateTime.Today;
                MobileNo = string.Empty;
                Email = string.Empty;
                Picture = string.Empty;
                IsExperienced = false;
                TrainerSkills.Clear();
                ImageSource = null;
                _selectedPictureStream?.Dispose();
                _selectedPictureStream = null;
            }
        }
        private async void LoadTrainer(int id)
        {
            try
            {
                var fetchedTrainer = await _apiService.GetTrainerAsync(id);
                if (fetchedTrainer != null)
                {
                    TrainerId = fetchedTrainer.TrainerId;
                    TrainerName = fetchedTrainer.TrainerName;
                    DateOfBirth = fetchedTrainer.DateOfBirth ?? DateTime.Today;
                    MobileNo = fetchedTrainer.MobileNo;
                    Email = fetchedTrainer.Email;
                    Picture = fetchedTrainer.Picture;
                    IsExperienced = fetchedTrainer.IsExperienced;
                    if (!string.IsNullOrEmpty(Picture) && Picture != "noimage.png")
                    {
                        string imageUrl = $"{MauiProgram.GetBaseApiUrl()}images/{Picture}";
                        ImageSource = ImageSource.FromUri(new Uri(imageUrl));
                    }
                    else { ImageSource = null; }
                    TrainerSkills.Clear();
                    if (fetchedTrainer.TrainerSkills != null)
                    {
                        foreach (var skill in fetchedTrainer.TrainerSkills)
                        {
                            var fullSkill = AvailableSkills.FirstOrDefault(s => s.SkillId == skill.SkillId);
                            TrainerSkills.Add(new TrainerSkillDto
                            {
                                SkillId = skill.SkillId,
                                SkillName = fullSkill?.SkillName,
                                Experience = skill.Experience
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading trainer: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", $"Failed to load trainer details: {ex.Message}", "OK");
            }
        }
        private async void LoadAvailableSkills()
        {
            try
            {
                var skills = await _skillApiService.GetAllSkillsAsync();
                AvailableSkills.Clear();
                foreach (var skill in skills)
                {
                    AvailableSkills.Add(skill);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading available skills: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", $"Failed to load available skills: {ex.Message}", "OK");
            }
        }
        [RelayCommand]
        private async void AddSkill()
        {
            if (SelectedAvailableSkill == null)
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please select a skill.", "OK");
                return;
            }
            if (CurrentSkillExperience <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please enter a valid skill experience.", "OK");
                return;
            }
            if (TrainerSkills.Any(s => s.SkillId == SelectedAvailableSkill.SkillId))
            {
                await Application.Current.MainPage.DisplayAlert("Information", $"{SelectedAvailableSkill.SkillName} is already added.", "OK");
                return;
            }
            TrainerSkills.Add(new TrainerSkillDto
            {
                SkillId = SelectedAvailableSkill.SkillId,
                SkillName = SelectedAvailableSkill.SkillName,
                Experience = CurrentSkillExperience
            });
            SelectedAvailableSkill = null;
            currentSkillExperience = 0;
        }
        [RelayCommand]
        private void RemoveSkill(TrainerSkillDto skillToRemove)
        {
            if (skillToRemove != null)
            {
                TrainerSkills.Remove(skillToRemove);
            }
        }

        [RelayCommand]
        private async Task SaveTrainer()
        {
            if (string.IsNullOrWhiteSpace(TrainerName))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Trainer Name is required.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(MobileNo))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Mobile Number is required.", "OK");
                return;
            }
            var trainerDto = new TrainerCreateUpdateDto
            {
                TrainerId = this.TrainerId,
                TrainerName = this.TrainerName,
                DateOfBirth = this.DateOfBirth,
                MobileNo = this.MobileNo,
                Email = this.Email,
                Picture = this.Picture,
                IsExperienced = this.IsExperienced,
                TrainerSkillsJson = JsonConvert.SerializeObject(
                    this.TrainerSkills.Select(s => new { s.SkillId, s.Experience }).ToList()
                )
            };
            try
            {
                if (this.TrainerId == 0)
                {
                    await _apiService.CreateTrainerAsync(trainerDto, _selectedPictureStream);
                    await Application.Current.MainPage.DisplayAlert("Success", "Trainer created successfully!", "OK");
                }
                else
                {
                    await _apiService.UpdateTrainerAsync(this.TrainerId, trainerDto, _selectedPictureStream);
                    await Application.Current.MainPage.DisplayAlert("Success", "Trainer updated successfully!", "OK");
                }

                _selectedPictureStream?.Dispose();
                _selectedPictureStream = null;

                // *** Send the message after successful save ***
                WeakReferenceMessenger.Default.Send(new TrainerSavedMessage(true));

                await Shell.Current.GoToAsync("..");
            }
            catch (HttpRequestException httpEx)
            {
                Debug.WriteLine($"HTTP Error saving trainer: {httpEx.Message}");
                string errorContent = "No additional details.";
                if (httpEx.Data.Contains("ResponseContent"))
                {
                    errorContent = httpEx.Data["ResponseContent"]?.ToString();
                }
                await Application.Current.MainPage.DisplayAlert("API Error", $"Failed to save trainer. {httpEx.Message}. Details: {errorContent}", "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving trainer: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task PickImage()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Select a Photo",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    ImageSource = ImageSource.FromFile(result.FullPath);
                    _selectedPictureStream?.Dispose();
                    _selectedPictureStream = await result.OpenReadAsync();
                    Picture = result.FileName;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error picking image: {ex.Message}");
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to pick image.", "OK");
            }
        }

        [RelayCommand]
        private async Task DeleteTrainer()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert("Confirm Deletion", "Want to delete this trainer?", "Yes", "No");
            if (confirm)
            {
                try
                {
                    await _apiService.DeleteTrainerAsync(this.TrainerId);
                    await Application.Current.MainPage.DisplayAlert("Success", "Trainer deleted successfully!", "OK");

                    // *** Also send the message if a candidate is deleted from the detail page ***
                    WeakReferenceMessenger.Default.Send(new TrainerSavedMessage(true));

                    await Shell.Current.GoToAsync("..");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error deleting trainer: {ex.Message}");
                    await Application.Current.MainPage.DisplayAlert("Error", $"Failed to delete trainer: {ex.Message}", "OK");
                }
            }
        }
    }
}