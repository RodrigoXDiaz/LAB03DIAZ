// Program.cs
using System;
using System.Data;
using System.Collections.Generic;

namespace LAB03DIAZ
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentRepository repository = new StudentRepository();

            Console.WriteLine("--- Listado de estudiantes (Conexión Conectada) ---");
            try
            {
                DataTable connectedStudents = repository.GetStudentsConnected();

                foreach (DataRow row in connectedStudents.Rows)
                {
                    Console.WriteLine($"ID: {row["ProductId"]}, Nombre: {row["Name"]}, Precio: {row["Price"]}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener datos (conectada): {ex.Message}");
            }

            Console.WriteLine();

            Console.WriteLine("--- Listado de estudiantes (Conexión Desconectada) ---");
            try
            {
                List<Student> disconnectedStudents = repository.GetStudentsDisconnected();

                foreach (Student s in disconnectedStudents)
                {
                    Console.WriteLine($"ID: {s.ProductId}, Nombre: {s.Name}, Precio: {s.Price}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener datos (desconectada): {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}