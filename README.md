📦 ApiCorreiosConsumer - Correios API Consumer

Este microserviço facilita a integração com os serviços dos Correios, permitindo rastreamento de objetos, cálculo de frete e consulta de CEPs de forma simples e programática.

🧰 Tecnologias Utilizadas

.NET 9

SOAP / REST API dos Correios

RESTful API para integração interna

Autenticação via token (opcional, conforme necessidade do projeto)

📌 Funcionalidades

Consulta de rastreamento de objetos

Cálculo de frete entre CEPs

Consulta de CEP (logradouro, bairro, cidade, UF)

Tratamento de erros e exceções retornadas pela API dos Correios

Possibilidade de integração com outras aplicações .NET

🚀 Execução

Para rodar o projeto localmente:

dotnet run --project ApiCorreiosConsumer


Certifique-se de que você possui .NET 9 instalado e dependências restauradas.

🔐 Autorização

Dependendo da configuração, este serviço pode exigir:

Token JWT ou credenciais de API para consumir endpoints específicos

Configuração de endpoints e parâmetros de requisição

⚡ Exemplos de Uso
using ApiCorreiosConsumer;

var correios = new CorreiosClient();

// Rastreamento de objeto
var rastreio = await correios.RastrearObjetoAsync("SEU_CODIGO_DE_RASTREAMENTO");
Console.WriteLine(rastreio.Status);

// Cálculo de frete
var frete = await correios.CalculaFreteAsync(
    cepOrigem: "01001-000",
    cepDestino: "02002-000",
    pesoKg: 1.0m,
    tipoServico: "SEDEX"
);
Console.WriteLine($"Valor: {frete.Valor}, Prazo: {frete.PrazoDias} dias");

// Consulta de CEP
var endereco = await correios.ConsultaCepAsync("01001-000");
Console.WriteLine($"{endereco.Logradouro}, {endereco.Bairro}, {endereco.Cidade} - {endereco.UF}");

📦 Contribuição

Contribuições são bem-vindas!

Faça um fork do repositório

Crie uma branch para sua feature: feature/nova-funcionalidade

Faça commit das alterações

Abra um pull request
