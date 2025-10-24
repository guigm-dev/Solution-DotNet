namespace Modulo12
{
    public class TrabalhandoComExcecoes
    {
        //Propriedade(s)
        //...

        //Método(s) construtor(es)
        //...

        //Método(s)
        public void AulaGerandoException()
        {
            while (true)
            {
                Console.Write("Informe um número: ");
#pragma warning disable CS8604 // Possible null reference argument.
                int? numero = int.Parse(Console.ReadLine());
#pragma warning restore CS8604 // Possible null reference argument.
                var resultado = 500 / numero;
                Console.WriteLine("Resultado: " + resultado);
            }
        }

        public void AulaTratandoException()
        {
            while (true)
            {
                try
                {
                    Console.Write("Informe um número: ");
#pragma warning disable CS8604 // Possible null reference argument.
                    int? numero = int.Parse(Console.ReadLine());
#pragma warning restore CS8604 // Possible null reference argument.
                    var resultado = 500 / numero;
                    Console.WriteLine("Resultado: " + resultado);
                }
                catch (DivideByZeroException exception)
                {
                    Console.WriteLine("Ocorreu um erro de divisão: " + exception.Message);
                    Console.WriteLine("Stack do erro: " + exception.StackTrace);
                }
                catch (Exception exception)
                {
                    Console.WriteLine("Ocorreu um erro: " + exception.Message);
                    Console.WriteLine("Stack do erro: " + exception.StackTrace);
                }
            }
        }
    }
}