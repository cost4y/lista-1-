using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lista1_cost4y
{
    [DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Olá!");
            Console.Write("Aperte Enter para continuar");
            Console.ReadKey();

            Console.WriteLine("Exercício 1: Área do Retângulo");
            Console.WriteLine("Informe a base do retângulo: ");
            double base_ret = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe a altura do retângulo");
            double alt_ret = double.Parse(Console.ReadLine());
            double area_ret = base_ret * alt_ret;
            Console.WriteLine("Área do retângulo = " + area_ret);
            Console.WriteLine("Exercício 1 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 2: Área do quadrado");
            Console.WriteLine("Informe o lado do quadrado: ");
            double lado_quad = double.Parse(Console.ReadLine());
            double area_quad = Math.Pow(lado_quad,2);
            Console.WriteLine("Área do quadrado = " + area_quad);
            Console.WriteLine("Exercício 2 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 3: Encontrar a área do quadrado a partir do valor de sua diagonal");
            Console.WriteLine("Digite o valor da diagonal do quadrado: ");
            double diag_qua = double.Parse(Console.ReadLine());
            double lado_quad2 = diag_qua / Math.Sqrt(2);
            double area_quad2 = Math.Pow(lado_quad2, 2);
            Console.WriteLine("A área do quadrado é:" + area_quad2);
            Console.WriteLine("Exercício 3 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 4: Área do triângulo");
            Console.WriteLine("Digite o valor da base do triângulo: ");
            double base_trian = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite o valor da altura do triângulo: ");
            double h_trian = double.Parse(Console.ReadLine());
            double area_trian = base_trian * h_trian / (2);
            Console.WriteLine("A área do triângulo é:" + area_trian);
            Console.WriteLine("Exercício 4 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 5: Calcular a média de 4 valores");   
            Console.WriteLine("Informe o primeiro valor: ");
            double n1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o segundo valor: ");
            double n2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o terceiro valor: ");
            double n3 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o quarto valor: ");
            double n4 = double.Parse(Console.ReadLine());
            double media = (n1 + n2 + n3 + n4) / (4);
            Console.WriteLine("A média é: " + media);
            Console.WriteLine("Exercício 5 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 6: Encontrar a média geométrica entre 2 valores");
            Console.WriteLine("Informe o primeiro valor: ");
            double x1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o segundo valor: ");
            double x2 = double.Parse(Console.ReadLine());
            double mg = Math.Sqrt(x1) * Math.Sqrt(x2);
            Console.WriteLine("A média geométrica entre " + x1 + " e " + x2 + " é: " + mg);
            Console.WriteLine("Exercício 6 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 7: Converter milhas marítmas em quilômetros");
            Console.WriteLine("Forneca o valor em milhas marítmas: ");
            double milma = double.Parse(Console.ReadLine());
            const double km = 1.852;
            double kmma = milma * km;
            Console.WriteLine(milma + " milhas marítmas = " + kmma + " quilômetros.");
            Console.WriteLine("Exercício 7 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 8: Converter temperatura em Celsius para Fahrenheit");
            Console.WriteLine("Informe a temperatura em Celsius: ");
            double temp_c = double.Parse(Console.ReadLine());
            double temp_f = temp_c * 1.8 + 32;
            Console.WriteLine (temp_c+"º C"+ ", em Fahrenheit: " + temp_f);
            Console.WriteLine("Exercício 7 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("exercício 9: Calcular a área de um círculo a partir do valor do diâmetro: ");
            Console.WriteLine("Informe o diâmetro do círculo: ");
            double diam = double.Parse(Console.ReadLine());
            double raio = diam / 2;
            const double PI = 3.14159;
            double areac = PI * Math.Pow (raio,2);
            Console.WriteLine("a área do círculo é " + areac);
            Console.WriteLine("Exercício 9 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 10: Conversor de moedas (Dólar - Real)");
            Console.WriteLine("Cotação do Dolar (hoje): ");
            double dolar = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe a quantia que deseja converter: ");
            double qdolar = double.Parse(Console.ReadLine());
            double real = dolar * qdolar;
            Console.WriteLine("$" + qdolar + " está valendo " + "R$" + real + " hoje.");
            Console.WriteLine("Exercício 10 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 11: Potenciação");
            Console.WriteLine("Digite o valor da base da potência: ");
            double basex = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite o vaor da potência: ");
            double poty = double.Parse(Console.ReadLine());
            double xy = Math.Pow(basex, poty);
            Console.WriteLine(basex + "elevado a " + poty + " é " + xy + ".");
            Console.WriteLine("Exercício 11 finalizado.");
            Console.WriteLine("Pressione 'Enter' para continuar");
            Console.ReadKey();
            Console.WriteLine("////");

            Console.WriteLine("Exercício 12: Calcular o total de uma compra e informar o valor do troco");
            Console.WriteLine("Informe o valor do 1º produto: ");
            double prod1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o valor do 2º produto: ");
            double prod2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o valor do 3º produto: ");
            double prod3 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o valor do 4º produto: ");
            double prod4 = double.Parse(Console.ReadLine());
            Console.WriteLine("Informe o valor do 5º produto: ");
            double prod5 = double.Parse(Console.ReadLine());
            double total = prod1 + prod2 + prod3 + prod4 + prod5;
            Console.WriteLine("Valor total das compras: R$" + total);
            Console.WriteLine("Informe com qual quantia que deseja pagar");
            double pagamento = double.Parse(Console.ReadLine());
            double troco = pagamento - total;
            
            if (pagamento >= total)
            {
                Console.WriteLine("Troco: R${troco:F2}");
            }
            else
            {
                Console.WriteLine($"Faltam: R${Math.Abs(troco):F2}");
            }
            Console.WriteLine("Exercício 12 finalizado.");
            Console.WriteLine("Fim da atividade.");
        }
     
       
        private string GetDebuggerDisplay()
        {
            return ToString();
        }
    }

}
