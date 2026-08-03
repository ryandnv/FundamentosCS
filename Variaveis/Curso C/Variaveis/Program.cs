using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Variaveis
{
    internal class Program
    {
        enum Notas {
            Minimo = 1, 
            Media = 5,
            Maxima = 10
        }

        public struct Pessoa
        {
            public string nome;
            public int idade;
            public double altura;
        }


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

            #region Números Reais
            /*float real1 = 100.74f; // 32 bits, -3.402823e38 .. a 3.402823e38 e precisa da letra F ao seu ladoe usamos o . para separar as classes/virgulas de numeros
            double real2 = 1944.10; //64 bits, -1.79769313486232e308 .. a 1.79769313486232e308
            decimal real3 = 10.000m; //128 bits, -79228162514264337593543950335 .. a 79228162514264337593543950335, precisa do sulfixo M para funcionar

            double example;
            example = 120; //posso criar a variavel e depois declarar valor para ela e alterar seu valor a qualquer momento dentro do codigo

            example = 119; //ele vai sempre puxar a ultima declaracao

            example = real2; //para receber o valor de outra variavel, ela precisa ser do mesmo tamanho em bytes de outra variavel*/

            #endregion


            #region Caracteres
            /*char key = '\u0061'; //podemos colocar o caracter literal ou sua representação binária
            char escape = '\n'; //usada para situações especificas que precisam de caracteres especiais */
            #endregion

            #region Boolean

            // type bool | size 1byte | abrangencia: true/false | default value: false

            /*bool verificar = false;
            verificar = true;*/

            #endregion

            #region String

            /*string text = "Ryan Moura \n 2006"; //caracteres de escape podem ser implementados dentro dele
            string text1 = @"Ryan Moura \n 2006"; //ignora os caracteres de escape

            string message = null; // é o valor padrão dela
            message = text; // também pode ter multiplas declarações*/

            #endregion

            #region Tipos de variaveis 

            var var = 100;
            var teste = 10;

            var = teste; //podem receber outros valores, mas apenas quando a declaração posterior for do mesmo tipo da var original

            object obj = 100;
            object ob = "100";

            obj = ob; // pode receber qualquer valor e qualquer tipo de item

            const double pi = 3.1415; //valor definido na criação e não sofre alteração no valor

            const string nome = "Ryan";

            #endregion

            Pessoa p1 = new Pessoa();
            p1.altura = 1.65;
            p1.idade = 35;
            p1.nome = "Rodrigo";

            Pessoa p2 = new Pessoa()
            {   
                nome = "Ryan",
                idade = 25, 
                altura = 1.85
            };


            Console.WriteLine(p1.nome);
            Console.WriteLine(p1.idade);
            Console.WriteLine(p1.altura);

            Console.WriteLine(p2.nome);
            Console.WriteLine(p2.idade);
            Console.WriteLine(p2.altura);
            Console.ReadKey();//aqui criamos uma tecla para fechar o programa 
            
        }
    }
}