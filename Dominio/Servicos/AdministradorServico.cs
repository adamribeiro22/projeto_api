using minimal_api.Dominio.DTOs;
using minimal_api.Dominio.Entidades;
using minimal_api.Infraestutura.DB;
using minimal_api.Dominio.Interfaces;
using minimal_api.Dominio.Enums;
using Microsoft.EntityFrameworkCore;

namespace minimal_api.Dominio.Servicos;

public class AdministradorServico : IAdministradorServico
{
    private readonly DbContexto _dbContexto;
    public AdministradorServico(DbContexto dbContexto)
    {
        _dbContexto = dbContexto;
    }

    public Administrador? Adicionar(Administrador administrador)
    {
        _dbContexto.Administradores.Add(administrador);
        _dbContexto.SaveChanges();

        return administrador;
    }

    public Administrador? Login(LoginDTO loginDTO)
    {
        var administrador = _dbContexto.Administradores.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
        return administrador;
    }

    public List<Administrador> Todos(int? pagina)
    {
        var query = _dbContexto.Administradores.AsQueryable();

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

    public Administrador? BuscarPorId(int id)
    {
        return _dbContexto.Administradores.Where(a => a.Id == id).FirstOrDefault();
    }
}
