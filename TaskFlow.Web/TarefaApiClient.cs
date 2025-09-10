namespace TaskFlow.Web
{
    public class TarefaApiClient
    {
        private readonly HttpClient _http;

        public TarefaApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<Guid?> AgendarTarefaAsync(object tarefa)
        {
            var response = await _http.PostAsJsonAsync("/tarefas", tarefa);
            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, Guid>>();
            return result?["id"];
        }
    }

}
