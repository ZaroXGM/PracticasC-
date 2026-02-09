using System;

Curso programacion = new Curso ("Programacion orientada a objectos", 4);
Curso matematicas = new Curso("Calculo Diferencial", 5);

programacion.MostrarInformacion();
Console.WriteLine("-----");
matematicas.MostrarInformacion();

public class Curso
{

    public string NombreCurso;
    public int Creditos;

    public Curso(string nombre, int creditos)
    {
        NombreCurso = nombre;
        Creditos = creditos;
    }

    public void MostrarInformacion()
    {

        Console.WriteLine($"Curso: " + NombreCurso);
        Console.WriteLine($"Creditos: " + Creditos);

    }



}