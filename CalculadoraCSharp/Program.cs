using CalculadoraCSharp;

public class Program
{
	public static void Main(string[] args)
	{
		Console.WriteLine("===============");
		Console.WriteLine("  CALCULADORA  ");
		Console.WriteLine("===============");

		Console.WriteLine("Digite o 1º número:");
		double num1 = double.Parse(Console.ReadLine());

		Console.WriteLine("Digite o 2º número:");
		double num2 = double.Parse(Console.ReadLine());

		Console.WriteLine("Selecione a operação {+ ; - ; / ; *}:");
		string operador = Console.ReadLine();

		Operacoes operacoes = new Operacoes();

		try
		{
			double resultado = operacoes.Calcular(num1, num2, operador);
			Console.WriteLine("Resultado: " + resultado);
		}catch (ArithmeticException e){
			Console.WriteLine("Erro: " + e.Message);
		}catch(ArgumentException e)
		{
			Console.WriteLine("Erro: " + e.Message);
		}
	}
}