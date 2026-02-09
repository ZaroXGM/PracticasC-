using System;


 Estudiante ana = new Estudiante("Ana García", 20, "Ingeniería en Sistemas");
 Estudiante carlos = new Estudiante("Carlos Pérez", 22, "Ingeniería Informática");
 Estudiante Jeiko = new Estudiante("Jeiko Lopez", 27, "Ingeniería Informática");

 ana.saludar();
 carlos.saludar();
 Jeiko.saludar();   

class Estudiante
{
    public string nombre;
    public int edad;
    public string carrera;

    public Estudiante(string nombre, int edad, string carrera)
    {
        this.nombre = nombre;
        this.edad = edad;
        this.carrera = carrera;
    }

    public void saludar()
    {
        Console.WriteLine("Hola mi nombre es " + nombre);
        Console.WriteLine("Mi edad es " + edad);
        Console.WriteLine("Mi carrera es " + carrera);
    }
}
