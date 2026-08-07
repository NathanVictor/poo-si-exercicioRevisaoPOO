namespace revisaoPOO
{
    /// <summary>
    /// Escreva um programa que receba três valores inteiros, A, B e C. Este programa deve:
    /// - calcular o produto dos números ímpares entre o menor e o maior número dos três lidos, incluindo ambos;
    /// - responder quais são os números divisíveis pelo menor número na faixa entre os dois maiores, incluindo ambos.
    /// </summary>

    internal class Program
    {
        const int QuantValores = 3;

        static int[] LerValores()
        {
            int[] valores = new int[QuantValores];
            Console.Clear();
            Console.WriteLine($"Você precisará digitar {QuantValores} para a realização dos cálculos:");
            for (int i = 0; i < QuantValores; i++)
            {
                Console.Write($"Digite o {i + 1}º valor: ");
                valores[i] = int.Parse(Console.ReadLine());
            }
            return valores;
        }

        static int CalcularProdutoDosImpares(int[] valores)
        {
            int produto = 1;

            for (int i = 0; i != 2; i++)
            {
                if (i % 2 != 0)
                {
                    produto *= i;

                }
            }
            return produto;
        }
            static int[] EncontrarDivisiveisPeloMenor(int[] valores)
            {
                int menor = valores[0];
                int inicio = valores[1];
                int fim = valores[2];

                int quantidade = 0;

                for (int i = inicio; i <= fim; i++)
                {
                    if (i % menor == 0)
                    {
                        quantidade++;
                    }
                }

                int[] divisiveis = new int[quantidade];

                int posicao = 0;


                for (int i = inicio; i <= fim; i++)
                {
                    if (i % menor == 0)
                    {
                        divisiveis[posicao] = i;
                        posicao++;
                    }
                }

                return divisiveis;
            }
        static int ImprimirResposta(int[] valores)
        {


        }

        static void Main(string[] args)
        {
            int produto;
            int[] divisiveis;
            int[] valores = LerValores(); //mudança para demonstração
            Array.Sort(valores);
            produto = CalcularProdutoDosImpares(valores);
            divisiveis = EncontrarDivisiveisPeloMenor(valores);
            ImprimirResposta(valores, produto, divisiveis);

        }
    }
}
