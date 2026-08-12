using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Console;
using System.Windows.Forms;

namespace ConsoleApp1
{

    
    internal class Program
    {

        [STAThread]
        static void Main(string[] args)
        {

            String operador = "";
            int sensor1 = 0;
            int sensor2 = 0;

            DateTime data = DateTime.Now;
           
            WriteLine("======== CONTROLE DE SENSORES =========");
            WriteLine("Digite o nome do operador: ");
            operador = ReadLine();
            WriteLine("Digite a temperatura do Sensor 01: ");
            sensor1 = Convert.ToInt32(ReadLine());
            WriteLine("Digite a temperatura do Sensor 02: ");
            sensor2 = Convert.ToInt32(ReadLine());

            Console.Clear();
            WriteLine("\nIniciando contagem de segurança...");
            Contador();

           
            if (sensor1 > 4)
            {
                ForegroundColor = ConsoleColor.Red;
                MessageBox.Show($"Atenção! Temperatura crítica detectada nos sensores. \nSensor 01: {sensor1}ºC", "Alerta do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetColor();
            }
            else
            {
                ForegroundColor = ConsoleColor.Red;
                MessageBox.Show($"Atenção! Temperatura detectada nos sensores. \nSensor 01: {sensor1}ºC", "Alerta do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetColor();
            }

            if (sensor2 > 4)
            {
                ForegroundColor = ConsoleColor.Red;
                MessageBox.Show($"Atenção! Temperatura crítica detectada nos sensores. \nSensor 02: {sensor2}ºC", "Alerta do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetColor();
            }
            else
            {
                ForegroundColor = ConsoleColor.Red;
                MessageBox.Show($"Atenção! Temperatura detectada nos sensores. \nSensor 01: {sensor2}ºC", "Alerta do Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetColor();
            }

            WriteLine("\n==== Resultados =====");
            WriteLine($"Operador: {operador}\nData/Hora: {data}");
            WriteLine($"Temperatura sensor 01: {sensor1}ºC\nTemperatura sensor 02: {sensor2}ºC");
            
            ReadKey();

        }

        static void Contador()
        {            
            for (int i = 1; i <= 3; i++)
            {
                
                Thread.Sleep(1000); // Aguarda 1 segundo
                Console.Clear();
                WriteLine($"\n{i} segundo(s)...");
                
            }
            Console.Clear();
        }
    }   
}
