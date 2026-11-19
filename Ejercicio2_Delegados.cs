public static class Ejercicio2_Delegados
{
    // Delegados usados en los ejercicios
    delegate int Operacion(int a, int b);
    delegate int Operar(int a, int b);
    delegate int OperarArray(int[] valores);
    delegate int Transformar(int numero);
    delegate int OperacionCallback(int a, int b);
    delegate double Calculo(double numero);

    // Punto de entrada: llamar a este método desde el Main
    public static void Ejecutar()
    {
        Ej1();
        Ej2();
        Ej3();
        Ej4();
        Ej5();
        Ej6();
        Ej7();
        Ej8();
        Ej9();
        Ej10();
    }

    // Métodos básicos compartidos por varios ejercicios
    static int Sumar(int a, int b)
    {
        return a + b;
    }

    static int Restar(int a, int b)
    {
        return a - b;
    }

    static int Multiplicar(int a, int b)
    {
        return a * b;
    }

    static int Dividir(int a, int b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("No se puede dividir entre cero");
        }
        return a / b;
    }

    // ej1: delegado básico
    static void Ej1()
    {
        Console.WriteLine("--- Ejercicio 1: Delegado básico ---");
        Operacion operacion = Sumar;
        Console.WriteLine($"Sumar(8, 3) = {operacion(8, 3)}");
    }

    // ej2: múltiples métodos
    static void Ej2()
    {
        Console.WriteLine("--- Ejercicio 2: Múltiples métodos ---");
        Operacion suma = Sumar;
        Operacion resta = Restar;
        Console.WriteLine($"Sumar(8, 3) = {suma(8, 3)}");
        Console.WriteLine($"Restar(8, 3) = {resta(8, 3)}");
    }

    // ej3: multicast delegates
    static void Ej3()
    {
        Console.WriteLine("--- Ejercicio 3: Multicast ---");
        Operacion operacion = Sumar;
        operacion += Restar;
        operacion += Multiplicar;

        // Con multicast, invocar el delegado directamente solo devuelve el resultado
        // del último método, por eso se recorre la lista de invocación.
        foreach (Operacion op in operacion.GetInvocationList())
        {
            Console.WriteLine($"{op.Method.Name}(8, 3) = {op(8, 3)}");
        }
    }

    // ej4: división y control de la división por cero
    static void Ej4()
    {
        Console.WriteLine("--- Ejercicio 4: División por cero ---");
        Operacion operacion = Sumar;
        operacion += Restar;
        operacion += Multiplicar;
        operacion += Dividir;

        int[][] casos = { new int[] { 8, 2 }, new int[] { 8, 0 } };
        foreach (int[] caso in casos)
        {
            Console.WriteLine($"Operando con {caso[0]} y {caso[1]}:");
            foreach (Operacion op in operacion.GetInvocationList())
            {
                try
                {
                    Console.WriteLine($"  {op.Method.Name} = {op(caso[0], caso[1])}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"  {op.Method.Name} -> Error: {ex.Message}");
                }
            }
        }
    }

    // ej5: método que recibe un delegado y dos enteros
    static void EjecutarEImprimir(Operacion operacion, int a, int b)
    {
        Console.WriteLine($"{operacion.Method.Name}({a}, {b}) = {operacion(a, b)}");
    }

    static void Ej5()
    {
        Console.WriteLine("--- Ejercicio 5: Delegados y retornos ---");
        EjecutarEImprimir(Sumar, 10, 4);
        EjecutarEImprimir(Restar, 10, 4);
        EjecutarEImprimir(Multiplicar, 10, 4);
    }

    // ej6: delegados y nombres
    static int Suma(int a, int b)
    {
        return a + b;
    }

    static int Resta(int a, int b)
    {
        return a - b;
    }

    static int Multiplicacion(int a, int b)
    {
        return a * b;
    }

    static void Ej6()
    {
        Console.WriteLine("--- Ejercicio 6: Delegados y nombres ---");
        Operar operar = Suma;
        operar += Resta;
        operar += Multiplicacion;

        foreach (Operar op in operar.GetInvocationList())
        {
            Console.WriteLine($"{op.Method.Name}: {op(6, 3)}");
        }
    }

    // ej7: delegados y arrays (se descarta Restar)
    static int SumaArray(int[] valores)
    {
        int total = 0;
        foreach (int valor in valores)
        {
            total += valor;
        }
        return total;
    }

    static int MultiplicarArray(int[] valores)
    {
        int total = 1;
        foreach (int valor in valores)
        {
            total *= valor;
        }
        return total;
    }

    static void Ej7()
    {
        Console.WriteLine("--- Ejercicio 7: Delegados y arrays ---");
        int[] numeros = { 1, 2, 3, 4, 5 };

        OperarArray operar = SumaArray;
        operar += MultiplicarArray;

        foreach (OperarArray op in operar.GetInvocationList())
        {
            Console.WriteLine($"{op.Method.Name}: {op(numeros)}");
        }
    }

    // ej8: transformar un número con varios métodos
    static int Doblar(int numero)
    {
        return numero * 2;
    }

    static int Triplicar(int numero)
    {
        return numero * 3;
    }

    static int Cuadrado(int numero)
    {
        return numero * numero;
    }

    static void Ej8()
    {
        Console.WriteLine("--- Ejercicio 8: Transformar ---");
        int numero = 7;

        Transformar transformar = Doblar;
        transformar += Triplicar;
        transformar += Cuadrado;

        foreach (Transformar t in transformar.GetInvocationList())
        {
            Console.WriteLine($"{t.Method.Name}({numero}) = {t(numero)}");
        }
    }

    // ej9: funciones de callback
    static int EjecutarOperacion(OperacionCallback callback, int a, int b)
    {
        return callback(a, b);
    }

    static void Ej9()
    {
        Console.WriteLine("--- Ejercicio 9: Callback ---");
        Console.WriteLine($"Suma(9, 4) = {EjecutarOperacion(Suma, 9, 4)}");
        Console.WriteLine($"Resta(9, 4) = {EjecutarOperacion(Resta, 9, 4)}");
        Console.WriteLine($"Multiplicar(9, 4) = {EjecutarOperacion(Multiplicar, 9, 4)}");
    }

    // ej10: manejo de errores
    static double RaizCuadrada(double numero)
    {
        if (numero < 0)
        {
            throw new ArgumentException("No existe la raíz cuadrada de un número negativo");
        }
        return Math.Sqrt(numero);
    }

    static double Logaritmo(double numero)
    {
        if (numero <= 0)
        {
            throw new ArgumentException("El logaritmo solo existe para números mayores que cero");
        }
        return Math.Log(numero);
    }

    static void EjecutarCalculo(Calculo calculo, double numero)
    {
        try
        {
            Console.WriteLine($"{calculo.Method.Name}({numero}) = {calculo(numero)}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"{calculo.Method.Name}({numero}) -> Error: {ex.Message}");
        }
    }

    static void Ej10()
    {
        Console.WriteLine("--- Ejercicio 10: Manejo de errores ---");
        double[] numeros = { 16, -4, 0 };

        Calculo calculo = RaizCuadrada;
        calculo += Logaritmo;

        foreach (double numero in numeros)
        {
            foreach (Calculo c in calculo.GetInvocationList())
            {
                EjecutarCalculo(c, numero);
            }
        }
    }
}
