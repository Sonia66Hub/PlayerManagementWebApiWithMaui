namespace MyClientMaui.Services{
    using MyClientMaui.Models;
    using MyClientMaui.Models.DTOs;
    using Newtonsoft.Json;
    using System.Net.Http.Headers;
    using System.Net.Http.Json;
    public class TrainerApiService {
        private readonly HttpClient _httpClient;       
        public TrainerApiService(HttpClient httpClient){
            _httpClient = httpClient;
            //_httpClient.BaseAddress = new Uri(DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5201" : "http://localhost:5201");
        }
        public async Task<List<TrainerReadDto>> GetTrainersAsync(){            
            var response = await _httpClient.GetAsync("api/trainers");
            response.EnsureSuccessStatusCode(); 
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<TrainerReadDto>>(json);
        }
        public async Task<TrainerReadDto> GetTrainerAsync(int id){          
            var response = await _httpClient.GetAsync($"api/trainers/{id}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TrainerReadDto>(json);
        }
        public async Task<TrainerReadDto> CreateTrainerAsync(TrainerCreateUpdateDto trainerDto, Stream pictureStream = null){
            var formContent = new MultipartFormDataContent();
            formContent.Add(new StringContent(trainerDto.TrainerName ?? ""), "TrainerName");
            formContent.Add(new StringContent(trainerDto.DateOfBirth?.ToString("yyyy-MM-dd") ?? ""), "DateOfBirth");
            formContent.Add(new StringContent(trainerDto.MobileNo ?? ""), "MobileNo");
            formContent.Add(new StringContent(trainerDto.Email ?? ""), "Email");
            formContent.Add(new StringContent(trainerDto.IsExperienced.ToString()), "IsExperienced");            
            formContent.Add(new StringContent(trainerDto.TrainerSkillsJson ?? "[]"), "TrainerSkillsJson");          
            if (pictureStream != null)
            {
                var pictureContent = new StreamContent(pictureStream);              
                pictureContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");  
                formContent.Add(pictureContent, "PictureFile", Guid.NewGuid().ToString() + ".jpg");
            }
            var response = await _httpClient.PostAsync("api/trainers", formContent);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TrainerReadDto>(json);
        }

        public async Task UpdateTrainerAsync(int id, TrainerCreateUpdateDto trainerDto, Stream pictureStream = null){
            var formContent = new MultipartFormDataContent();
            formContent.Add(new StringContent(trainerDto.TrainerId.ToString()), "TrainerId");
            formContent.Add(new StringContent(trainerDto.TrainerName ?? ""), "TrainerName");
            formContent.Add(new StringContent(trainerDto.DateOfBirth?.ToString("yyyy-MM-dd") ?? ""), "DateOfBirth");
            formContent.Add(new StringContent(trainerDto.MobileNo ?? ""), "MobileNo");
            formContent.Add(new StringContent(trainerDto.Email ?? ""), "Email");
            formContent.Add(new StringContent(trainerDto.Picture ?? ""), "Picture"); 
            formContent.Add(new StringContent(trainerDto.IsExperienced.ToString()), "IsExperienced");
            formContent.Add(new StringContent(trainerDto.TrainerSkillsJson ?? "[]"), "TrainerSkillsJson");            
            if (pictureStream != null){
                var pictureContent = new StreamContent(pictureStream);
                pictureContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                formContent.Add(pictureContent, "PictureFile", Guid.NewGuid().ToString() + ".jpg"); 
            }
            var response = await _httpClient.PutAsync($"api/trainers/{id}", formContent);
            response.EnsureSuccessStatusCode(); 
        }
        public async Task DeleteTrainerAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/trainers/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
