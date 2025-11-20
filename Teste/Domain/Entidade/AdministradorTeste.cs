namespace Teste.Domain.Entidades;
using minimal_api.Dominio.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class AdministradorTeste
{
    [TestMethod]
    public void TestMethod1()
    {
        var administrador = new Administrador();

        administrador.Id = 1;
        administrador.Email = "teste@teste.com";
        administrador.Senha = "123456";
        administrador.Perfil = "Adm";

        Assert.AreEqual(1, administrador.Id);
        Assert.AreEqual("teste@teste.com", administrador.Email);
        Assert.AreEqual("123456", administrador.Senha);
        Assert.AreEqual("Adm", administrador.Perfil);
    }
}