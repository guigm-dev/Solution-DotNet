namespace Repositorio
{
    using Cadastro;

    public class ClienteRepositorio
    {
        //Propriedade(s)
        public List<Cadastro.Cliente> clientes = new List<Cadastro.Cliente>();

        //Método(s) construtor(es)
        //...

        //Método(s)
        public void ImprimirCliente(Cliente cliente)
        {
            Console.WriteLine("------------------------------");
            Console.WriteLine("ID:................ " + cliente.Id);
            Console.WriteLine("Nome:.............. " + cliente.Nome);
            Console.WriteLine("Data de Nascimento: " + cliente.DataNascimento);
            Console.WriteLine("Data de Cadastro:.. " + cliente.DataCadastro);
            Console.WriteLine("Desconto:.......... " + cliente.Desconto.ToString("0.00"));
            Console.WriteLine("------------------------------");
        }

        public void CadastrarCliente()
        {
            Console.Clear();

            var cliente = new Cliente();
            cliente.Id = clientes.Count + 1;

            Console.Write("Nome do cliente: ");
            var nome = Console.ReadLine();
            cliente.Nome = nome;
            Console.Write(Environment.NewLine);

            Console.Write("Data de nascimento do cliente: ");
            var dataNascimento = DateOnly.Parse(Console.ReadLine());
            cliente.DataNascimento = dataNascimento;
            Console.Write(Environment.NewLine);

            Console.Write("Data de cadastro do cliente: " + DateTime.Now);
            var dataCadastro = DateTime.Now;
            cliente.DataCadastro = dataCadastro;
            Console.Write(Environment.NewLine);

            Console.Write("Desconto para o cliente: ");
            var desconto = decimal.Parse(Console.ReadLine());
            cliente.Desconto = desconto;
            Console.Write(Environment.NewLine);

            clientes.Add(cliente);

            Console.WriteLine("Cliente cadastrado com sucesso! [Enter]");
            ImprimirCliente(cliente);
            Console.ReadKey();
        }

        public void ExibirClientes()
        {
            Console.Clear();

            foreach (var cliente in clientes)
            {
                ImprimirCliente(cliente);
            }
            
            Console.ReadKey();
        }

        public void EditarCliente()
        {
            Console.Clear();

            Console.WriteLine("Informe o código do cliente: ");
            var codigo = Console.ReadLine();

            var cliente = clientes.FirstOrDefault(p => p.Id == int.Parse(codigo));

            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado! [Enter]");
                Console.ReadKey();
                return;
            }

            ImprimirCliente(cliente);

            Console.Write("Nome do cliente: ");
            var nome = Console.ReadLine();
            cliente.Nome = nome;
            Console.Write(Environment.NewLine);

            Console.Write("Data de nascimento do cliente: ");
            var dataNascimento = DateOnly.Parse(Console.ReadLine());
            cliente.DataNascimento = dataNascimento;
            Console.Write(Environment.NewLine);

            Console.Write("Desconto para o cliente: ");
            var desconto = decimal.Parse(Console.ReadLine());
            cliente.Desconto = desconto;
            Console.Write(Environment.NewLine);

            Console.WriteLine("Cliente alterado com sucesso! [Enter]");
            ImprimirCliente(cliente);
            Console.ReadKey();
        }

        public void ExcluirCliente()
        {
            Console.Clear();

            Console.WriteLine("Informe o código do cliente: ");
            var codigo = Console.ReadLine();

            var cliente = clientes.FirstOrDefault(p => p.Id == int.Parse(codigo));

            if (cliente == null)
            {
                Console.WriteLine("Cliente não encontrado! [Enter]");
                Console.ReadKey();
                return;
            }

            ImprimirCliente(cliente);

            clientes.Remove(cliente);
            Console.WriteLine("Cliente removido com sucesso! [Enter]");
            Console.ReadKey();
        }

        public void GravarDadosClientes()
        {
            var json = System.Text.Json.JsonSerializer.Serialize(clientes);
            File.WriteAllText("clientes.txt", json);
        }

        public void LerDadosClientes()
        {
            if (File.Exists("clientes.txt"))
            {
                var dados = File.ReadAllText("clientes.txt");
                var clientesArquivo = System.Text.Json.JsonSerializer.Deserialize<List<Cliente>>(dados);
                clientes.AddRange(clientesArquivo);
            }
        }
    }
}