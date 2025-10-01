// See https://aka.ms/new-console-template for more information
using System.Net.Http.Json;

Console.WriteLine("===== Consulta CEP (Correios - ViaCEP) ====\n");
Console.WriteLine("Digite apenas os números do CEP:");
string cep = Console.ReadLine()?.Trim();

if (string.IsNullOrEmpty(cep)) 
{
    Console.WriteLine("CEP Inválido.");
    return;
}

using var HttpClient = new HttpClient 
{
    BaseAddress = new Uri("https://viacep.com.br/ws/")
};

try
{
    var response = await HttpClient.GetAsync($"{cep}/json/");
    response.EnsureSuccessStatusCode();

    var endereco = await response.Content.ReadFromJsonAsync<ApiCorreiosConsumer.Models.Endereco>();

    if(endereco != null && string.IsNullOrEmpty(endereco.Logradouro) == false)
    {
        Console.WriteLine("\n ==== Endereço encontrado ====");
        Console.WriteLine($"\nCEP: {endereco.Cep}");
        Console.WriteLine($"Logradouro: {endereco.Logradouro}");
        Console.WriteLine($"Complemento: {endereco.Complemento}");
        Console.WriteLine($"Bairro: {endereco.Bairro}");
        Console.WriteLine($"UF: {endereco.Uf}");
        Console.WriteLine($"IBGE: {endereco.Ibge}");
        Console.WriteLine($"GIA: {endereco.Gia}");
        Console.WriteLine($"DDD: {endereco.Ddd}");
        Console.WriteLine($"SIAFI: {endereco.Siafi}");
    }
    else
    {
        Console.WriteLine("\nNenhum endereço encontrado para este CEP.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"\nErro ao consultar o CEP: {ex.Message}");
}

Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();
