using Ejercicio5.Features.Entidades;


//Trabajo en Clase
//Crear una clase “Alumno” con los siguientes atributos:
//Apellido
//Fecha de nacimiento
//Nota  
//Crear una lista con 8 alumnos. Luego deberá realizar lo siguiente:
//Agregar un filtro por un apellido de su elección y mostrarlo en consola.
//Agregar un filtro por una fecha de nacimiento de su elección 

//y mostrarlo en consola.
//Agregar un filtro por una nota de su elección 

//y mostrarlo en consola  .
//Obtener el promedio de notas de toda la clase 

//y mostrarlo en consola.


List<Alumno> alumnos = new List<Alumno>();

Alumno alumno1 = new Alumno()
{
    Nombre = "Edwin",
    Apellido = "Ordoñez",
    FechaNacimiento = new DateTime(2005, 4, 9),
    Nota = 99
};

Alumno alumno2 = new Alumno()
{
    Nombre = "Lionel",
    Apellido = "Messi",
    FechaNacimiento= new DateTime(1987, 6, 24),
    Nota = 100
};

Alumno alumno3 = new Alumno()
{
    Nombre = "Lamine",
    Apellido = "Nasraoui",
    FechaNacimiento = new DateTime(2007, 7,13),
    Nota = 96
};

Alumno alumno4 = new Alumno()
{
    Nombre = "Robert",
    Apellido = "Lewandowski",
    FechaNacimiento = new DateTime(1988, 8, 21),
    Nota = 93
};

Alumno alumno5 = new Alumno()
{
    Nombre = "Joan",
    Apellido = "Garcia",
    FechaNacimiento = new DateTime(2001,5,4),
    Nota = 91
};

Alumno alumno6 = new Alumno()
{
    Nombre = "Pedro",
    Apellido = "Gonzalez",
    FechaNacimiento = new DateTime(2002,11,25),
    Nota = 98
};

Alumno alumno7 = new Alumno()
{
    Nombre = "Ferran",
    Apellido = "Torres",
    FechaNacimiento= new DateTime(2000, 2, 29),
    Nota = 88
};

Alumno alumno8 = new Alumno()
{
    Nombre = "Raphael",
    Apellido = "Belloli",
    FechaNacimiento = new DateTime(1996, 12, 14),
    Nota = 97
};

alumnos.Add(alumno1);
alumnos.Add(alumno2);
alumnos.Add(alumno3);
alumnos.Add(alumno4);
alumnos.Add(alumno5);
alumnos.Add(alumno6);
alumnos.Add(alumno7);
alumnos.Add(alumno8);

foreach (var alumno in alumnos)
{
    Console.WriteLine($"|Nombre: {alumno.Nombre} " +
        $"| Apellido: {alumno.Apellido} " +
        $"| Fecha de nacimiento: {alumno.FechaNacimiento} " +
        $"| Nota: {alumno.Nota} \n");
}

//Apellido
string filtroApellido = "Ordoñez";

List<Alumno> AlumnoApellidoFiltrado =
    alumnos.Where(x => x.Apellido == filtroApellido).ToList();

if (!AlumnoApellidoFiltrado.Any())
{
    Console.WriteLine($"No se han encontrado alumnos con el apellido: {filtroApellido}");
}
else
{
    Console.WriteLine("Filtrando por apellido");
    foreach (var alumno in AlumnoApellidoFiltrado)
    {
        Console.WriteLine($"|Nombre: {alumno.Nombre} " +
        $"| Apellido: {alumno.Apellido} " +
        $"| Fecha de nacimiento: {alumno.FechaNacimiento} " +
        $"| Nota: {alumno.Nota} \n");
    }
}

//FEcha de nacimiento
DateTime filtroFecha = new DateTime(2005, 1, 1);
List<Alumno> AlumnoFechaNacimientoFiltro =
    alumnos.Where(x => x.FechaNacimiento >= filtroFecha).ToList();

if (!AlumnoFechaNacimientoFiltro.Any())
{
    Console.WriteLine($"No se han encontrado alumnos con esta fecha de nacimiento: {filtroFecha}");
}
else
{
    Console.WriteLine("Filtrando por fecha de nacimiento");
    foreach (var alumno in AlumnoFechaNacimientoFiltro)
    {
        Console.WriteLine($"|Nombre: {alumno.Nombre} " +
        $"| Apellido: {alumno.Apellido} " +
        $"| Fecha de nacimiento: {alumno.FechaNacimiento} " +
        $"| Nota: {alumno.Nota} \n");
    }
}

//Nota
int filtroNota = 99;
List<Alumno> AlumnoFiltroNota =
    alumnos.Where(x => x.Nota == filtroNota).ToList();

if (!AlumnoFiltroNota.Any())
{
    Console.WriteLine($"No se han encontrado alumnos con mas que esta nota: {filtroFecha}");
}
else
{
    Console.WriteLine("Filtrando por nota");
    foreach (var alumno in AlumnoFiltroNota)
    {
        Console.WriteLine($"|Nombre: {alumno.Nombre} " +
        $"| Apellido: {alumno.Apellido} " +
        $"| Fecha de nacimiento: {alumno.FechaNacimiento} " +
        $"| Nota: {alumno.Nota} \n");
    }
}

//Promedio notas
double sumatoriaNotas = alumnos.Sum(x => x.Nota);
double promedioNotas = sumatoriaNotas / alumnos.Count;
Console.WriteLine($"Promedio de notas: {promedioNotas}\nSumatoria de notas: {sumatoriaNotas}");

