using Microsoft.EntityFrameworkCore;
using minimal_api.Dominio.DTOs;
using minimal_api.Infraestutura.DB;
using minimal_api.Dominio.Interfaces;
using minimal_api.Dominio.Servicos;
using Microsoft.AspNetCore.Mvc;
using minimal_api.Dominio.ModelViews;
using minimal_api.Dominio.Entidades;
using minimal_api.Dominio.Enums;

#region Builder
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IAdministradorServico, AdministradorServico>();
builder.Services.AddScoped<IVeiculoServico, VeiculoServico>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DbContexto>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("mysql"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("mysql"))
    );
});

var app = builder.Build();
#endregion

#region Home
app.MapGet("/", () => Results.Json(new Home())).WithTags("Home");
#endregion

#region Administradores
app.MapPost("/administradores/login", ([FromBody] LoginDTO loginDTO, IAdministradorServico administradorServico) =>
{
    if (administradorServico.Login(loginDTO) != null)
    {
        return Results.Ok("Login feito com sucesso!");
    }
    else
    {
        return Results.Unauthorized();
    }
}).WithTags("Administradores");

app.MapGet("/administradores", ([FromQuery]int? pagina, IAdministradorServico administradorServico) =>
{
    var adms = new List<AdministradorModelView>();
    var administradores = administradorServico.Todos(pagina);
    foreach(var adm in administradores)
    {
        adms.Add(new AdministradorModelView
        {
            Id = adm.Id,
            Email = adm.Email,
            Perfil = adm.Perfil
        });
    }
    return Results.Ok(adms);
}).WithTags("Administradores");

app.MapGet("/administradores/{id}", ([FromRoute]int id, IAdministradorServico administradorServico) =>
{
    var administrador = administradorServico.BuscarPorId(id);
    
    if(administrador == null) 
    {
        return Results.NotFound();
    }
    else 
    {
        return Results.Ok(new AdministradorModelView
        {
            Id = administrador.Id,
            Email = administrador.Email,
            Perfil = administrador.Perfil
        });
    }
}).WithTags("Administradores");


app.MapPost("/administradores", ([FromBody] AdministradorDTO administradorDTO, IAdministradorServico administradorServico) =>
{
    var erros = new ErrosValidacao
    {
        Erros = new List<string>()
    };

    if(string.IsNullOrEmpty(administradorDTO.Email))
    {
        erros.Erros.Add("O campo 'Email' é obrigatório.");
    }
    if(string.IsNullOrEmpty(administradorDTO.Senha))
    {
        erros.Erros.Add("O campo 'Senha' é obrigatório.");
    }
    if(administradorDTO.Perfil == null)
    {
        erros.Erros.Add("O campo 'Perfil' é obrigatório.");
    }

    if(erros.Erros.Count > 0)
    {
        return Results.BadRequest(erros);
    }

    var administrador = new Administrador
    {
        Email = administradorDTO.Email,
        Senha = administradorDTO.Senha,
        Perfil = administradorDTO.Perfil.ToString() ?? Perfil.Editor.ToString()
    };
    administradorServico.Adicionar(administrador);

    return Results.Created("/administradores", new AdministradorModelView
        {
            Id = administrador.Id,
            Email = administrador.Email,
            Perfil = administrador.Perfil
        });
    
}).WithTags("Administradores");
#endregion

#region Veículos

ErrosValidacao errosDTO(VeiculoDTO veiculoDTO)
{
    var erros = new ErrosValidacao
    {
        Erros = new List<string>()
    };

    if(string.IsNullOrEmpty(veiculoDTO.Nome))
    {
        erros.Erros.Add("O campo 'Nome' é obrigatório.");
    }
    if(string.IsNullOrEmpty(veiculoDTO.Marca))
    {
        erros.Erros.Add("O campo 'Marca' é obrigatório.");
    }
    if(veiculoDTO.Ano <= 1950 || veiculoDTO.Ano > DateTime.Now.Year + 1)
    {
        erros.Erros.Add("O campo 'Ano' deve ser um ano válido.");
    }

    return erros;
}

app.MapPost("/veiculos", ([FromBody] VeiculoDTO veiculoDTO, IVeiculoServico veiculoServico) =>
{
    var erros = errosDTO(veiculoDTO);
    if(erros.Erros.Count > 0)
    {
        return Results.BadRequest(erros);
    }

    var veiculo = new Veiculo
    {
        Nome = veiculoDTO.Nome,
        Marca = veiculoDTO.Marca,
        Ano = veiculoDTO.Ano
    };
    veiculoServico.Adicionar(veiculo);

    return Results.Created("/veiculos", veiculo);
}).WithTags("Veículos");

app.MapGet("/veiculos", ([FromQuery]int? pagina, IVeiculoServico veiculoServico) =>
{
    var veiculos = veiculoServico.Todos(pagina);
    return Results.Ok(veiculos);
}).WithTags("Veículos");

app.MapGet("/veiculos/{id}", ([FromRoute]int id, IVeiculoServico veiculoServico) =>
{
    var veiculo = veiculoServico.BuscarPorId(id);
    
    if(veiculo == null) 
    {
        return Results.NotFound();
    }
    else 
    {
        return Results.Ok(veiculo);
    }
}).WithTags("Veículos");

app.MapPut("/veiculos/{id}", ([FromRoute]int id, VeiculoDTO veiculoDTO, IVeiculoServico veiculoServico) =>
{
    var erros = errosDTO(veiculoDTO);
    if(erros.Erros.Count > 0)
    {
        return Results.BadRequest(erros);
    }

    var veiculo = veiculoServico.BuscarPorId(id);
    
    if(veiculo == null) 
    {
        return Results.NotFound();
    }
    else 
    {
        veiculo.Nome = veiculoDTO.Nome;
        veiculo.Marca = veiculoDTO.Marca;
        veiculo.Ano = veiculoDTO.Ano;

        veiculoServico.Atualizar(veiculo);

        return Results.Ok(veiculo);
    }
}).WithTags("Veículos");

app.MapDelete("/veiculos/{id}", ([FromRoute]int id, IVeiculoServico veiculoServico) =>
{
    var veiculo = veiculoServico.BuscarPorId(id);
    
    if(veiculo == null) 
    {
        return Results.NotFound();
    }
    else 
    {
        veiculoServico.Deletar(veiculo);

        return Results.NoContent();
    }
}).WithTags("Veículos");
#endregion

#region App
app.UseSwagger();
app.UseSwaggerUI();

app.Run();
#endregion