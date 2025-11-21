namespace Teste.Requests;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Text;
using System.Text.Json;
using minimal_api.Dominio.DTOs;
using minimal_api.Dominio.ModelViews;

[TestClass]
public class AdministradorRequestTest
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // Setup inicial da classe de teste
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        // Limpeza após todos os testes
    }

    [TestMethod]
    public async Task TestarLoginComSucesso()
    {
        // Arrange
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

        // Act
        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        var response = await client.PostAsync("/administradores/login", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var administradorLogado = JsonSerializer.Deserialize<AdministradorLogado>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(administradorLogado);
        Assert.AreEqual("administrador@teste.com", administradorLogado.Email);
        Assert.IsNotNull(administradorLogado.Token);
        Assert.IsTrue(administradorLogado.Token.Length > 0);
    }

    [TestMethod]
    public async Task TestarLoginComCredenciaisInvalidas()
    {
        // Arrange
        var loginDTO = new LoginDTO
        {
            Email = "invalido@teste.com",
            Senha = "senhaerrada"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(loginDTO),
            Encoding.UTF8,
            "application/json"
        );

        // Act
        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();
        var response = await client.PostAsync("/administradores/login", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task TestarCriarAdministrador()
    {
        // Arrange
        var administradorDTO = new AdministradorDTO
        {
            Email = "novoadmin@teste.com",
            Senha = "123456",
            Perfil = minimal_api.Dominio.Enums.Perfil.Adm
        };

        var content = new StringContent(
            JsonSerializer.Serialize(administradorDTO),
            Encoding.UTF8,
            "application/json"
        );

        // Primeiro faz login para obter token
        var loginDTO = new LoginDTO
        {
            Email = "administrador@teste.com",
            Senha = "123456"
        };

        var loginContent = new StringContent(
            JsonSerializer.Serialize(loginDTO),
            Encoding.UTF8,
            "application/json"
        );

        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();

        var loginResponse = await client.PostAsync("/administradores/login", loginContent);
        var loginResponseContent = await loginResponse.Content.ReadAsStringAsync();
        var administradorLogado = JsonSerializer.Deserialize<AdministradorLogado>(
            loginResponseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        // Act
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {administradorLogado?.Token}");
        var response = await client.PostAsync("/administradores", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var administradorCriado = JsonSerializer.Deserialize<AdministradorModelView>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(administradorCriado);
        Assert.AreEqual("novoadmin@teste.com", administradorCriado.Email);
    }

    [TestMethod]
    public async Task TestarListarAdministradores()
    {
        // Arrange
        var loginDTO = new LoginDTO
        {
            Email = "administrador@teste.com",
            Senha = "123456"
        };

        var loginContent = new StringContent(
            JsonSerializer.Serialize(loginDTO),
            Encoding.UTF8,
            "application/json"
        );

        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();

        var loginResponse = await client.PostAsync("/administradores/login", loginContent);
        var loginResponseContent = await loginResponse.Content.ReadAsStringAsync();
        var administradorLogado = JsonSerializer.Deserialize<AdministradorLogado>(
            loginResponseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        // Act
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {administradorLogado?.Token}");
        var response = await client.GetAsync("/administradores");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var administradores = JsonSerializer.Deserialize<List<AdministradorModelView>>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(administradores);
        Assert.IsTrue(administradores.Count > 0);
    }

    [TestMethod]
    public async Task TestarBuscarAdministradorPorId()
    {
        // Arrange
        var loginDTO = new LoginDTO
        {
            Email = "administrador@teste.com",
            Senha = "123456"
        };

        var loginContent = new StringContent(
            JsonSerializer.Serialize(loginDTO),
            Encoding.UTF8,
            "application/json"
        );

        var application = new WebApplicationFactory<Program>();
        var client = application.CreateClient();

        var loginResponse = await client.PostAsync("/administradores/login", loginContent);
        var loginResponseContent = await loginResponse.Content.ReadAsStringAsync();
        var administradorLogado = JsonSerializer.Deserialize<AdministradorLogado>(
            loginResponseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        // Act
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {administradorLogado?.Token}");
        var response = await client.GetAsync("/administradores/1");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var administrador = JsonSerializer.Deserialize<AdministradorModelView>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        Assert.IsNotNull(administrador);
        Assert.AreEqual(1, administrador.Id);
    }
}
