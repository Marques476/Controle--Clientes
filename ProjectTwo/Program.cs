using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace ProjectTwo
{
    class Program
    {

        [System.Serializable]
        struct Cliente
        {
            public string Nome;
            public string Email;
            public string Telefone;
        }

        static List<Cliente> clientes = new List<Cliente>();

        enum Menu 
        {
            Listagem = 1,
            Adicionar = 2, 
            Remover = 3, 
            Sair = 4 
        }

        static void Main(string[] args)
        {
            Carregar();
            bool escolheuSair = false;

            while (!escolheuSair)
            {
                Console.WriteLine("Sistama de Clientes - Bem vindo");
                Console.WriteLine("Selecione uma opção:");
                Console.WriteLine("1 - Listagem de Clientes\n2 - Adicionar Clientes \n3 - Remover Clientes \n4 - Sair do programa");
                int intOp = int.Parse(Console.ReadLine());
                Menu opcao = (Menu)intOp;

                switch (opcao)
                {
                    case Menu.Listagem:
                        Listagem();
                        break;
                    case Menu.Adicionar:
                        Adicionar();
                        break;
                    case Menu.Remover:
                        Remover();
                        break;
                    case Menu.Sair:
                        escolheuSair = true;
                        break;
                }
                Console.Clear();
            }
        }
            static void Adicionar()
            {

                Cliente cliente = new Cliente();
                Console.WriteLine("Adicionando novo cliente...");
                Console.WriteLine("Digite o nome do cliente:");
                cliente.Nome = Console.ReadLine();
                Console.WriteLine("Digite o email do cliente:");
                cliente.Email = Console.ReadLine();
                Console.WriteLine("Digite o telefone do cliente:");
                cliente.Telefone = Console.ReadLine();

                clientes.Add(cliente);
                Salvar();

                Console.WriteLine("Cliente adicionado com sucesso! Aperte enter para sair!");
                Console.ReadLine();

            }

            static void Listagem()
            {

                if (clientes.Count > 0)
                {

                    Console.WriteLine("Listagem de Clientes:");
                    int i = 0;
                    foreach (Cliente cliente in clientes)
                    {
                        Console.WriteLine($"Nome: {cliente.Nome}\nEmail: {cliente.Email}\nTelefone: {cliente.Telefone}");
                        Console.WriteLine("-----------------------------");
                    i++;
                    }
                    Console.WriteLine($"Total de clientes: {i}");
                    Console.WriteLine("Aperte enter para sair!");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Nenhum cliente cadastrado. Aperte enter para sair!");
                    Console.ReadLine();
                }

            }
            static void Remover()
            {
                Listagem();
                Console.WriteLine("Digite o nome ID do cliente que deseja remover:");
                int id = int.Parse(Console.ReadLine());
                
                if(id >= 0 && id < clientes.Count)
                {
                    clientes.RemoveAt(id);
                    Salvar();
                    Console.WriteLine("Cliente removido com sucesso! Aperte enter para sair!");
                }
                else
                {
                    Console.WriteLine("ID inválido. Aperte enter para sair!");
                    Console.ReadLine();
            }


            }
            static void Salvar()
            {
                FileStream stream = new FileStream("clientes.dat", FileMode.OpenOrCreate);
                BinaryFormatter enconder = new BinaryFormatter();

                enconder.Serialize(stream, clientes);
                stream.Close();

            }

            static void Carregar()
            {

                FileStream stream = new FileStream("clientes.dat", FileMode.OpenOrCreate);

                try
                {
                    
                     BinaryFormatter enconder = new BinaryFormatter();

                     clientes = (List<Cliente>)enconder.Deserialize(stream);

                    if (clientes == null)
                    {
                       clientes = new List<Cliente>();
                    }

                    
                }
                catch (Exception ex)
                {

                    clientes = new List<Cliente>(); 

                }
                stream.Close();

            }


    }
}

