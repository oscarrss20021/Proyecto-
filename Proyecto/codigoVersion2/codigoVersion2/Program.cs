//segundo
Console.Write("Ingrese la cantidad de clases matriculadas en el período: ");
int cantClases = int.Parse(Console.ReadLine());

(string nombre, double nota, int uv)[] clases = new (string, double, int)[cantClases];

double notaFinalSuma = 0;
int totalUV = 0;

for (int i = 0; i < cantClases; i++)
{
    Console.WriteLine($"\nClase #{i + 1}");

    Console.Write("Nombre de la clase: ");
    string nombreClase = Console.ReadLine();

    Console.Write("Ingrese las unidades valorativas (UV): ");
    int clasesUV = int.Parse(Console.ReadLine());

    Console.Write("Ingrese la nota final: ");
    double notaClase = double.Parse(Console.ReadLine());

    clases[i] = (nombreClase, notaClase, clasesUV);

    double notaFinal = notaClase * clasesUV;
    notaFinalSuma += notaFinal;
    totalUV += clasesUV;
}

Console.WriteLine("\nREPORTE DE CLASES:");
for (int i = 0; i < cantClases; i++)
{
    Console.WriteLine($"Clase #{i + 1} [{clases[i].nota}, {clases[i].uv}] → {clases[i].nombre}");
}

double promedioPeriodo = notaFinalSuma / totalUV;
Console.WriteLine($"\nEl promedio ponderado final del período es: {promedioPeriodo:F2}");