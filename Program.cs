

using System.Runtime.ConstrainedExecution;

System.Console.WriteLine("Cuantos clientes desea ingresar? \n min: 5 \n max: 10");
System.Console.Write("Ingrese la cantidad: ");
int cantidadclientes = Convert.ToInt32(Console.ReadLine());
/*if(cantidadclientes < 5 || cantidadclientes > 10)
{
    System.Console.WriteLine("Debe cumplir con el requisito minimo o maximo...");
    Console.ReadKey();
    return;
}*/
string[] Clientes = new string[cantidadclientes];
int[] Cuenta = new int[cantidadclientes];
int[] Saldo = new int[cantidadclientes];

for (int i = 0; i < Clientes.Length; i++)
{
    Console.Clear();
    System.Console.Write("Ingrese el nombre completo del cliente:");
    Clientes[i] = Console.ReadLine()!;
    System.Console.Write("Ingrese el numero de cuenta:");
    Cuenta[i] = Convert.ToInt32(Console.ReadLine());
    Saldo[i] = 0;
    System.Console.WriteLine($"El saldo actual es: {Saldo[i]}. ");
    Console.ReadKey();
}

System.Console.WriteLine("Le gustaria Continuar? \n S/N");
string decision = Console.ReadLine()!;
if (decision[0] == 's')
{
    Console.Clear();
    System.Console.WriteLine("Continuamos...");
    Console.ReadKey();
}
else if (decision[0] == 'n')
{
    System.Console.WriteLine("Deteniendo Programa...");
    return;
}
else
{
    System.Console.WriteLine("Ingrese una letra...");
    return;
}

    bool activo = true;
for (int i = 0; i < Clientes.Length; i++)
{
    while (activo)
    {
        Console.Clear();
        System.Console.WriteLine("Desea hacer un retiro o un deposito? \n 1) Deposito \n 2) Retiro \n 3) Transferencia \n 4) Lista de Clientes \n 5) Clientes \n 6) Salir ");
        System.Console.Write("Ingrese la opcion: ");
        int opcion = Convert.ToInt32(Console.ReadLine());
        switch (opcion)
        {
            case 1:
                Console.Clear();
                Console.WriteLine("Ingrese cuenta a depositar:");
                int CuentaDepo = Convert.ToInt32(Console.ReadLine());

                bool encontrada = false;

                for (int x = 0; x < Clientes.Length; x++)
                {
                    if (CuentaDepo == Cuenta[x])
                    {
                        encontrada = true;

                        Console.Write("Ingrese la cantidad a depositar:");
                        int newDepo = Convert.ToInt32(Console.ReadLine());

                        Saldo[x] += newDepo;

                        Console.WriteLine($"Depósito hecho correctamente!\nSaldo actual: {Saldo[x]}");
                        Console.ReadKey();
                        break;
                    }
                }

                if (!encontrada)
                {
                    Console.WriteLine("Tienes que elegir una cuenta existente...");
                    Console.ReadKey();
                }

                break;


            case 2:
                Console.Clear();
                Console.WriteLine("Ingresar cuenta de retiro:");
                int CuentaReti = Convert.ToInt32(Console.ReadLine());

                encontrada = false;

                for (int x = 0; x < Clientes.Length; x++)
                {
                    if (CuentaReti == Cuenta[x])
                    {
                        encontrada = true;

                        Console.Write("Ingrese la cantidad a retirar:");
                        int newReti = Convert.ToInt32(Console.ReadLine());

                        if (newReti > Saldo[x])
                        {
                            Console.WriteLine("Saldo insuficiente...");
                            Console.ReadKey();
                        }
                        else
                        {
                            Saldo[x] -= newReti;
                            Console.WriteLine($"Retiro hecho correctamente!\nSaldo actual: {Saldo[x]}");
                            Console.ReadKey();
                        }

                        break;
                    }
                }

                if (!encontrada)
                {
                    Console.WriteLine("Tienes que elegir una cuenta existente...");
                    Console.ReadKey();
                }

                break;


            case 3:
                Console.Clear();
                System.Console.Write("Ingrese cuenta de origen: ");
                int CuentaOrigen = Convert.ToInt32(Console.ReadLine());

                if (CuentaOrigen == Cuenta[i])
                {
                    System.Console.Write("Ingrese cuenta a transferir: ");
                    int Transf = Convert.ToInt32(Console.ReadLine());

                    int indiceDestino = -1;

                    for (int s = 0; s < Cuenta.Length; s++)
                    {
                        if (Transf == Cuenta[s])
                        {
                            indiceDestino = s;
                            break;
                        }
                    }

                    if (indiceDestino == -1)
                    {
                        System.Console.WriteLine("Cuenta destino no encontrada...");
                        Console.ReadKey();
                        break;
                    }

                    System.Console.Write("Ingrese la cantidad a Transferir:");
                    int newTranfs = Convert.ToInt32(Console.ReadLine());

                    if (newTranfs > Saldo[i])
                    {
                        System.Console.WriteLine("Saldo Insuficiente...");
                        Console.ReadKey();
                        break;
                    }


                    Saldo[i] -= newTranfs;
                    Saldo[indiceDestino] += newTranfs;

                    System.Console.WriteLine($"Transferencia hecha correctamente! \n Saldo actual: {Saldo[i]}");
                    System.Console.WriteLine($"Saldo de la cuenta Transferida: {Saldo[indiceDestino]}");
                    Console.ReadKey();
                }
                break;

            case 4:
                for (int t = 0; t < Clientes.Length; t++)
                {
                    Console.Clear();
                    System.Console.WriteLine($"Cliente: {Clientes[t]}");
                    System.Console.WriteLine($"El numero de cuenta es: {Cuenta[t]}");
                    System.Console.WriteLine($"El Saldo es: {Saldo[t]}");
                    Console.ReadKey();
                }
                break;

            case 5:
                Console.Clear();
                Console.Write("Ingresar cuenta para revisar:");
                int Cliente = Convert.ToInt32(Console.ReadLine());

                bool existe = false;

                for (int x = 0; x < Cuenta.Length; x++)
                {
                    if (Cliente == Cuenta[x])
                    {
                        Console.WriteLine($"Cliente: {Clientes[x]}");
                        Console.WriteLine($"El numero de cuenta es: {Cuenta[x]}");
                        Console.WriteLine($"El Saldo es: {Saldo[x]}");
                        existe = true;
                        break;
                    }
                }

                if (!existe)
                {
                    Console.WriteLine("La cuenta no existe...");
                }

                break;


            case 6:
                System.Console.WriteLine("Saliendo del programa...");
                string mayorCliente = Clientes[0];
                string menorCliente = Clientes[0];

                int mayorSaldo = Saldo[0];
                int menorSaldo = Saldo[0];

                int totalbanco = 0;

                // Recorrer todos los clientes
                for (int s = 0; s < Clientes.Length; s++)
                {
                    // Suma total
                    totalbanco += Saldo[s];

                    // Mayor saldo
                    if (Saldo[s] > mayorSaldo)
                    {
                        mayorSaldo = Saldo[s];
                        mayorCliente = Clientes[s];
                    }

                    // Menor saldo
                    if (Saldo[s] < menorSaldo)
                    {
                        menorSaldo = Saldo[s];
                        menorCliente = Clientes[s];
                    }
                }

                // Calcular promedio
                int promediosaldo = totalbanco / Clientes.Length;

                // Mostrar resultados
                Console.WriteLine("\n===== REPORTE DEL BANCO =====");
                Console.WriteLine($"Cliente con MAYOR saldo: {mayorCliente} -> {mayorSaldo}");
                Console.WriteLine($"Cliente con MENOR saldo: {menorCliente} -> {menorSaldo}");
                Console.WriteLine($"Total del banco: {totalbanco}");
                Console.WriteLine($"Promedio de saldos: {promediosaldo}");
                Console.ReadKey();
                activo = false;
                break;

            default:
                System.Console.WriteLine("Esta fuera del rango de opciones");
                Console.ReadKey();
                break;
        }
    }

}


