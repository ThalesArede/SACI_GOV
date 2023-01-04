/* Configurar o pipeline de requisições que lida com todas as requisições feitas ao aplicativo; Configurar os serviços para injeção de dependência; */
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using SaciGov.Application;
using SaciGov.Application.Contratos;
using SaciGov.Persistence;
using SaciGov.Persistence.Contextos;
using SaciGov.Persistence.Contratos;
using AutoMapper;

namespace SaciGov.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration; // Configuration é uma injeção dentro do Program.cs
        }                                  // Ou seja, o configuration está acessando o appsettings.json

        public IConfiguration Configuration { get; }

        /* This method gets called by the runtime. Use this method to add services to the container. */
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<SaciGovContext>( // Estamos passando pelo services o DataContext
                context => context.UseSqlite(Configuration.GetConnectionString("Default")) // String de conexão do SQLite 
            );

            services.AddControllers()
                    .AddNewtonsoftJson(x => x.SerializerSettings.ReferenceLoopHandling = 
                        Newtonsoft.Json.ReferenceLoopHandling.Ignore
                    ); // Ignorar os loopings apontados no Swagger

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies()); // Injeta no services a capacidade de trabalhar com o automapper

            services.AddScoped<IEventoService, EventoService>();
            services.AddScoped<IGeralPersist, GeralPersist>();
            services.AddScoped<IEventoPersist, EventoPersist>();

            services.AddCors(); // Erro blocked by CORS policy: No 'Access-Control-Allow-Origin' header is present on the requested resource
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "SaciGov.API", Version = "v1" });
            });
        }

        /* This method gets called by the runtime. Use this method to configure the HTTP request pipeline. */
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SaciGov.API v1"));
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseCors(x => x.AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowAnyOrigin());

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}