double altura, peso, imc;
Console.WriteLine("Massa Corporal");

Console.Write("Altura (m)..:");
altura = Convert.ToDouble(Console.ReadLine());
Console.Write("Peso (kg)...:");
peso = Convert.ToDouble(Console.ReadLine());

imc = peso / (altura * 2);

Console.WriteLine($"IMC: {imc} kg/m²");