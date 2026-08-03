using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntradaSaida
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Ryan"); // basicamente um console.log, mas que quebra a linha

            // Console.Write("Ryan"); // basicamente um console.log, mas que quebra não a linha

            // Console.Read(); //armazena uma variavel em uma tecla e espera o enter para prosseguir

            //int codigo = Console.Read(); //exemplo de armazenagem de informacão

            //Console.WriteLine(codigo);

            string texto = Console.ReadLine();
            Console.WriteLine(texto);

            

            Console.ReadKey(); //armazena uma variavel em uma tecla
        }
    }
}
