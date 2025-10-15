/*using System;

class PERSONA
{
    double Peso;
    double Estatura;
    double Indice_De_Masa_Corporal;
    string EstadoNutricional;

    public void CalculoDeIMC()
    {
        // Pide los datos al usuario para poder calcular el IMC
        Console.WriteLine("Ingresa su peso en kg:(solamente el numero) ");
        Peso = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingresa su estatura en metros:(solamente el numero");
        Estatura = Convert.ToDouble(Console.ReadLine());
        // Validar que los números sean positivos ya que en el IMC no pueden salir numeros negativos
        if (Peso <= 0 || Estatura <= 0)
        {
            Console.WriteLine("Error: Solo se aceptan números positivos");
            return;
        }
        // Formula para calcular el IMC
        Indice_De_Masa_Corporal = Peso / (Estatura * Estatura);
        //Dependiendo del IMC sera lo que le aparecera al usuario en pantalla
        switch (Indice_De_Masa_Corporal)
        {
            case < 18.5:
                EstadoNutricional = $"Tu IMC es:{Indice_De_Masa_Corporal} asi que cuentas con un Peso Bajo";
                break;
            case < 25:
                EstadoNutricional = $"Tu IMC es:{Indice_De_Masa_Corporal} asi que cuentas con un Peso Normal";
                break;
            case < 30:
                EstadoNutricional = $"Tu IMC es:{Indice_De_Masa_Corporal} asi que cuentas con Sobrepeso";
                break;
            case < 40:
                EstadoNutricional = $"Tu IMC es:{Indice_De_Masa_Corporal} asi que cuentas con Obesidad";
                break;
            case > 40:
                EstadoNutricional = $"Tu IMC es:{Indice_De_Masa_Corporal} asi que cuentas con Obesidad extrema";
                break;
            default:
                Console.WriteLine("Favor de ingresar bien los numeros");
                break;
        }
        // Nos muestra el resultado
        Console.WriteLine($"\n{EstadoNutricional}");
    }
        class Program
        {
            static void Main(string[] args)
            {
                // Crear instancia y ejecutar el método
                PERSONA persona = new PERSONA();
                persona.CalculoDeIMC();
            }
        }
    
}*/
using IMC.Model;

Console.WriteLine("Aplicación que calcula el indice de masa corporal de una persona\n");

decimal peso =
    ReadDecimal("Proporcion el peso en kilogramos de la persona: ");

decimal estatura =
    ReadDecimal("Proporcion la estatura en metros de la persona: ");

decimal imc = IndiceDeMasaCorporalLib.IndiceDeMasaCorporal(peso, estatura);

Console.WriteLine(
    $"El índice de masa coporal de la persona es: {imc:G6}");
Console.WriteLine(
    $"El estado nutricional de la persona es: {IndiceDeMasaCorporalLib.DeterminaEstadoNutricional(imc)}");

Console.WriteLine();

static decimal ReadDecimal(string indicacion)
{
    Console.Write(indicacion);
    var entradaComoTexto = Console.ReadLine();
    return Convert.ToDecimal(entradaComoTexto);
}