using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;

[ApiController]
[Route("api/[controller]")]
public class TarefasController : ControllerBase
{
    private readonly HttpClient _httpClient;

    // Construtor recebe HttpClientFactory (registrado no Program.cs)
    public TarefasController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
    }

    [HttpPost]
    public async Task<IActionResult> CriarTarefa([FromBody] JsonElement dados)
    {
        /*
         Aqui recebemos qualquer JSON vindo do cliente.
         Exemplo esperado:
         {
             "nome": "Wellington"
         }
        */

        // Converte o JSON recebido para string
        var json = dados.GetRawText();

        // Cria conteúdo HTTP para enviar para FastAPI
        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        // Chama o endpoint da FastAPI
        var response = await _httpClient.PostAsync(
            "http://fastapi:8000/processar",
            content
        );

        // Lê resposta da FastAPI
        var result = await response.Content.ReadAsStringAsync();

        // Retorna resposta da FastAPI para o cliente
        return Content(result, "application/json");
    }

    [HttpGet("{taskId}")]
    public async Task<IActionResult> ConsultarStatus(string taskId)
    {
        var response = await _httpClient.GetAsync(
            $"http://fastapi:8000/status/{taskId}"
        );

        if (!response.IsSuccessStatusCode)
            return StatusCode(500, "Erro ao consultar status");

        var content = await response.Content.ReadAsStringAsync();

        return Content(content, "application/json");
    }
}