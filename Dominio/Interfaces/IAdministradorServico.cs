using minimal_api.Dominio.DTOs;
using minimal_api.Dominio.Entidades;

namespace minimal_api.Dominio.Interfaces;

public interface IAdministradorServico
{
    Administrador? Login(LoginDTO loginDTO);
    Administrador? Adicionar(Administrador administrador);
    List<Administrador> Todos(int? pagina);
    Administrador? BuscarPorId(int id);
}