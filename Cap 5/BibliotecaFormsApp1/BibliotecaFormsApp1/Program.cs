namespace BibliotecaFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());

            Biblioteca bib = new Biblioteca();

            foreach (Livro l in bib.LivrosDoAutor("José Saramago")) 
            {
                // iterar
            }

            foreach(Livro l in bib)
            {
                // iterar
            }
        }
    }
}