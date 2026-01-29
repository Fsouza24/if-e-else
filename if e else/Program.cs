using System;

namespace aulaEstruturaCondicional
{

    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Verificar se o numero é impar ou par\n");
            Console.WriteLine("digite aqui o seu numero");
            int numeroSelecionado = int.Parse(Console.ReadLine());

            if (numeroSelecionado % 2 == 0)
            {
                Console.WriteLine(numeroSelecionado + " é numero é par");
            }
            else
            {
                Console.WriteLine(numeroSelecionado + " o numero é impar");
            }

                }
            }

        }

    }

}
