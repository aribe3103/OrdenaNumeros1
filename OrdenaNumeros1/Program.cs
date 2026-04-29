

// UN PROGRAMA QUE PIDA AL USUARIO 3 NÚMEROS Y LOS IMPRIMA EN ORDEN ASCENDENTE

//1. Inicio
// Pedir al usuario que ingrese 3 números

Console.Write("Ingrese el primer número> ");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Ingrese el segundo número> ");
int num2 = int.Parse(Console.ReadLine());

Console.Write("Ingrese el tercer número> ");
int num3 = int.Parse(Console.ReadLine());

// Crear una condicionante que evalúe si es número 1 es mayor que el número 2

if (num1 < num2)
{
    if (num1 < num3)
    {
        Console.WriteLine("El orden es: " + num1 + ", " + num2 + ", " + num3);
    }
    else
    {
        Console.WriteLine("El orden es: " + num3 + ", " + num1 + ", " + num2);
    }
}
else
{
    if (num2 < num3)
    {
        Console.WriteLine("El orden es: " + num2 + ", " + num3 + ", " + num1);
    }
    else
    {
        Console.WriteLine("El orden es: " + num3 + ", " + num2 + ", " + num1);
    }
}