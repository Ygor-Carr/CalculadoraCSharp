using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraCSharp
{
	public class Operacoes
	{
		public Operacoes() { }

		public double Calcular(double x, double y, string operador)
		{
			double resultado;
			switch (operador)
			{
				case "+":
					resultado = x + y;
					break;
				case "-":
					resultado = x - y;
					break;
				case "*":
					resultado = x * y;
					break;
				case "/":
					if (y == 0)
					{
						throw new ArithmeticException("Não é possível dividir por zero.");
					}
					resultado = x / y;
					break;
				default:
					throw new ArgumentException("Operador inválido: " + operador);
			}

			return resultado;
		}
	}
}
