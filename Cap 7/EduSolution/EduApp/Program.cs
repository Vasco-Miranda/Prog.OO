using EduLib;
using Microsoft.Extensions.Configuration;
using System.Numerics;

namespace EduApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // 1. Ler a configuração (appsettings.json, na pasta do executável) 
                IConfigurationRoot configuracao = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();

                string connectionString = configuracao.GetConnectionString("Edu")
                    ?? throw new InvalidOperationException("Falta a connection string \"Edu\" no appsettings.json."); 

                // 2. Criar os objetos da aplicação e ligá-los entre si 
                GestorUCs gestor = new GestorUCs(connectionString);

                Application.Run(new FormUCs(gestor));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao iniciar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}