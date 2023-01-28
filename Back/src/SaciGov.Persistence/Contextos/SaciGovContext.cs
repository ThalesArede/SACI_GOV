using SaciGov.Domain;
using SaciGov.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace SaciGov.Persistence.Contextos // Contexto para criação da tabela de eventos dentro do SQLite
{
    public class SaciGovContext : IdentityDbContext<User, Role, int, IdentityUserClaim<int>, 
                                                    UserRole, IdentityUserLogin<int>, 
                                                    IdentityRoleClaim<int>, IdentityUserToken<int>>
    {
        public SaciGovContext(DbContextOptions<SaciGovContext> options) 
                : base(options) { }// Criação de tabelas
            
        public DbSet<Evento> Eventos { get; set; } // Nome trocaremos para Laudos
        public DbSet<Lote> Lotes { get; set; }  // Lote será os dados sobre o imóvel e etc
        public DbSet<Palestrante> Palestrantes { get; set; } // Dados do avaliador
        public DbSet<PalestranteEvento> PalestrantesEventos { get; set; } // Data marcada para que a avaliação seja imputada
        public DbSet<RedeSocial> RedesSociais { get; set; } // Rede Social não será obrigatório

        // Tabela <PalestranteEvento> quando for criado no banco de dados será a junção de eventos + palestrantes
        // O plestrante evento hasKey
        // PE = Palestrante Evento
        protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserRole>(userRole => 
                {
                    userRole.HasKey(ur => new { ur.UserId, ur.RoleId });

                    userRole.HasOne(ur => ur.Role)
                            .WithMany(r => r.UserRoles)
                            .HasForeignKey(ur => ur.RoleId)
                            .IsRequired();

                    userRole.HasOne(ur => ur.User)
                            .WithMany(r => r.UserRoles)
                            .HasForeignKey(ur => ur.UserId)
                            .IsRequired();
                }
            );

            modelBuilder.Entity<PalestranteEvento>() 
                .HasKey(PE => new { PE.EventoId, PE.PalestranteId });

            modelBuilder.Entity<Evento>()
                .HasMany(e => e.RedesSociais)
                .WithOne(rs => rs.Evento)
                .OnDelete(DeleteBehavior.Cascade); // Deletou o evento, quero que delete rede social

            // rs - Rede Social ; e - Evento 

            modelBuilder.Entity<Palestrante>() // Quando deletar o pelestrante
                .HasMany(e => e.RedesSociais) // Deleta a rede social do banco também
                .WithOne(rs => rs.Palestrante) 
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}