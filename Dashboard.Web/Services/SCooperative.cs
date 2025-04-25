using Dashboard.Model;
using Newtonsoft.Json;

namespace Dashboard.Web.Services
{
    public class SCooperative : ICooperative
    {
        private readonly HttpClient httpClient;
        private readonly string application = "Cooperative";
        public SCooperative(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<Cooperative> Add(Cooperative newRecord)
        {
            var postTask = await httpClient.PostAsJsonAsync($"api/{application}/Add/", newRecord);
            return JsonConvert.DeserializeObject<Cooperative>(postTask.Content.ReadAsStringAsync().Result);
        }

        public async Task<Cooperative> Delete(Cooperative deletedRecord)
        {
            var postTask = await httpClient.PostAsJsonAsync($"api/{application}/Delete/", deletedRecord);
            return JsonConvert.DeserializeObject<Cooperative>(postTask.Content.ReadAsStringAsync().Result);
        }

        public async Task<Cooperative> GetDetails(int id)
        {
            return await httpClient.GetFromJsonAsync<Cooperative>($"api/{application}/GetDetails/{id}");
        }

        public async Task<IEnumerable<Cooperative>> GetList()
        {
            return await httpClient.GetFromJsonAsync<Cooperative[]>($"api/{application}/GetList/");
        }

        public async Task<Cooperative> Update(Cooperative updatedRecord)
        {
            var putTask = await httpClient.PutAsJsonAsync($"api/{application}/Update/", updatedRecord);
            return JsonConvert.DeserializeObject<Cooperative>(putTask.Content.ReadAsStringAsync().Result);
        }

        public async Task<bool> CheckNameExistence(string name)
        {
            return await httpClient.GetFromJsonAsync<bool>($"api/{application}/CheckNameExistence/{name}");
        }

        public async Task<bool> CheckNameExistenceById(int id, string name)
        {
            return await httpClient.GetFromJsonAsync<bool>($"api/{application}/CheckNameExistenceById/{id}/{name}");
        }
    }
}
