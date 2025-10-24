namespace AppClientes
{
    using Repositorio;

    class Program
    {
        //Propriedade(s)
        static ClienteRepositorio clienteRepositorio = new ClienteRepositorio();

        //Método(s) construtor(es)
        static void Main(string[] args)
        {
            clienteRepositorio.LerDadosClientes();

            while (true)
            {
                Menu();
                Console.ReadKey();
            }
        }

        //Método(s)
        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("-------------------------");
            Console.WriteLine("Cadastro de Cliente");
            Console.WriteLine("-------------------------");
            Console.WriteLine("1 - Cadastrar Cliente");
            Console.WriteLine("2 - Exibir Clientes");
            Console.WriteLine("3 - Editar Cliente");
            Console.WriteLine("4 - Excluir Cliente");
            Console.WriteLine("5 - Sair");
            Console.WriteLine("-------------------------");
            EscolherOpcao();
        }

        static void EscolherOpcao()
        {
            Console.Write("Escolha uma opção: ");
            var opcao = Console.ReadLine();
            switch (int.Parse(opcao))
            {
                case 1:
                    {
                        clienteRepositorio.CadastrarCliente();
                        Menu();
                        break;
                    }
                case 2:
                    {
                        clienteRepositorio.ExibirClientes();
                        Menu();
                        break;
                    }
                case 3:
                    {
                        clienteRepositorio.EditarCliente();
                        Menu();
                        break;
                    }
                case 4:
                    {
                        clienteRepositorio.ExcluirCliente();
                        Menu();
                        break;
                    }
                case 5:
                    {
                        clienteRepositorio.GravarDadosClientes();
                        Environment.Exit(0);
                        break;
                    }
                default:
                    {
                        Console.Clear();
                        Console.WriteLine("Opção inválida!");
                        break;
                    }
            }
        }
    }
}