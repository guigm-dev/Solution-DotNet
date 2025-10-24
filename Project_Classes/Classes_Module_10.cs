namespace Modulo10
{
    public class TrabalhandoComStrings
    {
        //Propriedade(s)
        //...

        //Metódo construtor
        //...

        //Método(s)
        public void ConverterParaLetrasMinusculas()
        {
            Console.Write("Favor digitar alguma informação: ");
            var linha = Console.ReadLine();
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            Console.WriteLine(linha.ToLower());
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        public void ConverterParaLetrasMaiusculas()
        {
            Console.Write("Favor digitar alguma informação: ");
            var linha = Console.ReadLine();
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            Console.WriteLine(linha.ToUpper());
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        public void AulaSubstring()
        {
            Console.Write("Favor digitar alguma informação: ");
            var linha = Console.ReadLine();
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable IDE0057 // Use range operator
            Console.WriteLine(linha.Substring(0, 6));
#pragma warning restore IDE0057 // Use range operator
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        public void AulaRange()
        {
            string nomeArquivo = "aaaa_mm_dd_nomedoarquivo.ext";

            string ano = nomeArquivo[..4];
            Console.WriteLine(ano);

            string extensao = nomeArquivo[^3..];
            Console.WriteLine(extensao);

            string nome = nomeArquivo[11..^4];
            Console.WriteLine(nome);

            string apenasNome = nomeArquivo[..^4];
            Console.WriteLine(apenasNome);
        }

        public void AulaContains()
        {
            string nomeArquivo = "aaaa_mm_dd_nomedoarquivo.ext";
            if (nomeArquivo.Contains("nome"))
            {
                Console.WriteLine("Palavra encontrada");
            }
            else
            {
                Console.WriteLine("Palavra não encontrada");
            }
        }

        public void AulaTrim()
        {
            string teste = "***Guilher*me Gr*eco Me*ndes***";
            Console.WriteLine(teste);
            teste = teste.Trim('*');
            Console.WriteLine(teste);

            string teste1 = "***Guilher*me Gr*eco Me*ndes***";
            Console.WriteLine(teste1);
            teste1 = teste1.TrimStart('*');
            Console.WriteLine(teste1);

            string teste2 = "***Guilher*me Gr*eco Me*ndes***";
            Console.WriteLine(teste2);
            teste2 = teste2.TrimEnd('*');
            Console.WriteLine(teste2);
        }

        public void AulaStartsWithEndsWith()
        {
            string teste = "Curso Csharp";
            Console.WriteLine(teste);
            string teste1 = "urs";
            Console.WriteLine(teste1);
            Console.WriteLine(teste.StartsWith(teste1));
            Console.WriteLine(teste.EndsWith(teste1));
        }

        public void AulaReplace()
        {
            string teste = "Curso Csharp";
            Console.WriteLine(teste);
            Console.WriteLine(teste.Replace("Csharp", "C#"));
        }

        public void AulaLength()
        {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            string teste = Console.ReadLine();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            Console.WriteLine(teste);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            Console.WriteLine(teste.Length);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }
    }
}