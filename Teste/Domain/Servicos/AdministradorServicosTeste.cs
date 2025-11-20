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
public class AdministradorServicosTeste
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
    public void TestarSalvarAdministrador()
    {
        // Arrange
        var contexto = CriarContextoDeTeste();

        var administrador = new Administrador
        {
            Email = "teste@teste.com",
            Senha = "123456",
            Perfil = "Adm"
        };

        var administradorServico = new AdministradorServico(contexto);

        // Act
        administradorServico.Adicionar(administrador);

        // Assert
        Assert.AreEqual(2, contexto.Administradores.Count());
        var admSalvo = contexto.Administradores.First();
        Assert.AreEqual("administrador@teste.com", admSalvo.Email);
        Assert.AreEqual("123456", admSalvo.Senha);
        Assert.AreEqual("Adm", admSalvo.Perfil);
    }
}

