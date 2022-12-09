using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SaciGov.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }
        
        //O método estático CreateWebHostBuilder configura e cria o Host, retornando uma referência ao Host.
        /*Configura o Kestrel como o servidor da web.
        Define a raiz do conteúdo como Directory.GetCurrentDirectory.
        Carrega configuração opcional a partir de:
        - Appsettings.json.
        - Appsettings.{Environment}.json.
        - User Secrets quando o aplicativo é executado no ambiente de desenvolvimento.
        - Variáveis ​​ambientais
        - Argumentos da linha de comando.
        Ativa o log
        Integra a execução do Kestrel com o IIS*/

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}