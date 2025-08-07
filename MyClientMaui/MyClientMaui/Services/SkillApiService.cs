using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using MyClientMaui.Models;
using MyClientMaui.Models.DTOs;
namespace MyClientMaui.Services{
    public class SkillApiService {
        private readonly HttpClient _httpClient;   
        public SkillApiService(HttpClient httpClient){
            _httpClient = httpClient;
            //_httpClient.BaseAddress = new Uri(DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5201" : "http://localhost:5201");  
        }
        public async Task<List<SkillReadDto>> GetAllSkillsAsync(){
            try {                
                var response = await _httpClient.GetAsync("api/skills");
                response.EnsureSuccessStatusCode();                 
                return await response.Content.ReadFromJsonAsync<List<SkillReadDto>>();
            }
            catch (HttpRequestException ex){                
                Console.WriteLine($"Error fetching skills: {ex.Message}");              
                return new List<SkillReadDto>(); }
        }
    }
}
