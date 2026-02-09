using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Estudiante> estudiantes = new List<Estudiante>
        {
            new Estudiante("Ana García", 20, "Ingeniería en Sistemas"),
            new Estudiante("Carlos Pérez", 22, "Ingeniería Informática"),
            new Estudiante("Jeiko Lopez", 27, "Matematicas"),
            new Estudiante("Ivan Aguilar", 37, "Matematicas"),
        };

        Console.WriteLine("---- Estudiantes ----");

        foreach (Estudiante estudiante in estudiantes)
        {
            estudiante.Saludar();
            Console.WriteLine("---------");
        }
    }
}

class Estudiante
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Carrera { get; set; }

    public Estudiante(string nombre, int edad, string carrera)
    {
        Nombre = nombre;
        Edad = edad;
        Carrera = carrera;
    }

    public void Saludar()
    {
        Console.WriteLine("Hola mi nombre es " + Nombre);
        Console.WriteLine("Mi edad es " + Edad);
        Console.WriteLine("Mi carrera es " + Carrera);
    }
}


