using Microsoft.EntityFrameworkCore;
using ProjetoEF.Models;

namespace ProjetoEF.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Estudante> Estudantes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<ItemEstoque> Estoques { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var connectionString = "server=localhost;database=escola;user=root;password=SENHA_PROFESSOR";
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }
}