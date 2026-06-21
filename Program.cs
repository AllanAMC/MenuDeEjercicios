using System;
using System.Collections.Generic;
using System.Text;

namespace MenuDeEjercicios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==== -- MENU PRINCIPAL -- ====\n");
                Console.WriteLine("1. Categoria 1 - Ejercicios 1 al 10");
                Console.WriteLine("2. Categoria 2 - Ejercicios 11 al 20");
                Console.WriteLine("3. Categoria 3 - Ejercicios 21 al 30");
                Console.WriteLine("4. Salir");

                Console.Write("\nIngrese una opcion: ");
                if (int.TryParse(Console.ReadLine() ?? "", out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            MenuCategoria(1);
                            break;

                        case 2:
                            MenuCategoria(11);
                            break;

                        case 3:
                            MenuCategoria(21);
                            break;

                        case 4:
                            return;

                        default:
                            Console.WriteLine("\nLa opcion ingresada no es valida.");
                            Console.ReadLine();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\nEl valor ingresado no es valido.");
                    Console.ReadLine();
                }
            }
        }

        static void MenuCategoria(int inicio)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"==== -- CATEGORIA EJERCICIOS {inicio} AL {inicio + 9} -- ====\n");
                Console.WriteLine($"1. Ejercicios {inicio} al {inicio + 2}");
                Console.WriteLine($"2. Ejercicios {inicio + 3} al {inicio + 6}");
                Console.WriteLine($"3. Ejercicios {inicio + 7} al {inicio + 9}");
                Console.WriteLine("4. Volver");

                Console.Write("\nIngrese una opcion: ");
                if (int.TryParse(Console.ReadLine() ?? "", out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            MenuGrupo(inicio, inicio + 2);
                            break;

                        case 2:
                            MenuGrupo(inicio + 3, inicio + 6);
                            break;

                        case 3:
                            MenuGrupo(inicio + 7, inicio + 9);
                            break;

                        case 4:
                            return;

                        default:
                            Console.WriteLine("\nLa opcion ingresada no es valida.");
                            Console.ReadLine();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\nEl valor ingresado no es valido.");
                    Console.ReadLine();
                }
            }
        }

        static void MenuGrupo(int inicio, int fin)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"==== -- EJERCICIOS {inicio} AL {fin} -- ====\n");

                int opcion = 1;
                for (int i = inicio; i <= fin; i++)
                {
                    Console.WriteLine($"{opcion}. Ejercicio {i}");
                    opcion++;
                }

                Console.WriteLine($"{opcion}. Volver");

                Console.Write("\nIngrese una opcion: ");
                if (int.TryParse(Console.ReadLine() ?? "", out int opcionSeleccionada))
                {
                    if (opcionSeleccionada >= 1 && opcionSeleccionada < opcion)
                    {
                        Console.Clear();
                        LlamarEjercicio(inicio + opcionSeleccionada - 1);
                    }
                    else if (opcionSeleccionada == opcion)
                    {
                        return;
                    }
                    else
                    {
                        Console.WriteLine("\nLa opcion ingresada no es valida.");
                        Console.ReadLine();
                    }
                }
                else
                {
                    Console.WriteLine("\nEl valor ingresado no es valido.");
                    Console.ReadLine();
                }
            }
        }

        static void LlamarEjercicio(int ejercicio)
        {
            switch (ejercicio)
            {
                case 1:
                    Ejercicio01();
                    break;
                case 2:
                    Ejercicio02();
                    break;
                case 3:
                    Ejercicio03();
                    break;
                case 4:
                    Ejercicio04();
                    break;
                case 5:
                    Ejercicio05();
                    break;
                case 6:
                    Ejercicio06();
                    break;
                case 7:
                    Ejercicio07();
                    break;
                case 8:
                    Ejercicio08();
                    break;
                case 9:
                    Ejercicio09();
                    break;
                case 10:
                    Ejercicio10();
                    break;
                case 11:
                    Ejercicio11();
                    break;
                case 12:
                    Ejercicio12();
                    break;
                case 13:
                    Ejercicio13();
                    break;
                case 14:
                    Ejercicio14();
                    break;
                case 15:
                    Ejercicio15();
                    break;
                case 16:
                    Ejercicio16();
                    break;
                case 17:
                    Ejercicio17();
                    break;
                case 18:
                    Ejercicio18();
                    break;
                case 19:
                    Ejercicio19();
                    break;
                case 20:
                    Ejercicio20();
                    break;
                case 21:
                    Ejercicio21();
                    break;
                case 22:
                    Ejercicio22();
                    break;
                case 23:
                    Ejercicio23();
                    break;
                case 24:
                    Ejercicio24();
                    break;
                case 25:
                    Ejercicio25();
                    break;
                case 26:
                    Ejercicio26();
                    break;
                case 27:
                    Ejercicio27();
                    break;
                case 28:
                    Ejercicio28();
                    break;
                case 29:
                    Ejercicio29();
                    break;
                case 30:
                    Ejercicio30();
                    break;
            }
        }

        static void Ejercicio01()
        {
            double tarifa, horastrabajadas, horasextra, salario, tarifaextra;
            Console.WriteLine("ingrese horas trabajadas");
            horastrabajadas = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese tarifa");
            tarifa = double.Parse(Console.ReadLine());
            if (horastrabajadas <= 40 && horastrabajadas >= 0)
            {
                salario = horastrabajadas * tarifa;
                Console.WriteLine("el salario es: " + salario);
            }
            else if (horastrabajadas > 40)
            {
                horasextra = horastrabajadas - 40;
                tarifaextra = tarifa + 0.5 * tarifa;
                salario = horasextra * tarifaextra + 40 * tarifa;
                Console.WriteLine("el salario es: " + salario);
            }
            else
            {
                Console.WriteLine("las horas trabajadas no pueden ser negativas");
            }
            Console.ReadLine();
        }

        static void Ejercicio02()
        {
            double sueldo, sueldoneto, descuento;
            Console.WriteLine("ingrese el sueldo");
            sueldo = double.Parse(Console.ReadLine());
            if (sueldo <= 1000 && sueldo >= 0)
            {
                descuento = sueldo * 0.1;
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}", descuento, sueldoneto);
            }
            else if (sueldo <= 2000 && sueldo >= 0)
            {
                descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}", descuento, sueldoneto);
            }
            else if (sueldo > 2000)
            {
                descuento = (sueldo - 2000) * 0.03 + (1000 * 0.05) + (1000 * 0.10);
                sueldoneto = sueldo - descuento;
                Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}", descuento, sueldoneto);
            }
            else
            {
                Console.WriteLine("error el sueldo no puede ser negativo");
            }
            Console.ReadLine();
        }

        static void Ejercicio03()
        {
            double monto, descuento;
            Console.WriteLine("ingrese monto");
            monto = double.Parse(Console.ReadLine());
            if (monto > 100)
            {
                descuento = monto * 0.1;
                Console.WriteLine("el monto {0} tiene un descuento del {1}", monto, descuento);
            }
            else if (monto <= 100 && monto > 0)
            {
                descuento = monto * 0.2;
                Console.WriteLine("el monto {0} tiene un descuento del {1}", monto, descuento);
            }
            else
            {
                Console.WriteLine("error el monto no puede ser negativo");
            }

            Console.ReadLine();
        }

        static void Ejercicio04()
        {
            int tiemposegundos, minutos, segundosrestantes;
            Console.WriteLine("ingrese el tiempo en segundos");
            tiemposegundos = int.Parse(Console.ReadLine());
            if (tiemposegundos < 60 && tiemposegundos > 0)
            {
                segundosrestantes = 60 - tiemposegundos;
                Console.WriteLine("Le falta {0} segundos para convertirse en minuto", segundosrestantes);
            }
            else if (tiemposegundos >= 60)
            {
                minutos = (tiemposegundos - (tiemposegundos % 60)) / 60;
                segundosrestantes = tiemposegundos % 60;
                Console.WriteLine("equivale a {0} minutos y le faltan {1} segundos para convertirse en minuto", minutos, segundosrestantes);
            }
            else
            {
                Console.WriteLine("la cantidad de segundos debe ser un numero positivo");
            }

            Console.ReadLine();
        }

        static void Ejercicio05()
        {
            int tiempo, dias, horas, minutos, x;
            Console.WriteLine("ingrese un tiempo en minutos");
            tiempo = int.Parse(Console.ReadLine());
            if (tiempo >= 0)
            {
                dias = (tiempo - (tiempo % 60)) / 1440;
                x = tiempo % 1440;
                horas = (x - (x % 60)) / 60;
                minutos = x % 60;
                Console.WriteLine("equivale a {0} dias con {1} horas y {2} minutos", dias, horas, minutos);
            }
            else
            {
                Console.WriteLine("el tiempo no puede ser negativo");
            }

            Console.ReadLine();
        }

        static void Ejercicio06()
        {
            int x, numero, suma;
            Console.Write("ingrese el numero N : ");
            numero = int.Parse(Console.ReadLine());
            suma = 0;
            for (x = 1; x <= numero; x = x + 1)
            {
                suma = suma + x;
                Console.WriteLine("n{0} : {1}", x, x);
            }

            Console.WriteLine("");
            Console.WriteLine("La suma de la serie es: {0}", suma);
            Console.ReadLine();
        }

        static void Ejercicio07()
        {
            double x, salario, horastrabajadas, tarifa, suma, numerotrabajadores;
            suma = 0;
            Console.Write("ingrese la cantidad de trabajadores: ");
            numerotrabajadores = double.Parse(Console.ReadLine());
            for (x = 1; x <= numerotrabajadores; x = x + 1)
            {
                Console.WriteLine(" trabajador {0}: ", x);
                Console.Write(" horas trabajasdas : ");
                horastrabajadas = double.Parse(Console.ReadLine());
                Console.Write(" tarifa : ");
                tarifa = double.Parse(Console.ReadLine());
                Console.WriteLine("");
                salario = horastrabajadas * tarifa;
                suma = suma + salario;
            }

            Console.WriteLine("la suma de los salarios es : {0}", suma);
            Console.ReadLine();
        }

        static void Ejercicio08()
        {
            double horastrabajadas, tarifa, salario;
            Console.Write("ingrese horas trabajadas: ");
            horastrabajadas = double.Parse(Console.ReadLine());
            Console.Write("ingrese tarifa: ");
            tarifa = double.Parse(Console.ReadLine());
            salario = horastrabajadas * tarifa;
            Console.WriteLine("El salario del trabajador es: " + salario);
            Console.ReadLine();
        }

        static void Ejercicio09()
        {
            double promedio, ca, cd, x, nota, acumuladasdesapro, acumuladasapro, acumuladas, promedioaprobadas, promediodesaprobadas;
            string resp;
            x = 1;
            ca = 0;
            cd = 0;
            acumuladas = 0;
            acumuladasapro = 0;
            acumuladasdesapro = 0;
            do
            {
                Console.Write(" Introduce la nota: ");
                nota = int.Parse(Console.ReadLine());
                Console.Write(" ¿deseas ingresar otra nota ?: ");
                resp = Console.ReadLine();
                Console.WriteLine("");
                if (nota <= 10.5 && nota >= 0)
                {
                    cd = cd + 1;
                    acumuladasdesapro = acumuladasdesapro + nota;
                }
                else if (nota > 10.5 && nota < 20)
                {
                    ca = ca + 1;
                    acumuladasapro = acumuladasapro + nota;
                }

                acumuladas = acumuladas + nota;
                x = cd + ca;
                promedioaprobadas = Math.Round(acumuladasapro / ca, 1);
                promediodesaprobadas = Math.Round(acumuladasdesapro / cd, 1);
                promedio = Math.Round(acumuladas / x, 1);
            }
            while (resp == "si");

            Console.Clear();
            Console.WriteLine("la cantidad de notas desaprobadas es: " + cd);
            Console.WriteLine("la cantidad de notas aprobadas es: " + ca);
            Console.WriteLine("el promedio de las notas aprobadas es: " + promedioaprobadas);
            Console.WriteLine("el promedio de las notas desaprobadas es: " + promediodesaprobadas);
            Console.WriteLine("el promedio final es: " + promedio);
            Console.ReadLine();
        }

        static void Ejercicio10()
        {
            int numero, suma, residuo;
            suma = 0;
            Console.WriteLine("ingresar un numero");
            numero = int.Parse(Console.ReadLine());
            do
            {
                residuo = numero % 10;
                suma = suma + residuo;
                numero = (numero - (numero % 10)) / 10;
            }
            while (numero != 0);

            Console.WriteLine("");
            Console.WriteLine("la suma es de los digitos es: {0} ", suma);

            Console.ReadLine();
        }

        static void Ejercicio11()
        {
            double precio, numeroarticulos, precioventa, descuento, preciobruto, iva, totalpagar;
            Console.Write("ingrese el precio: ");
            precio = double.Parse(Console.ReadLine());
            Console.Write("ingrese numero de articulos: ");
            numeroarticulos = double.Parse(Console.ReadLine());
            precioventa = precio * numeroarticulos;
            iva = Math.Round(precioventa * 0.15, 2);
            preciobruto = precioventa + iva;
            if (preciobruto >= 50)
            {
                descuento = Math.Round((preciobruto * 5) / 100, 2);
            }
            else
            {
                descuento = 0;
            }

            totalpagar = preciobruto - descuento;
            Console.WriteLine(" ");
            Console.WriteLine(" Datos de la factura ");
            Console.WriteLine(" ");
            Console.WriteLine(" Precio de venta : " + precioventa);
            Console.WriteLine(" Impuesto sobre el valor añadido (IVA) es: " + iva);
            Console.WriteLine(" Precio bruto es : " + preciobruto);
            Console.WriteLine(" Descuento es : " + descuento);
            Console.WriteLine(" Total a pagar: " + totalpagar);
            Console.ReadLine();
        }

        static void Ejercicio12()
        {
            int x, numero, positivos, negativos, pares, impares;
            pares = 0;
            impares = 0;
            positivos = 0;
            negativos = 0;
            for (x = 1; x <= 50; x = x + 1)
            {
                Console.Write("ingrese {0}° numero: ", x);
                numero = int.Parse(Console.ReadLine());
                if (numero % 2 == 0)
                {
                    pares = pares + 1;
                }
                else
                {
                    impares = impares + 1;
                }

                if (numero > 0)
                {
                    positivos = positivos + 1;
                }
                else
                {
                    negativos = negativos + 1;
                }
            }

            Console.WriteLine(" ");
            Console.WriteLine("la cantidad de numeros pares es: " + pares);
            Console.WriteLine("la cantidad de numeros impares es: " + impares);
            Console.WriteLine("la cantidad de numeros negativos es: " + negativos);
            Console.WriteLine("la cantidad de numeros positivos es: " + positivos);
            Console.ReadLine();
            Console.ReadLine();
        }

        static void Ejercicio13()
        {
            int numero, factorial, i;
            Console.Write("ingresar numero: ");
            numero = int.Parse(Console.ReadLine());
            factorial = 1;
            for (i = 1; i <= numero; i++)
            {
                factorial = factorial * i;
            }

            Console.WriteLine("");
            Console.WriteLine("Factorial: ");
            Console.WriteLine(" {0} ! = {1} ", numero, factorial);
            Console.ReadLine();
        }

        static void Ejercicio14()
        {
            double suma, media, x, numero;
            suma = 0;
            for (x = 1; x <= 100; x = x + 1)
            {
                Console.Write("ingrese {0}° numero: ", x);
                numero = double.Parse(Console.ReadLine());
                suma = suma + numero;
            }

            media = Math.Round(suma / 100, 2);
            Console.WriteLine("");
            Console.WriteLine("la media de los 100 numero ingresados es: " + media);
            Console.ReadLine();
        }

        static void Ejercicio15()
        {
            int suma, producto, x;
            suma = 0;
            producto = 1;
            for (x = 20; x <= 30; x = x + 2)
            {
                suma = suma + x;
                producto = producto * x;
            }

            Console.WriteLine("Rango : numeros pares del 20 al 30");
            Console.WriteLine("");
            Console.WriteLine("La suma es: " + suma);
            Console.WriteLine("El producto es: " + producto);
            Console.ReadLine();
        }

        static void Ejercicio16()
        {
            string caracter;
            int x;
            x = 1;
            do
            {
                Console.WriteLine("ingrese caracter");
                caracter = Console.ReadLine();
                if (caracter.Equals("a") || (caracter.Equals("e")) || (caracter.Equals("i")) || (caracter.Equals("o")) || (caracter.Equals("u")))
                {
                    x = 0;
                }
            }
            while (x == 1);

            Console.WriteLine("");
            Console.WriteLine("La primera vocal ingresada fue: " + caracter);
            Console.ReadLine();
        }

        static void Ejercicio17()
        {
            double numero, pf;
            Console.WriteLine("ingrese un numero");
            numero = double.Parse(Console.ReadLine());
            pf = Math.Truncate(numero);
            if (numero == pf)
            {
                Console.WriteLine("no tiene parte fraccionaria");
            }
            else
            {
                Console.WriteLine("tiene parte fraccionaria");
            }
            Console.ReadLine();
        }

        static void Ejercicio18()
        {
            Console.Title = "soluciones de la ecuacion cuadratica";
            double coefA, coefB, coefC, disc, s1, s2, s3, raiz1, raiz2, raizima1, raizima2;

            Console.WriteLine("dada la ecuacion aX2 + bx + c = 0 ingresar los coeficientes a, b,c para calcular las posibles valores de X");
            Console.WriteLine();
            Console.WriteLine("ingrese el coeficiente a");
            coefA = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el coeficiente b");
            coefB = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el coeficiente c");
            coefC = double.Parse(Console.ReadLine());
            disc = (Math.Pow(coefB, 2) - 4 * coefA * coefC);
            if (coefA == 0)
            {
                Console.WriteLine("esta no es una ecuacion cuadratica coeficiente 'a' debe ser diferente de 0");
            }
            else if (disc > 0)
            {
                s1 = Math.Round((-coefB + Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                s2 = Math.Round((-coefB - Math.Pow(disc, 0.5)) / (2 * coefA), 2);

                Console.WriteLine(" el discriminante es positivo y se han obtenido las siguientes soluciones: x1 = {0} y x2 = {1}", s1, s2);
            }
            else if (disc == 0)
            {
                s3 = Math.Round((-coefB / (2 * coefA)), 2);
                Console.WriteLine(" el discriminante es 0 se obtiene la siguiente solucion: s = {0}", s3);
            }
            else if ((4 * coefA * coefC) > (Math.Pow(coefB, 2)))
            {
                raiz1 = Math.Round(-coefB / (2 * coefA), 3);
                raizima1 = Math.Round(Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB, 2)) / (2 * coefA), 4);
                raiz2 = Math.Round(-coefB / (2 * coefA), 3);
                raizima2 = Math.Round(-Math.Sqrt((4 * coefA * coefC) - Math.Pow(coefB, 2)) / (2 * coefA), 4);
                Console.WriteLine(" discrimiante es {0} se obtienen las siguientes raices imaginarias:x1 = {1}+i ({2}) , x2= {3}+i({4})", disc, raiz1, raizima1, raiz2, raizima2);
            }

            Console.ReadLine();
        }

        static void Ejercicio19()
        {
            double num1, num2, c, suma, resta, multiplicacion, division;
            c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO N° {0} :", c);
                Console.Write("ingrese primer numero: ");
                num1 = double.Parse(Console.ReadLine());
                Console.Write("ingrese segundo numero: ");
                num2 = double.Parse(Console.ReadLine());
                suma = num1 + num2;
                resta = num1 - num2;
                multiplicacion = num1 * num2;
                division = Math.Round(num1 / num2, 2);
                Console.WriteLine("");
                Console.WriteLine("La suma es: " + suma);
                Console.WriteLine("La resta es : " + resta);
                Console.WriteLine("La multiplicacion es: " + multiplicacion);
                Console.WriteLine("La division es: " + division);
                Console.WriteLine(" ");
            }
            while (c <= 9);

            Console.WriteLine("final del proceso");
            Console.ReadLine();
        }

        static void Ejercicio20()
        {
            double numero, c, cubo, raizcuadrada;
            c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO N° {0}:", c);
                Console.Write("ingrese un numero: ");
                numero = double.Parse(Console.ReadLine());
                if (numero != 0)
                {
                    cubo = Math.Pow(numero, 3);
                    raizcuadrada = Math.Round(Math.Pow(numero, 0.5), 2);
                    Console.WriteLine("El cubo es: " + cubo);
                    Console.WriteLine("La raiz cuadrada es: " + raizcuadrada);
                    Console.WriteLine("");
                }
            }
            while (numero != 0);

            Console.WriteLine("");
            Console.WriteLine("FINAL DEL PROCESO");
            Console.ReadLine();
        }

        static void Ejercicio21()
        {
            double num1, num2, c, suma, resta, multiplicacion, division;
            c = 0;
            do
            {
                c = c + 1;
                Console.WriteLine("PROCESO N° {0}:", c);
                Console.Write("ingrese primer numero: ");
                num1 = double.Parse(Console.ReadLine());
                if (num1 != 0)
                {
                    Console.Write("ingrese segundo numero: ");
                    num2 = double.Parse(Console.ReadLine());
                    suma = num1 + num2;
                    resta = num1 - num2;
                    multiplicacion = num1 * num2;
                    division = Math.Round(num1 / num2, 2);
                    Console.WriteLine("");
                    Console.WriteLine("La suma es: " + suma);
                    Console.WriteLine("La resta es : " + resta);
                    Console.WriteLine("La multiplicacion es: " + multiplicacion);
                    Console.WriteLine("La division es: " + division);
                    Console.WriteLine(" ");
                }
            }
            while (num1 != 0);

            Console.WriteLine(" ");
            Console.WriteLine("FINAL DEL PROCESO");
            Console.ReadLine();
        }

        static void Ejercicio22()
        {
            double ladoa, ladob, ladoc, sm, areatriangulo;
            Console.Write("ingrese lado A: ");
            ladoa = double.Parse(Console.ReadLine());
            Console.Write("ingrese lado B: ");
            ladob = double.Parse(Console.ReadLine());
            Console.Write("ingrese lado C: ");
            ladoc = double.Parse(Console.ReadLine());
            sm = (ladoa + ladob + ladoc) / 2;
            areatriangulo = Math.Round(Math.Pow(sm * (sm - ladoa) * sm * (sm - ladob) * sm * (sm - ladoc), 0.5), 2);
            Console.WriteLine("El area del triangulo es: " + areatriangulo);
            Console.ReadLine();
        }

        static void Ejercicio23()
        {
            double catetoa, catetob, hipotenusa;
            Console.Write("Ingrese primer cateto: ");
            catetoa = double.Parse(Console.ReadLine());
            Console.Write("Ingrese segundo cateto: ");
            catetob = double.Parse(Console.ReadLine());
            hipotenusa = Math.Round(Math.Pow(Math.Pow(catetoa, 2) + Math.Pow(catetob, 2), 0.5), 2);
            Console.WriteLine("");
            Console.WriteLine("La hipotenusa es: {0}", hipotenusa);
            Console.ReadLine();
        }

        static void Ejercicio24()
        {
            double pi, radio, area, volumen, longitud;
            pi = 3.14;
            Console.Write("Ingrese el radio de la circunferencia: ");
            radio = int.Parse(Console.ReadLine());
            longitud = 2 * pi * radio;
            area = Math.Round(pi * Math.Pow(radio, 2), 2);
            volumen = Math.Round((4 / 3) * pi * Math.Pow(radio, 3), 2);
            Console.WriteLine("");
            Console.WriteLine("Longitud de la circunferencia: " + longitud);
            Console.WriteLine("Area de la circunferencia: " + area);
            Console.WriteLine("Volumen de la circunferencia: " + volumen);
            Console.ReadLine();
        }

        static void Ejercicio25()
        {
            double consumo, descuento, total, c;
            c = 1;
            total = 0;
            do
            {
                c = c + 1;
                Console.Write("Ingrese {0}° consumo: ", c - 1);
                consumo = double.Parse(Console.ReadLine());
                if (consumo > 130)
                {
                    descuento = consumo * 0.15;
                }
                else
                {
                    descuento = 0;
                }

                consumo = consumo - descuento;
                total = total + consumo;
            }
            while (c <= 130);

            Console.WriteLine("");
            Console.WriteLine("El total de los consumos es: " + total);
            Console.WriteLine("FIN DEL PROCESO");
            Console.ReadLine();
        }

        static void Ejercicio26()
        {
            int numero, suma, x;
            suma = 0;
            Console.Write("Ingrese el numero enesimo: ");
            numero = int.Parse(Console.ReadLine());
            if (numero < 8)
            {
                Console.WriteLine("");
                Console.WriteLine("Error el numero ingresado es menor a 8");
            }
            else
            {
                for (x = 8; x <= numero; x = x + 1)
                {
                    suma = suma + x;
                }

                Console.WriteLine("");
                Console.WriteLine("La suma de la serie de rango 8 hasta {0}, con un incremento de 1 es: {1}", numero, suma);
            }

            Console.ReadLine();
        }

        static void Ejercicio27()
        {
            double caja, egreso, cont, totalegresos, restocaja;
            totalegresos = 0;
            caja = 371;
            cont = 0;
            do
            {
                cont = cont + 1;
                Console.Write("Ingrese {0} egreso: ", cont);
                egreso = double.Parse(Console.ReadLine());
                totalegresos = totalegresos + egreso;
                restocaja = caja - totalegresos;
            }
            while (egreso != -1);

            Console.WriteLine("");
            Console.WriteLine("El total de egresos es: {0}", totalegresos + 1);
            Console.WriteLine("Lo sobrante en caja es: {0}", restocaja - 1);

            Console.ReadLine();
        }

        static void Ejercicio28()
        {
            double nota1, nota2, promedio;
            Console.Write("ingrese primera nota: ");
            nota1 = double.Parse(Console.ReadLine());
            Console.Write("ingrese seunda nota: ");
            nota2 = double.Parse(Console.ReadLine());
            promedio = (nota1 + nota2) / 2;
            if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
            {
                if (promedio >= 10.5 && promedio <= 20)
                {
                    Console.WriteLine("");
                    Console.WriteLine("Promedio: " + promedio);
                    Console.WriteLine("aprobado");
                }
                else
                {
                    Console.WriteLine("");
                    Console.WriteLine("Promedio: " + promedio);
                    Console.WriteLine("desaprobado");
                }
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("EROR ... Las notas ingresadas no se encuentran en la escala vigesimal (0-20)");
            }

            Console.ReadLine();
        }

        static void Ejercicio29()
        {
            string deporte;
            int vole, fut, aje, basq, c;
            vole = 0;
            fut = 0;
            aje = 0;
            basq = 0;
            c = 1;
            Console.WriteLine("LOS DEPORTES A INGRESAR PUEDEN SER FUTBOL, BASQUET, VOLEY Y AJEDREZ");
            do
            {
                c = c + 1;
                Console.Write("Ingrese deporte del {0}e alumno : ", c - 1);
                deporte = Console.ReadLine();
                if (deporte == "voley")
                {
                    vole = vole + 1;
                }
                else if (deporte == "futbol")
                {
                    fut = fut + 1;
                }
                else if (deporte == "basquet")
                {
                    basq = basq + 1;
                }
                else if (deporte == "ajedrez")
                {
                    aje = aje + 1;
                }
                else
                {
                    Console.WriteLine("error deporte no valido");
                }
            }
            while (c <= 10);

            Console.WriteLine("");
            Console.WriteLine("cantidad de voley: " + vole);
            Console.WriteLine("cantidad de futbol: " + fut);
            Console.WriteLine("cantidad de basquet: " + basq);
            Console.WriteLine("cantidad de ajedrez: " + aje);
            Console.ReadLine();
        }

        static void Ejercicio30()
        {
            string c1, c2, c3, c4, c5;
            //la clave correcta es c1"tienes" c2"que ser" c3"invitado" c4"para" c5"ingresar"

            Console.Write("ingrese primera clave: ");
            c1 = Console.ReadLine();
            if (c1 != "tienes")
            {
                Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            }
            else
            {
                Console.Write("ingrese segunda clave: ");
                c2 = Console.ReadLine();
                if (c2 != "que ser")
                {
                    Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                }
                else
                {
                    Console.Write("ingrese tercera clave: ");
                    c3 = Console.ReadLine();
                    if (c3 != "invitado")
                    {
                        Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                    }
                    else
                    {
                        Console.Write("ingrese cuarta clave: ");
                        c4 = Console.ReadLine();
                        if (c4 != "para")
                        {
                            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                        }
                        else
                        {
                            Console.Write("ingrese quinta clave: ");
                            c5 = Console.ReadLine();
                            if (c5 != "ingresar")
                            {
                                Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                            }
                            else
                            {
                                Console.WriteLine("");
                                Console.WriteLine("BIENVENIDO A LA FIESTA");
                            }
                        }
                    }
                }
            }

            Console.ReadLine();
        }
    }
}