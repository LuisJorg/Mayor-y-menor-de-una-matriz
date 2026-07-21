Console.Write("Filas: ");
        int filas = Convert.ToInt32(Console.ReadLine());

        Console.Write("Columnas: ");
        int columnas = Convert.ToInt32(Console.ReadLine());

        int[,] matriz = new int[filas, columnas];

        Console.WriteLine("\nIngrese los valores:\n");

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"[{i},{j}] = ");
                matriz[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        Console.WriteLine("\nMATRIZ\n");

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        int mayor = matriz[0, 0];
        int menor = matriz[0, 0];

        int filaMayor = 0;
        int columnaMayor = 0;

        int filaMenor = 0;
        int columnaMenor = 0;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                if (matriz[i, j] > mayor)
                {
                    mayor = matriz[i, j];
                    filaMayor = i;
                    columnaMayor = j;
                }

                if (matriz[i, j] < menor)
                {
                    menor = matriz[i, j];
                    filaMenor = i;
                    columnaMenor = j;
                }
            }
        }

        Console.WriteLine("\nRESULTADOS");

        Console.WriteLine($"Mayor: {mayor}");
        Console.WriteLine($"Posición: [{filaMayor},{columnaMayor}]");

        Console.WriteLine();

        Console.WriteLine($"Menor: {menor}");
        Console.WriteLine($"Posición: [{filaMenor},{columnaMenor}]");
    