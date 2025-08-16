// See https://Primero
Console.Write("Ingrese la cantidad de clases matriculadas en el período: ");
int cantClases = int.Parse(Console.ReadLine());

double notaFinalSuma = 0;
int totalUV = 0;

Console.WriteLine("\nRESUMEN DE CLASES:");

for (int i = 0; i < cantClases; i++)
{
    Console.WriteLine($"\nClase #{i + 1}");

    Console.Write("Nombre de la clase: ");
    string nombreClase = Console.ReadLine();

    Console.Write("Ingrese las unidades valorativas (UV): ");
    int clasesUV = int.Parse(Console.ReadLine());

    Console.Write("Ingrese la nota final: ");
    double notaClase = double.Parse(Console.ReadLine());

    double notaFinal = notaClase * clasesUV;

    notaFinalSuma += notaFinal;
    totalUV += clasesUV;

    double promedioParcial = notaFinalSuma / totalUV;

    Console.WriteLine(
        $"Clase #{i + 1}: {nombreClase} → Nota: {notaClase}, UV: {clasesUV} → Promedio parcial: {promedioParcial:F2}"
    );
}

double promedioPeriodo = notaFinalSuma / totalUV;
Console.WriteLine($"\nEl promedio ponderado final del período es: {promedioPeriodo:F2}");
