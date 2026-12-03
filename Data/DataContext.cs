using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UsuarioApi.models;
using UsuarioApi.models.Enuns;

namespace UsuarioApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            
        }
        public DbSet<Usuario> TB_USUARIO { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().ToTable("TB_USUARIO");

            modelBuilder.Entity<Usuario>().HasData(

                            new Usuario() { id = 1, idTipoUsuario = TipoUsuarioEnum.Cliente, telefone = 987654321, 
                            nome = "Mariana Silva", email = "mariana.silva@email.com", senha = "SenhaForte@123"}

            );
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<string>().HaveColumnType("varchar").HaveMaxLength(200);
        }
        
    }
}