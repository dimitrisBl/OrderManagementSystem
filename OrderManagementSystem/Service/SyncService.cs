using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using OrderManagementSystem.Interfaces;

namespace OrderManagementSystem.Service
{
    public class SyncService<T> where T : class, IEntity, new()
    {
        private readonly LocalDbService<T> _localDbService;
        private readonly HttpClient _httpClient;

        public SyncService(LocalDbService<T> localDbService, HttpClient httpClient)
        {
            _localDbService = localDbService;
            _httpClient = httpClient;
        }

        public async Task<bool> SyncSingleEntityAsync(T entity,bool update)
        {
            try
            {
                HttpResponseMessage response = new HttpResponseMessage();
                if (update) 
                {
                    response= await _httpClient.PutAsJsonAsync($"/{typeof(T).Name.ToLower()}s", entity); 
                }
                else 
                {
                    response=await _httpClient.PostAsJsonAsync($"/{typeof(T).Name.ToLower()}s", entity);
                }
                Debug.WriteLine($"Response Status Code: {response.StatusCode}");
                Debug.WriteLine($"Response Reason Phrase: {response.ReasonPhrase}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.Print("Error in SyncSingleEntity: " + ex.Message);
                return false;
            }
        }
    }
}
