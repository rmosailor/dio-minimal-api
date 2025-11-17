using Microsoft.EntityFrameworkCore;
using MinimalAPI.Dominio.Entidades;

namespace MinimalAPI.Infraestrutura.Db;

public class DbContexto : DbContext
{
    public DbSet<Administrador> Administradores { get; set; } = default!;
    // protected override void onConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     // optionsBuilder
    //     //     .UseMySql("string de conexao", 
    //     //         ServerVersion
    //     //         .AutoDetect("string de conexao"));
    // }
}
