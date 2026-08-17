using System;

class Persona
{
    private string nombre;
    private int edad;

    public Persona(string nombre, int edad)
    {
        this.nombre = nombre;
        this.Edad = edad;
    }

    public string Nombre
    {
        get { return nombre; }
        set { nombre = value; }
    }

    public int Edad
    {
        get { return edad; }
        set
        {
            if (value < 0)
                edad = 0;
            else
                edad = value;
        }
    }

    public void Mostrar()
    {
        Console.WriteLine("Nombre: " + Nombre + " | Edad: " + Edad);
    }
}

class Program
{
    static void Main()
    {
        Persona p1 = new Persona("William", 21);
        Persona p2 = new Persona("Ana", -5);

        p1.Mostrar();
        p2.Mostrar();

        p1.Nombre = "William Alvarez";
        p1.Edad = 22;

        Console.WriteLine("La edad de " + p1.Nombre + " es " + p1.Edad);

        Console.ReadKey();
    }