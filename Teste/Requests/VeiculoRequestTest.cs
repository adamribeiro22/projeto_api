namespace Teste.Requests;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Text;
using System.Text.Json;
using minimal_api.Dominio.DTOs;
using minimal_api.Dominio.Entidades;
using minimal_api.Dominio.ModelViews;

[TestClass]
public class VeiculoRequestTest
{
    private static string? _token;

    [ClassInitialize]
    public static async Task ClassInit(TestContext testContext)
    {
        // Obtém token de autenticação antes de todos os testes
        var loginDTO = new LoginDTO
        {
            Email = "administrador@teste.com",
            Senha = "123456"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(loginDTO),
            Encoding.UTF8,
            "application/json"
        );

        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        var response = await client.PostAsync("/administradores/login", content);

        var responseContent = await response.Content.ReadAsStringAsync();
        var administradorLogado = JsonSerializer.Deserialize<AdministradorLogado>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        _token = administradorLogado?.Token;
    }

    [TestMethod]
    public async Task TestarCriarVeiculo()
    {
        // Arrange
        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Gol",
            Marca = "Volkswagen",
            Ano = 2024
        };

        var content = new StringContent(
            JsonSerializer.Serialize(veiculoDTO),
            Encoding.UTF8,
            "application/json"
        );

        // Act
        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
        var response = await client.PostAsync("/veiculos", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var veiculo = JsonSerializer.Deserialize<Veiculo>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(veiculo);
        Assert.AreEqual("Gol", veiculo.Nome);
        Assert.AreEqual("Volkswagen", veiculo.Marca);
        Assert.AreEqual(2024, veiculo.Ano);
    }

    [TestMethod]
    public async Task TestarCriarVeiculoComDadosInvalidos()
    {
        // Arrange
        var veiculoDTO = new VeiculoDTO
        {
            Nome = "",
            Marca = "Volkswagen",
            Ano = 1900 // Ano inválido
        };

        var content = new StringContent(
            JsonSerializer.Serialize(veiculoDTO),
            Encoding.UTF8,
            "application/json"
        );

        // Act
        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
        var response = await client.PostAsync("/veiculos", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public async Task TestarListarVeiculos()
    {
        // Act
        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
        var response = await client.GetAsync("/veiculos");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var veiculos = JsonSerializer.Deserialize<List<Veiculo>>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(veiculos);
    }

    [TestMethod]
    public async Task TestarBuscarVeiculoPorId()
    {
        // Arrange - Primeiro cria um veículo
        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Onix",
            Marca = "Chevrolet",
            Ano = 2023
        };

        var content = new StringContent(
            JsonSerializer.Serialize(veiculoDTO),
            Encoding.UTF8,
            "application/json"
        );

        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
        
        var createResponse = await client.PostAsync("/veiculos", content);
        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var veiculoCriado = JsonSerializer.Deserialize<Veiculo>(
            createResponseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        // Act
        var response = await client.GetAsync($"/veiculos/{veiculoCriado?.Id}");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var veiculo = JsonSerializer.Deserialize<Veiculo>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(veiculo);
        Assert.AreEqual("Onix", veiculo.Nome);
    }

    [TestMethod]
    public async Task TestarAtualizarVeiculo()
    {
        // Arrange - Primeiro cria um veículo
        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Palio",
            Marca = "Fiat",
            Ano = 2020
        };

        var content = new StringContent(
            JsonSerializer.Serialize(veiculoDTO),
            Encoding.UTF8,
            "application/json"
        );

        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
        
        var createResponse = await client.PostAsync("/veiculos", content);
        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var veiculoCriado = JsonSerializer.Deserialize<Veiculo>(
            createResponseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        // Atualiza o veículo
        var veiculoAtualizado = new VeiculoDTO
        {
            Nome = "Palio Weekend",
            Marca = "Fiat",
            Ano = 2021
        };

        var updateContent = new StringContent(
            JsonSerializer.Serialize(veiculoAtualizado),
            Encoding.UTF8,
            "application/json"
        );

        // Act
        var response = await client.PutAsync($"/veiculos/{veiculoCriado?.Id}", updateContent);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var veiculo = JsonSerializer.Deserialize<Veiculo>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(veiculo);
        Assert.AreEqual("Palio Weekend", veiculo.Nome);
        Assert.AreEqual(2021, veiculo.Ano);
    }

    [TestMethod]
    public async Task TestarDeletarVeiculo()
    {
        // Arrange - Primeiro cria um veículo
        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Uno",
            Marca = "Fiat",
            Ano = 2019
        };

        var content = new StringContent(
            JsonSerializer.Serialize(veiculoDTO),
            Encoding.UTF8,
            "application/json"
        );

        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_token}");
        
        var createResponse = await client.PostAsync("/veiculos", content);
        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var veiculoCriado = JsonSerializer.Deserialize<Veiculo>(
            createResponseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        // Act
        var response = await client.DeleteAsync($"/veiculos/{veiculoCriado?.Id}");

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);

        // Verifica se realmente foi deletado
        var getResponse = await client.GetAsync($"/veiculos/{veiculoCriado?.Id}");
        Assert.AreEqual(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [TestMethod]
    public async Task TestarAcessoSemAutenticacao()
    {
        // Act
        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        var response = await client.GetAsync("/veiculos");

        // Assert
        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
