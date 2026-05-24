string cedula, nombre;
int tipoEmpleado;
float horasTrabajadas, precioHora;
float salarioOrdinario, aumento = 0, salarioBruto;
float deduccionCCSS, salarioNeto;
char respuesta;

respuesta = 'S';

while (respuesta == 'S')
{
    Console.WriteLine("Digite la cedula:");
    cedula = Console.ReadLine();

    Console.WriteLine("Digite el nombre del empleado:");
    nombre = Console.ReadLine();

    Console.WriteLine("Digite el tipo de empleado:");
    Console.WriteLine("1- Operario");
    Console.WriteLine("2- Tecnico");
    Console.WriteLine("3- Profesional");
    tipoEmpleado = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite la cantidad de horas trabajadas:");
    horasTrabajadas = float.Parse(Console.ReadLine());

    Console.WriteLine("Digite el precio por hora:");
    precioHora = float.Parse(Console.ReadLine());

    salarioOrdinario = horasTrabajadas * precioHora;

    if (tipoEmpleado == 1)
    {
        aumento = salarioOrdinario * 0.15f;
    }
    else if (tipoEmpleado == 2)
    {
        aumento = salarioOrdinario * 0.10f;
    }
    else if (tipoEmpleado == 3)
    {
        aumento = salarioOrdinario * 0.05f;
    }

    salarioBruto = salarioOrdinario + aumento;
    deduccionCCSS = salarioBruto * 0.0917f;
    salarioNeto = salarioBruto - deduccionCCSS;

    Console.WriteLine("\nCedula: " + cedula);
    Console.WriteLine("Nombre Empleado: " + nombre);
    Console.WriteLine("Tipo Empleado: " + tipoEmpleado);
    Console.WriteLine("Salario por Hora: " + precioHora);
    Console.WriteLine("Cantidad de Horas: " + horasTrabajadas);
    Console.WriteLine("Salario Ordinario: " + salarioOrdinario);
    Console.WriteLine("Aumento: " + aumento);
    Console.WriteLine("Salario Bruto: " + salarioBruto);
    Console.WriteLine("Deduccion CCSS: " + deduccionCCSS);
    Console.WriteLine("Salario Neto: " + salarioNeto);

    Console.WriteLine("\nDesea ingresar otro empleado? (S/N)");
    respuesta = char.Parse(Console.ReadLine());
}