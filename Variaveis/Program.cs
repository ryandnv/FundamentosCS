using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Variaveis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Numericas integrais
            /*integral assinado - suporta numeros negativos
            sbyte num1 = 10; // 8 bites -128 a 127
            short num2 = 20; // 16 bites -32768 a 32767
            int num3 = 30; // 32 bites -2.147.483.648 a 2.147.483.647
            long num4 = 40; // 64 bites -9.223.372.036.854.775.808 a 9.223.372.036.854.775.807

            //integral sem sinal - suporta apenas numeros positivos
            byte num5 = 10; // 8 bites 0 a 255
            ushort num6 = 20; // 16 bites 0 a 65535
            uint num7 = 30; // 32 bites 0 a 4.294.967.295
            ulong num8 = 40L; // 64 bites 0 a 18.446.744.073.709.551.615

           // sbyte number = 100; //posso usar e declarar direto 

            sbyte example;
            example = 120; //posso criar a variavel e depois declarar valor para ela e alterar seu valor a qualquer momento dentro do codigo

            example = 119; //ele vai sempre puxar a ultima declaracao

            example = num1; //para receber o valor de outra variavel, ela precisa ser do mesmo tamanho em bytes de outra variavel
            */
            #endregion
            float real1 = 100.74f; // 32 bits, -3.402823e38 .. a 3.402823e38 e precisa da letra F ao seu ladoe usamos o . para separar as classes/virgulas de numeros
            double real2 = 1944.10; //64 bits, -1.79769313486232e308 .. a 1.79769313486232e308
            decimal real3 = 10.000m; //128 bits, -79228162514264337593543950335 .. a 79228162514264337593543950335, precisa do sulfixo M para funcionar

            double example;
            example = 120; //posso criar a variavel e depois declarar valor para ela e alterar seu valor a qualquer momento dentro do codigo

            example = 119; //ele vai sempre puxar a ultima declaracao

            example = real2; //para receber o valor de outra variavel, ela precisa ser do mesmo tamanho em bytes de outra variavel

            Console.WriteLine(example);
            Console.ReadKey();//aqui criamos uma tecla para fechar o programa
            
        }
    }
}
