namespace Teste.Domain.Entidade;
using minimal_api.Dominio.Entidades;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class VeiculoTeste
{
    [TestMethod]
    public void TestarGetSet()
    {
        var veiculo = new Veiculo();

        veiculo.Id = 1;
        veiculo.Marca = "Toyota";
        veiculo.Nome = "Corolla";
        veiculo.Ano = 2020;

        Assert.AreEqual(1, veiculo.Id);
        Assert.AreEqual("Toyota", veiculo.Marca);
        Assert.AreEqual("Corolla", veiculo.Nome);
        Assert.AreEqual(2020, veiculo.Ano);
    }
}