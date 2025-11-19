using MinimalApi.Dominio.Interfaces;
using MinimalApi.Dominio.DTOs;
using MinimalApi.Dominio.Entidades;
using MinimalApi.Infraestrutura.Contexto;
using System.Data.Common;

namespace MinimalApi.Dominio.Servicos;

public class AdministradorServico : IAdministradorServico
{
    private readonly DBContexto _dbContexto;
    public AdministradorServico(DBContexto dbContexto)
    {
        _dbContexto = dbContexto;
    }
    public Administrador? Login(LoginDTO loginDTO)
    {
        var administrador = _dbContexto.Administradores.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
        return administrador;
    }
}