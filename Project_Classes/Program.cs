//----------Uso da feature Top-Level-Statement que é empregada no .NET 6 em diante------------------------------
/*
Console.WriteLine("Hello world!");
*/
//--------------------------------------------------------------------------------------------------------------

//----------Não uso da feature Top-Level-Statement que não existia até o .NET 5---------------------------------

using System;
using Cadastro;

namespace Application
{
    public class Programa
    {
        //Propriedade(s)
        //...

        //Método construtor
        static void Main(string[] args)
        {
            //AulaClasses();
            //AulaPropriedadeSomenteLeitura();
            //AulaHeranca();
            //AulaClassesSeladas();
            //AulaClassesAbstratas();
            //AulaRecord();
            //AulaInterface();
            //AulaConversores();
            //AulaTrabalhandoComStrings();
            //AulaTrabalhandoComDatas();
            //AulaTrabalhandoComExcecoes();
            //AulaTrabalhandoComArquivos();
            AulaTrabalhandoComLinq();
        }

        //Método(s)
        private static void AulaClasses()
        {
            Console.WriteLine("Hello world!");

            var resultado = Cadastro.Calculus.SomarNumerosInteiros(2, 3);
            Console.WriteLine(resultado);

            var produto = new Cadastro.Produto();
            produto.Descricao = "Teclado";
            produto.SetId(1);
            produto.ImprimirDescricao();
            Console.WriteLine(produto.GetId());
        }

        private static void AulaPropriedadeSomenteLeitura()
        {
            var produto = new Cadastro.Produto();
            produto.Descricao = "Mouse";
            //produto.Estoque = 1;
            Console.WriteLine(produto.Estoque);
        }

        private static void AulaHeranca()
        {
            /*
            var pessoaFisica = new Cadastro.PessoaFisica();
            pessoaFisica.Cep = "02474-000";
            pessoaFisica.Cidade = "São Paulo";
            pessoaFisica.Endereco = "Rua Rido Roque, nº90";
            pessoaFisica.Id = 1;
            pessoaFisica.Cpf = "324.076.488-11";
            pessoaFisica.ImprimirDados();
            pessoaFisica.ImprimirCpf();
            */

            var funcionario = new Cadastro.Funcionario();
            funcionario.Cep = "02474-000";
            funcionario.Cidade = "São Paulo";
            funcionario.Endereco = "Rua Rido Roque, nº90";
            funcionario.Id = 1;
            funcionario.Cpf = "324.076.488-11";
            funcionario.Matricula = "9415946";
            funcionario.ImprimirDados();
            funcionario.ImprimirCpf();
            funcionario.ImprimirMatricula();
        }

        private static void AulaClassesSeladas()
        {
            /*
            var configuracao = new Cadastro.Configuracao();
            configuracao.Host = "localhost";
            */

            var configuracao = new Cadastro.Configuracao { Host = "localhost" };
            Console.WriteLine(configuracao.Host);
        }

        private static void AulaClassesAbstratas()
        {
            var cachorro = new Cadastro.Cachorro();
            cachorro.Nome = "Dog";
            cachorro.ImprimirDados();
        }

        private static void AulaRecord()
        {
            /*
            var curso1 = new Cadastro.Curso { Id = 1, Descricao = "Curso" };
            var curso2 = new Cadastro.Curso { Id = 1, Descricao = "Curso" };
            Console.WriteLine(curso1 == curso2);
            */

            /*
            var curso1 = new Cadastro.Curso { Id = 1, Descricao = "Curso" };
            var curso2 = new Cadastro.Curso { Id = 1, Descricao = "Curso" };
            Console.WriteLine(curso1.Equals(curso2));
            */

            /*
            var curso1 = new Cadastro.Curso(1, "Curso");
            var curso2 = new Cadastro.Curso(1, "Curso");
            curso1.Descricao = "Teste";
            */

            /*
            var curso1 = new Cadastro.CursoTeste { Id = 1, Descricao = "Curso" };
            var curso2 = curso1;
            curso2.Descricao = "TEST TEST";
            Console.WriteLine(curso1.Descricao);
            Console.WriteLine(curso2.Descricao);
            */

            /*
            var curso1 = new Cadastro.CursoTeste { Id = 1, Descricao = "Curso" };
            var curso2 = new Cadastro.CursoTeste { Id = curso1.Id, Descricao = "Novo Curso" };
            Console.WriteLine(curso1.Descricao);
            Console.WriteLine(curso2.Descricao);
            */

            var curso1 = new Cadastro.Curso(1, "Curso");
            var curso2 = curso1 with { Descricao = "Novo Curso" };
            Console.WriteLine(curso1.Descricao);
            Console.WriteLine(curso2.Descricao);
        }

        private static void AulaInterface()
        {
            var notificacaoCliente = new Cadastro.NotificacaoCliente();
            notificacaoCliente.Notificar();
            notificacaoCliente.NotificarOutros();

            //var interaceTeste = new Cadastro.INotificacao();

            Cadastro.INotificacao notificacao = new Cadastro.NotificacaoFuncionario();
            notificacao.Notificar();
            //notificacao.NotificarOutros();
        }

        private static void AulaConversores()
        {
            var conversores = new Conversores.Conversor();
            //conversores.ConvertAndParse();
            conversores.AulaTryParse();
        }

        private static void AulaTrabalhandoComStrings()
        {
            var trabalhandoComStrings = new Modulo10.TrabalhandoComStrings();
            //trabalhandoComStrings.ConverterParaLetrasMinusculas();
            //trabalhandoComStrings.ConverterParaLetrasMaiusculas();
            //trabalhandoComStrings.AulaSubstring();
            //trabalhandoComStrings.AulaRange();
            //trabalhandoComStrings.AulaContains();
            //trabalhandoComStrings.AulaTrim();
            //trabalhandoComStrings.AulaStartsWithEndsWith();
            //trabalhandoComStrings.AulaReplace();
            trabalhandoComStrings.AulaLength();
        }

        private static void AulaTrabalhandoComDatas()
        {
            var trabalhandoComDatas = new Modulo11.TrabalhandoComDatas();
            //trabalhandoComDatas.AulaDateTime();
            //trabalhandoComDatas.AulaSubtraindoDatas();
            //trabalhandoComDatas.AulaAdicionandoDiasMesesAnos();
            //trabalhandoComDatas.AulaAdicionandoHorasMinutosSegundos();
            //trabalhandoComDatas.AulaDiaDaSemana();
            //trabalhandoComDatas.AulaDateOnly();
            trabalhandoComDatas.AulaTimeOnly();

        }

        private static void AulaTrabalhandoComExcecoes()
        {
            var trabalhandoComExcecoes = new Modulo12.TrabalhandoComExcecoes();
            //trabalhandoComExcecoes.AulaGerandoException();
            trabalhandoComExcecoes.AulaTratandoException();
        }

        private static void AulaTrabalhandoComArquivos()
        {
            var trabalhandoComArquivos = new Modulo13.TrabalhandoComArquivos();
            //trabalhandoComArquivos.AulaCriandoArquivo();
            //trabalhandoComArquivos.AulaLendoArquivo();
            trabalhandoComArquivos.AulaExcluindoArquivo();
        }

        private static void AulaTrabalhandoComLinq()
        {
            var trabalhandoComLinq = new Modulo14.TrabalhandoComLinq();
            //trabalhandoComLinq.AulaWhere();
            //trabalhandoComLinq.AulaOrdenacao();
            //trabalhandoComLinq.AulaTake();
            //trabalhandoComLinq.AulaCount();
            //trabalhandoComLinq.AulaFirstEFirstOrDefault();
            trabalhandoComLinq.AulaOutrosMetodosLinq();
        }
    }
}

/*
namespace Cadastro
{
    public class Cliente
    {
        ...
    }
    public class Funcionario
    {
        ...
    }
}

namespace Financeiro
{
    public class ContasReceber
    {
        ...
    }
    public class Funcionario
    {
        ...
    }
}
*/
//--------------------------------------------------------------------------------------------------------------