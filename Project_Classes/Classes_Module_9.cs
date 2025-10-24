namespace Conversores
{
    public class Conversor
    {
        //Propriedade(s)
        //...

        //Método(s) construtor(es)
        //...

        //Método(s) comum(ns)
        public void ConvertAndParse()
        {
            //int numero = "1";
            //Console.WriteLine(numero);

            //int numero = int.Parse("1");
            //Console.WriteLine(numero);

            //int numero = Convert.ToInt32("1");
            //Console.WriteLine(numero);

            //int numero = int.Parse(null);
            //Console.WriteLine(numero);

            //int numero = Convert.ToInt32(null);
            //Console.WriteLine(numero);

            //bool verdadeiro = bool.Parse("verdadeiro");
            //Console.WriteLine(verdadeiro);

            //bool verdadeiro = bool.Parse("Verdadeiro");
            //Console.WriteLine(verdadeiro);

            //bool verdadeiro = bool.Parse("true");
            //Console.WriteLine(verdadeiro);

            bool verdadeiro = bool.Parse("True");
            Console.WriteLine(verdadeiro);
        }

        public void AulaTryParse()
        {
            var numero = "123456";

            //var numero = "abc";

            if (int.TryParse(numero, out int numeroConvertido))
            {
                Console.WriteLine("Conversão realizada com sucesso!");
            }

            Console.WriteLine(numeroConvertido);
        }
    }
}