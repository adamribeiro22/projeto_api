using minimal_api.Dominio.DTOs;
using minimal_api.Dominio.Entidades;
using minimal_api.Infraestutura.DB;
using minimal_api.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace minimal_api.Dominio.Servicos;

public class AdministradorServico : IAdministradorServico
{
    private readonly DbContexto _dbContexto;
    public AdministradorServico(DbContexto dbContexto)
    {
        _dbContexto = dbContexto;
    }
    public Administrador? Login(LoginDTO loginDTO)
    {
        var administrador = _dbContexto.Administradores.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
        return administrador;
    }
}
