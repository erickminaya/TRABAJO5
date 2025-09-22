using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TR5
{
    internal class Program
    {
        // EL PRIMERO QUE ES X VALOR
        public static double GradosCelsius(double grado)
        {
            grado = (grado * 1.8) + 32;
            return grado;
        }

        public static double GradosReferentes(ref double grado)
        {
            grado = (grado * 1.8) + 32;
            return grado;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Convertir los grados celsius a farenheit");
            Console.WriteLine("ingresa el numero de grados");
            //ACA INGRESAS TUS DATOS
            double.TryParse(Console.ReadLine(), out double grado);
            //METODO X VALOR
            Console.WriteLine("POR VALOR");
            Console.WriteLine("-------------");
            //LO QUE QUIERO RESOLVER PERO POR MEDIO DEL METODOA VALOR
            Console.WriteLine("Vamos a convertir de grados celsius a farenheit");
            //LE PEDIRE CON QUE GRADO ESTAMOS TRBAJANDO
            Console.WriteLine("el grado actual es: " + grado);
            //ME TIENE QUE DECIR QUE ES 45

            double resultado = Program.GradosCelsius(grado);
            //HAGO LLAMADO AL METODO PARA QUE HAGA LA OPERACION, Y LO GUARDE EN LA VARAIBLE
            Console.WriteLine($"el nuevo grado es {resultado} en Farenheit");
            Console.WriteLine("-----------");
            Console.WriteLine("-----------");
            //METODO X REFERENCIA
            Console.WriteLine("POR REFERENCIA");
            Console.WriteLine("-----------");
            double resultadoref = Program.GradosReferentes(ref grado);
            Console.WriteLine("el grado actual es: " + grado);
            //QUIERO SABER CON CUANTO HA QEDADO EL VALOR REFERIDO
            //POR QUE SEGUIRA TRABJANDO CON 45
            Console.WriteLine($"El nuevo grado es {resultadoref} a Farenheit");
            Console.ReadKey();
        }
    }
}
