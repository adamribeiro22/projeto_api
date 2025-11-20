namespace Teste.Domain.Servicos;
using minimal_api.Dominio.Entidades;
using minimal_api.Dominio.Servicos;
using minimal_api.Infraestutura.DB;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;

[TestClass]
[DoNotParallelize]
public class VeiculoServicoTeste
{
    private DbContexto CriarContextoDeTeste()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables();

        var configuration = builder.Build();
        var contexto = new DbContexto(configuration);
        
        // Garante que o banco existe e limpa os dados
        contexto.Database.EnsureCreated();
        contexto.Veiculos.RemoveRange(contexto.Veiculos);
        contexto.Administradores.RemoveRange(contexto.Administradores.Where(a => a.Id != 1));
        contexto.SaveChanges();
        
        return contexto;
    }

    [TestMethod]
    public void TestarSalvarVeiculo()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();

        var veiculo = new Veiculo
        {
            Nome = "Corolla",
            Marca = "Toyota",
            Ano = 2024
        };

        var veiculoServico = new VeiculoServico(contexto);

        // Act
        veiculoServico.Adicionar(veiculo);

        // Assert
        Assert.AreEqual(1, contexto.Veiculos.Count());
        var veiculoSalvo = contexto.Veiculos.First();
        Assert.AreEqual("Corolla", veiculoSalvo.Nome);
        Assert.AreEqual("Toyota", veiculoSalvo.Marca);
        Assert.AreEqual(2024, veiculoSalvo.Ano);
    }

    [TestMethod]
    public void TestarBuscarPorId()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();
var veiculo = new Veiculo
        {
            Nome = "Civic",
            Marca = "Honda",
            Ano = 2023
        };

        var veiculoServico = new VeiculoServico(contexto);
        veiculoServico.Adicionar(veiculo);

        // Act
        var veiculoEncontrado = veiculoServico.BuscarPorId(veiculo.Id);

        // Assert
        Assert.IsNotNull(veiculoEncontrado);
        Assert.AreEqual("Civic", veiculoEncontrado.Nome);
        Assert.AreEqual("Honda", veiculoEncontrado.Marca);
        Assert.AreEqual(2023, veiculoEncontrado.Ano);
    }

    [TestMethod]
    public void TestarAtualizarVeiculo()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();
var veiculo = new Veiculo
        {
            Nome = "Gol",
            Marca = "Volkswagen",
            Ano = 2020
        };

        var veiculoServico = new VeiculoServico(contexto);
        veiculoServico.Adicionar(veiculo);

        // Act
        veiculo.Nome = "Gol G7";
        veiculo.Ano = 2021;
        veiculoServico.Atualizar(veiculo);

        // Assert
        var veiculoAtualizado = veiculoServico.BuscarPorId(veiculo.Id);
        Assert.IsNotNull(veiculoAtualizado);
        Assert.AreEqual("Gol G7", veiculoAtualizado.Nome);
        Assert.AreEqual("Volkswagen", veiculoAtualizado.Marca);
        Assert.AreEqual(2021, veiculoAtualizado.Ano);
    }

    [TestMethod]
    public void TestarDeletarVeiculo()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();
var veiculo = new Veiculo
        {
            Nome = "Onix",
            Marca = "Chevrolet",
            Ano = 2022
        };

        var veiculoServico = new VeiculoServico(contexto);
        veiculoServico.Adicionar(veiculo);
        var idVeiculo = veiculo.Id;

        // Act
        veiculoServico.Deletar(veiculo);

        // Assert
        Assert.AreEqual(0, contexto.Veiculos.Count());
        var veiculoDeletado = veiculoServico.BuscarPorId(idVeiculo);
        Assert.IsNull(veiculoDeletado);
    }

    [TestMethod]
    public void TestarListarTodos()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();
var veiculoServico = new VeiculoServico(contexto);
        
        veiculoServico.Adicionar(new Veiculo { Nome = "Corolla", Marca = "Toyota", Ano = 2024 });
        veiculoServico.Adicionar(new Veiculo { Nome = "Civic", Marca = "Honda", Ano = 2023 });
        veiculoServico.Adicionar(new Veiculo { Nome = "HB20", Marca = "Hyundai", Ano = 2022 });

        // Act
        var veiculos = veiculoServico.Todos();

        // Assert
        Assert.AreEqual(3, veiculos.Count);
    }

    [TestMethod]
    public void TestarListarComFiltroNome()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();
var veiculoServico = new VeiculoServico(contexto);
        
        veiculoServico.Adicionar(new Veiculo { Nome = "Corolla", Marca = "Toyota", Ano = 2024 });
        veiculoServico.Adicionar(new Veiculo { Nome = "Civic", Marca = "Honda", Ano = 2023 });
        veiculoServico.Adicionar(new Veiculo { Nome = "Corolla Cross", Marca = "Toyota", Ano = 2024 });

        // Act
        var veiculos = veiculoServico.Todos(nome: "Corolla");

        // Assert
        Assert.AreEqual(2, veiculos.Count);
        Assert.IsTrue(veiculos.All(v => v.Nome.Contains("Corolla")));
    }

    [TestMethod]
    public void TestarListarComFiltroMarca()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();
var veiculoServico = new VeiculoServico(contexto);
        
        veiculoServico.Adicionar(new Veiculo { Nome = "Corolla", Marca = "Toyota", Ano = 2024 });
        veiculoServico.Adicionar(new Veiculo { Nome = "Civic", Marca = "Honda", Ano = 2023 });
        veiculoServico.Adicionar(new Veiculo { Nome = "Hilux", Marca = "Toyota", Ano = 2024 });

        // Act
        var veiculos = veiculoServico.Todos(marca: "Toyota");

        // Assert
        Assert.AreEqual(2, veiculos.Count);
        Assert.IsTrue(veiculos.All(v => v.Marca == "Toyota"));
    }

    [TestMethod]
    public void TestarPaginacao()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();
var veiculoServico = new VeiculoServico(contexto);
        
        // Adicionar 15 veículos
        for (int i = 1; i <= 15; i++)
        {
            veiculoServico.Adicionar(new Veiculo 
            { 
                Nome = $"Veiculo {i}", 
                Marca = "Marca", 
                Ano = 2024 
            });
        }

        // Act
        var primeiraPageina = veiculoServico.Todos(pagina: 1);
        var segundaPagina = veiculoServico.Todos(pagina: 2);

        // Assert
        Assert.AreEqual(10, primeiraPageina.Count); // Tamanho da página é 10
        Assert.AreEqual(5, segundaPagina.Count);   // Restam 5 na segunda página
    }
}
