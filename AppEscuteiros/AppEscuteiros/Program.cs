using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEscuteiros
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                var menu = new MenuPrincipal();
                menu.Executar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro fatal no sistema: {ex.Message}");
                Console.WriteLine($"Detalhes: {ex.StackTrace}");
                Console.WriteLine("\nPressione qualquer tecla para sair...");
                Console.ReadKey();
            }

            Console.WriteLine("\nObrigado por usar o Sistema de Gestão de Escuteiros!");
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}

