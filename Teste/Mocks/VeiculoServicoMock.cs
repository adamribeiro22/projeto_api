namespace Teste.Mocks;

using minimal_api.Dominio.Entidades;
using minimal_api.Dominio.Interfaces;

public class VeiculoServicoMock : IVeiculoServico
{
    private static List<Veiculo> veiculos = new List<Veiculo>()
    {
        new Veiculo
        {
            Id = 1,
            Nome = "Corolla",
            Marca = "Toyota",
            Ano = 2024
        },
        new Veiculo
        {
            Id = 2,
            Nome = "Civic",
            Marca = "Honda",
            Ano = 2023
        },
        new Veiculo
        {
            Id = 3,
            Nome = "HB20",
            Marca = "Hyundai",
            Ano = 2022
        }
    };

    public void Adicionar(Veiculo veiculo)
    {
        veiculo.Id = veiculos.Count + 1;
        veiculos.Add(veiculo);
    }

    public void Atualizar(Veiculo veiculo)
    {
        var veiculoExistente = veiculos.Find(v => v.Id == veiculo.Id);
        if (veiculoExistente != null)
        {
            veiculoExistente.Nome = veiculo.Nome;
            veiculoExistente.Marca = veiculo.Marca;
            veiculoExistente.Ano = veiculo.Ano;
        }
    }

    public Veiculo? BuscarPorId(int id)
    {
        return veiculos.Find(v => v.Id == id);
    }

    public void Deletar(Veiculo veiculo)
    {
        veiculos.Remove(veiculo);
    }

    public List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null)
    {
        var query = veiculos.AsQueryable();

        if (!string.IsNullOrEmpty(nome))
        {
            query = query.Where(v => v.Nome.ToLower().Contains(nome.ToLower()));
        }

        if (!string.IsNullOrEmpty(marca))
        {
            query = query.Where(v => v.Marca.ToLower().Contains(marca.ToLower()));
        }

        return query.ToList();
    }
}
