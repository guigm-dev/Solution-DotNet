namespace Cadastro
{
    public static class Calculus
    {
        //Propriedade(s)
        // //...

        //Método construtor
        //...

        //Método(s)
        public static int SomarNumerosInteiros(int a, int b)
        {
            return a + b;
        }
    }

    public class Produto
    {
        //Propriedade(s)
        private int Id;
        public string? Descricao { get; set; }
        public int Estoque { get; }

        //Método construtor
        public Produto()
        {
            Estoque = 1;
        }

        //Método(s)
        public void ImprimirDescricao()
        {
            Console.WriteLine(GetId() + " - " + Descricao);
        }
        public void SetId(int id)
        {
            Id = id;
        }
        public int GetId()
        {
            return Id;
        }
    }

    public class Pessoa
    {
        //Propriedade(s)
        public int Id { get; set; }
        public string? Endereco { get; set; }
        public string? Cidade { get; set; }
        public string? Cep { get; set; }

        //Método construtor
        //...

        //Método(s)
        public void ImprimirDados()
        {
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Endereço: " + Endereco);
            Console.WriteLine("Cidade: " + Cidade);
            Console.WriteLine("CEP: " + Cep);
        }
    }

    public class PessoaFisica : Pessoa
    {
        //Propriedade(s)
        public string? Cpf { get; set; }

        //Método construtor
        //...

        //Método(s)
        public void ImprimirCpf()
        {
            Console.WriteLine("CPF: " + Cpf);
        }
    }

    public class Funcionario : PessoaFisica
    {
        //Propriedade(s)
        public string? Matricula { get; set; }

        //Método construtor
        //...

        //Método(s)
        public void ImprimirMatricula()
        {
            Console.WriteLine("Matrícula: " + Matricula);
        }
    }

    public class PessoaJuridica : Pessoa
    {
        //Propriedade(s)
        public string? Cnpj { get; set; }

        //Método construtor
        //...

        //Método(s)
        //...
    }

    public sealed class Configuracao
    {
        //Propriedade(s)
        public string? Host { get; set; }

        //Método construtor
        //...

        //Método(s)
        //...
    }

    public abstract class Animal
    {
        //Propriedade(s)
        public string? Nome { get; set; }

        //Método construtor
        //...

        //Método(s)
        public abstract string GetInformacoes();

        public void ImprimirDados()
        {
            Console.WriteLine("Nome do animal: " + Nome);
            Console.WriteLine("Informações do animal: " + GetInformacoes());
        }
    }

    public class Cachorro : Animal
    {
        //Propriedade(s)
        //...

        //Método construtor
        //...

        //Método(s)
        public override string GetInformacoes()
        {
            return "Cachorro é um bom amigo.";
        }
    }

    /*
    public class Curso
    {
        //Propriedade(s)
        public int Id { get; set; }
        public string? Descricao { get; set; }

        //Método construtor
        //...

        //Método(s)
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;

            if (obj is Curso curso) return Id == curso.Id && Descricao == curso.Descricao;

            return base.Equals(obj);
        }

        public static bool operator ==(Curso a, Curso b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(Curso a, Curso b)
        {
            return !(a == b);
        }
    }
    */

    /*
    public record Curso
    {
        //Propriedade(s)
        public int Id { get; set; }
        public string? Descricao { get; set; }

        //Método construtor
        //...

        //Método(s)
        //...
    }
    */

    public record Curso(int Id, string Descricao);

    public class CursoTeste
    {
        //Propriedade(s)
        public int Id { get; set; }
        public string? Descricao { get; set; }

        //Método construtor
        //...

        //Método(s)
        //...
    }

    public interface INotificacao
    {
        //Propriedade(s)
        string? Descricao { get; set; }

        //Método(s)
        void Notificar();
    }

    public class NotificacaoCliente : INotificacao
    {
        //Propriedade(s)
        public string? Descricao { get; set; }

        //Método construtor
        //...

        //Método(s)
        public void Notificar()
        {
            Console.WriteLine("Notificando cliente...");
        }

        public void NotificarOutros()
        {
            Console.WriteLine("Notificando outros...");
        }
    }

    public class NotificacaoFuncionario : INotificacao
    {
        //Propriedade(s)
        public string? Descricao { get; set; }

        //Método construtor
        //...

        //Método(s)
        public void Notificar()
        {
            Console.WriteLine("Notificando funcionário...");
        }
        
        public void NotificarOutros()
        {
            Console.WriteLine("Notificando outros...");
        }
    }
}