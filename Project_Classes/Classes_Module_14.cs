namespace Modulo14
{
    public class TrabalhandoComLinq
    {
        //Propriedade(s)
        //...

        //Método(s) construtor(es)
        //...

        //Método(s)
        public void AulaWhere()
        {
            //string nomeCompleto = "Guilherme Greco Mendes";

            //Sintax de método do LINQ
            //Jeito 1:
            /*var resultado = nomeCompleto.Where(p => p == 'e');
            foreach (var letra in resultado)
            {
                Console.WriteLine(letra);
            }*/

            //Jeito 2:
            /*Func<char, bool> filtro = c => c == 'e';
            var resultado = nomeCompleto.Where(filtro);
            foreach (var letra in resultado)
            {
                Console.WriteLine(letra);
            }*/

            //Sintax de consulta do LINQ
            /*var resultado = from c in nomeCompleto where c == 'e' select c;
            foreach (var letra in resultado)
            {
                Console.WriteLine(letra);
            }*/

            var numeros = new int[] { 10, 6, 5, 50, 15, 2 };
            var resultado = numeros.Where(p => p >= 10);
            foreach (var n in resultado)
            {
                Console.WriteLine(n);
            }
        }

        public void AulaOrdenacao()
        {
            var numeros = new int[] { 10, 6, 5, 50, 15, 2 };
            Console.WriteLine("----------------------------------------------------------");
            foreach (var numero in numeros)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine("----------------------------------------------------------");

            var resultado1 = numeros.OrderBy(p => p);
            Console.WriteLine("----------------------------------------------------------");
            foreach (var numero in numeros)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("----------------------------------------------------------");
            foreach (var numero in resultado1)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine("----------------------------------------------------------");

            var resultado2 = numeros.OrderByDescending(p => p);
            Console.WriteLine("----------------------------------------------------------");
            foreach (var numero in numeros)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("----------------------------------------------------------");
            foreach (var numero in resultado2)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine("----------------------------------------------------------");



            var nomes = new string[] { "Guilerme", "Biel", "Isa", "Rorinha" };
            Console.WriteLine("----------------------------------------------------------");
            foreach (var nome in nomes)
            {
                Console.WriteLine(nome);
            }
            Console.WriteLine("----------------------------------------------------------");

            var resultado3 = nomes.OrderBy(p => p);
            Console.WriteLine("----------------------------------------------------------");
            foreach (var nome in nomes)
            {
                Console.WriteLine(nome);
            }
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("----------------------------------------------------------");
            foreach (var nome in resultado3)
            {
                Console.WriteLine(nome);
            }
            Console.WriteLine("----------------------------------------------------------");

            var resultado4 = nomes.OrderByDescending(p => p);
            Console.WriteLine("----------------------------------------------------------");
            foreach (var nome in nomes)
            {
                Console.WriteLine(nome);
            }
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("----------------------------------------------------------");
            foreach (var nome in resultado4)
            {
                Console.WriteLine(nome);
            }
            Console.WriteLine("----------------------------------------------------------");
        }

        public void AulaTake()
        {
            var numeros = new int[] { 10, 6, 5, 50, 15, 2 };
            //var resultado = numeros.Take(3);
            //var resultado = numeros.Take(3).OrderBy(p => p);
            var resultado = numeros.Where(p => p > 10).Take(3).OrderBy(p => p);
            foreach (var numero in resultado)
            {
                Console.WriteLine(numero);
            }
        }

        public void AulaCount()
        {
            var numeros = new int[] { 10, 6, 5, 50, 15, 2 };
            //var resultado = numeros.Count();
            var resultado = numeros.Count(p => p > 10);
            Console.WriteLine(resultado);
        }

        public void AulaFirstEFirstOrDefault()
        {
            var numeros = new int[] { 10, 6, 5, 50, 15, 2 };
            //var resultado = numeros.First();
            //var resultado = numeros.First(p=>p>100);
            //var resultado = numeros.FirstOrDefault();
            var resultado = numeros.FirstOrDefault(p => p > 100, -99);
            Console.WriteLine(resultado);
        }

        public void AulaOutrosMetodosLinq()
        {
            var numeros = new int[] { 10, 6, 5, 50, 15, 2, 15, 2 };

            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("Média da lista = " + numeros.Average());
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine("----------------------------------------------------");
            var resultado = numeros.Distinct();
            foreach (var numero in resultado)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine("----------------------------------------------------");
            //Console.WriteLine(numeros.Single());
            Console.WriteLine(numeros.Single(p => p > 40));
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine("----------------------------------------------------");
            //Console.WriteLine(numeros.SingleOrDefault());
            Console.WriteLine(numeros.SingleOrDefault(p => p > 50, -1));
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine(numeros.Min());
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine(numeros.Max());
            Console.WriteLine("----------------------------------------------------");
        }
    }
}