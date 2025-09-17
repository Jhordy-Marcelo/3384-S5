using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace _3384_S5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Implementar una cuenta regresiva usando FOR , desdde 5
            for (int i = 5; i >0; i--)
            {
                Console.Beep(1000,670);
                Console.WriteLine($"{i}");
                Thread.Sleep(600);
            }
            /* Un programa que pida las notas de n alumnos y muestre: el promedio grupal,
            el números de aprobados y desaprobados >=11.5*/
            int aprobados = 0, desaprobados = 0;
            float Acumulado=0;
            Console.WriteLine("cuantas notas se van a registrar");
            int cantidad = int .Parse(Console.ReadLine());//cantidad = 50

            for (int i = 0; i < cantidad; i++) //iteracion = repeticion
            { //++ = +1 
                Console.WriteLine("Ingrese la nota "+(i+1)+": ");
                float nota = float.Parse(Console.ReadLine());//nota= 11.4
                if (nota >= 11.5)//Aprobado
                 {
                    aprobados++;
                 }
                else//desaprobado
                 {
                    desaprobados++;
                 }
                Acumulado += nota; //Acumulado = nota+Acumulado;//Acumulado = 15 +20   

            }
            Console.WriteLine("el N° de aprobados es:" + aprobados);
            Console.WriteLine("el N° de desaprobados es:" + desaprobados);
            Console.WriteLine("El promedio grupal es: "+(Acumulado/cantidad));


        }
    }
}
