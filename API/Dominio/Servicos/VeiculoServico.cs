using minimal_api.Dominio.DTOs;
using minimal_api.Dominio.Entidades;
using minimal_api.Infraestutura.DB;
using minimal_api.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace minimal_api.Dominio.Servicos;

public class VeiculoServico : IVeiculoServico
{
    private readonly DbContexto _dbContexto;
    public VeiculoServico(DbContexto dbContexto)
    {
        _dbContexto = dbContexto;
    }
    public void Deletar(Veiculo veiculo)
    {
        _dbContexto.Veiculos.Remove(veiculo);
        _dbContexto.SaveChanges();
    }
    public void Adicionar(Veiculo veiculo)
    {
        _dbContexto.Veiculos.Add(veiculo);
        _dbContexto.SaveChanges();
    }
    public void Atualizar(Veiculo veiculo)
    {
        _dbContexto.Veiculos.Update(veiculo);
        _dbContexto.SaveChanges();
    }
    public Veiculo? BuscarPorId(int id)
    {
        return _dbContexto.Veiculos.Where(v => v.Id == id).FirstOrDefault();
    }
    public List<Veiculo> Todos(int? pagina = 1, string? nome = null, string? marca = null)
    {
        var query = _dbContexto.Veiculos.AsQueryable();

        if (!string.IsNullOrEmpty(nome))
        {
            query = query.Where(v => v.Nome.ToLower().Contains(nome.ToLower()));
        }

        if (!string.IsNullOrEmpty(marca))
        {
            query = query.Where(v => v.Marca.ToLower().Contains(marca.ToLower()));
        }

        int tamanhoPagina = 10;

        if(pagina != null)
        {
        return query.Skip(((int)pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToList();
        }
        else
        {
            return query.ToList();
        }
    }
}
