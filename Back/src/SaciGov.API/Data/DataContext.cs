using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SaciGov.API.Models;

namespace SaciGov.API.Data // Contexto para criação da tabela de eventos dentro do SQLite
{
    public class DataContext : DbContext // Herdado o DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
        public DbSet<Evento> Eventos { get; set; } // Nome da Tabela é Eventos
    }
}