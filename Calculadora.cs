using System; // Importa a biblioteca padrão para entrada e saída (como Console).

public class Calculadora
{
    public static void Main()
    {
        // Variável booleana que controla se o programa deve continuar rodando ou parar.
        bool sair = false;

        // Enquanto o usuário não quiser sair, o loop continua.
        while (sair == false)
        {
            // Solicita o primeiro número ao usuário.
            Console.WriteLine("Numero 1: ");
            int numum = int.Parse(Console.ReadLine()); // Converte o texto digitado para número inteiro.

            // Pede qual operação o usuário deseja (ex: +, -, x, /).
            Console.WriteLine("Metodo: ");
            string metodo = Console.ReadLine();

            // Solicita o segundo número.
            Console.WriteLine("Numero 2: ");
            int numdois = int.Parse(Console.ReadLine());

            // Verifica qual operação foi digitada e chama a função correspondente.
            if (metodo == "-")
            {
                int resultado = Subtrair(numum, numdois);
                Console.WriteLine("Resultado: " + resultado);
            }
            else if (metodo == "x" || metodo == "*") // Aceita tanto "x" quanto "*"
            {
                int resultado = Multiplicar(numum, numdois);
                Console.WriteLine("Resultado: " + resultado);
            }
            else if (metodo == "+")
            {
                int resultado = Somar(numum, numdois);
                Console.WriteLine("Resultado: " + resultado);
            }
            else if (metodo == "/") // Corrigido: antes estava como "+"
            {
                int resultado = Dividir(numum, numdois);
                Console.WriteLine("Resultado: " + resultado);
            }
            else
            {
                // Caso o método digitado não seja nenhum dos esperados.
                Console.WriteLine("Expressão não identificada");
            }

            // Pergunta se o usuário deseja sair. Se ele digitar "sim", o loop acaba.
            Console.WriteLine("Quer sair? (sim/não)");
            string res = Console.ReadLine();

            // Verifica a resposta do usuário e atualiza a variável "sair".
            if (res == "sim" || res == "Sim")
            {
                sair = true;
            }
            else
            {
                sair = false;
            }
        }
    }

    // Função que soma dois números inteiros.
    static int Somar(int a, int b)
    {
        return a + b;
    }

    // Função que multiplica dois números inteiros.
    static int Multiplicar(int a, int b)
    {
        return a * b;
    }

    // Função que divide dois números inteiros.
    static int Dividir(int a, int b)
    {
        return a / b;
    }

    // Função que subtrai dois números inteiros.
    static int Subtrair(int a, int b)
    {
        return a - b;
    }
}