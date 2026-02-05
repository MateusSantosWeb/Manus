using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WishListAPI.Models;

namespace WishListAPI.Data;

// Mudamos de DbContext para IdentityDbContext<User>
public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // O DbSet de Users já existe dentro do IdentityDbContext, não precisa declarar!
    public DbSet<Wish> Wishes { get; set; }
    public DbSet<WishProgress> WishProgresses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // MUITO IMPORTANTE: Manter o base.OnModelCreating para o Identity configurar as tabelas dele
        base.OnModelCreating(modelBuilder);

        // Configuração dos Desejos
        modelBuilder.Entity<User>()
            .HasMany(u => u.Wishes)
            .WithOne(w => w.User)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Configuração do Progresso
        modelBuilder.Entity<Wish>()
            .HasOne(w => w.Progress)
            .WithOne(p => p.Wish)
            .HasForeignKey<WishProgress>(w => w.WishId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // O Identity já cuida do Índice Único do Email automaticamente!
    }
}