using System;
using System.Runtime.InteropServices;

class Program
{   
    public static void Main(string[] args)
    {
        //fase 1: introduccion
        Console.WriteLine("¿Cómo te llamas?");
        string nombre = Console.ReadLine(); // Guarda lo que el usuario escriba
        //fase 2: Guardar la especie de la mascota 
        Console.WriteLine($"Hola, {nombre}. ingresa la especie de tu mascota ");

        string especieMascota = Console.ReadLine().Trim().ToLower();

        switch (especieMascota)
        {
            case "perro":
            especieMascota = "perro";
            break;
            case "gato":
            especieMascota = "gato";
            break;
            case "conejo":
            especieMascota = "conejo";
            break;
            case "reptil":
            especieMascota = "reptil";
            break;
            default:
            Console.WriteLine("especie no reconocida");
            break;
        };

        //fase 3: evaluar la etapa de vida de la mascota solicitando la edad
        Console.WriteLine("Ingresa la edad de tu mascota:");
        int edadMascota = int.Parse(Console.ReadLine());

        string etapaVida = ""; 

        switch (edadMascota)
        {
            case <1:
            etapaVida = "cachorro";
            break;
            case >=1 and <=3:
            etapaVida = "joven";
            break;
            case >=4 and <=8:
            etapaVida = "adulto";
            break;
            case >8:
            etapaVida = "senior";
            break;
            default:
            Console.WriteLine("especie no reconocida");
            break;           
        }
        //imprimir la especie de la mascota, la edad y la etapa de vida
        Console.WriteLine($"Mascota: {especieMascota} | Edad: {edadMascota} | Etapa: {etapaVida}");
        //fase 4: evaluar si la mascota tiene las vacunas al dia
        Console.WriteLine("¿Tiene las vacunas al día? (si/no):");
        string respuesta = Console.ReadLine().Trim().ToLower();

        bool tieneVacunasAlDia = false;


        switch (respuesta)
        {
            case "si":
            case "sí":
            case "yes":
            tieneVacunasAlDia = true;
            break;

            case "no":
            tieneVacunasAlDia = false;
            break;

            default:
            Console.WriteLine("Respuesta no clara, se asumirá que NO tiene vacunas.");
            tieneVacunasAlDia = false;
            break;
        };

        string alertaVacuna = "";

            // REGLA: (Perro O Gato) Y (NO tiene vacunas)
        if ((especieMascota == "perro" || especieMascota == "gato") && !tieneVacunasAlDia)
            {
                alertaVacuna = "ALERTA: vacunación urgente requerida";
            }
            // REGLA: (Perro O Gato) Y (SÍ tiene vacunas)
            else if ((especieMascota == "perro" || especieMascota == "gato") && tieneVacunasAlDia)
            {
                alertaVacuna = "Vacunación al día";
            }
            else
            {
                alertaVacuna = "Esquema de vacunación no aplica";
            }

        Console.WriteLine(alertaVacuna);

        //costo base de la consulta
        Console.WriteLine("Ingrese el motivo de consulta (vacuna, revision, cirugia, urgencia):");
        string motivoConsulta = Console.ReadLine().Trim().ToLower();

        decimal costoBase = 0;

        switch (motivoConsulta)
            {
                case "vacuna":
                    costoBase = 35000m;
                    break;

                case "revision":
                    costoBase = 50000m;
                    break;

                case "cirugia":
                    costoBase = 280000m;
                    break;

                case "urgencia":
                    costoBase = 150000m;
                    break;

                default:
                    costoBase = 0m;
                    Console.WriteLine("Motivo no reconocido, el costo base será 0.");
                    break;
            }

        Console.WriteLine($"Motivo: {motivoConsulta} | Costo base:{costoBase:C}");
        
        //evaluar si el usuario es socio
        Console.WriteLine("¿eres socio? (si/no)");
        string respuestaSocio = Console.ReadLine().Trim().ToLower();

        bool esSocio = false;


        switch (respuestaSocio)
        {
            case "si":
            case "sí":
            case "yes":
            esSocio = true;
            break;

            case "no":
            esSocio = false;
            break;

            default:
            Console.WriteLine("Respuesta no clara, se asumirá que NO es socio.");
            esSocio = false;
            break;
        };

        // Solicitar y capturar el peso
        Console.WriteLine("Ingrese el peso de la mascota (kg):");
        double pesoMascota = double.Parse(Console.ReadLine());

        double porcentajeDescuento = 0.0;

        if ((esSocio == true))
        {
            if (pesoMascota > 25.0)
            {
                porcentajeDescuento = 15.0;
            }
            else
            {
                porcentajeDescuento = 10.0;
            }
        }
        else
        {
            porcentajeDescuento = 0.0; // Si no es socio, no hay descuento
        }

       decimal descuento = costoBase * (decimal)(porcentajeDescuento / 100);
        decimal costoFinal = costoBase - descuento;

        Console.WriteLine("###############################################################");
        Console.WriteLine($"Descuento: {porcentajeDescuento}%| Costo final: {costoFinal:C}");
        Console.WriteLine("###############################################################");

        string recomendacion = "";
        if (motivoConsulta == "cirugia")
        {
            if(etapaVida == "senior")
            {
                recomendacion = "Reposo absoluto por 10 días, control post-operatorio obligatorio";
            }
            else
            {
                recomendacion = "Reposo por 5 días, evitar ejercicio intenso";
            }
        }
        else if (motivoConsulta == "urgencia")
        {
            if (tieneVacunasAlDia == false)
            {
                recomendacion = "Atender urgencia y programar vacunación inmediata";
            }
            else
            {
                recomendacion = "Seguimiento en 48 horas";
            }
        }
        else
        {
            recomendacion = "Seguimiento en próxima consulta de rutina";
        }

        //reporte atencion veterinaria completa
        Console.WriteLine("=== Reporte de Atención Veterinaria ===");
        Console.WriteLine($"Nombre del cliente: {nombre}");
        Console.WriteLine($"Mascota: {especieMascota} | Edad: {edadMascota} | Etapa: {etapaVida}");
        Console.WriteLine($"Peso de la mascota: {pesoMascota}kg");
        Console.WriteLine($"Estado de vacunación: {alertaVacuna}");
        Console.WriteLine($"Motivo: {motivoConsulta} | Costo base: {costoBase:C}");
        Console.WriteLine($"Descuento: {porcentajeDescuento}% | Costo final: {costoFinal:C}");
        Console.WriteLine($"Recomendación: {recomendacion}");
    }

}