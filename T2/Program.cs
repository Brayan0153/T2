using T2;

ArbolBBP arbolEmpleados = new ArbolBBP();

int opcion;

do
{
    Console.WriteLine("\nMENU");
    Console.WriteLine("1) Agregar");
    Console.WriteLine("2) Listar1 (Inorden)");
    Console.WriteLine("3) Listar2 (Postorden)");
    Console.WriteLine("4) Mayores a Antiguedad");
    Console.WriteLine("5) Penultimo");
    Console.WriteLine("9) Fin");
    Console.Write("Opcion: ");
    opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.Write("Codigo: ");
            int cod = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nom = Console.ReadLine();

            Console.Write("Antiguedad: ");
            int ant = int.Parse(Console.ReadLine());

            arbolEmpleados.Agrega(new Empleado(cod, nom, ant));
            break;

        case 2:
            Console.WriteLine("\nINORDEN:");
            arbolEmpleados.MuestraInCodigo();
            break;

        case 3:
            Console.WriteLine("\nPOSTORDEN:");
            arbolEmpleados.MuestraPosAntiguedad();
            break;

        case 4:
            Console.Write("Antiguedad: ");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Cantidad: " + arbolEmpleados.MayoresA(a));
            break;

        case 5:
            Console.WriteLine("Penultimo: " + arbolEmpleados.Penultimo());
            break;
    }

} while (opcion != 9);