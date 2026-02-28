using CrudCliente.Entities;
using CrudCliente.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Azure.Core.HttpHeader;

namespace CrudCliente.Controllers
{
    public class ClienteController
    {
        public void CadastrarCliente()
        {
            var cliente = new Cliente();
            Console.WriteLine("Cadastro de Cliente: ");
            Console.Write("Nome...........: ");
            cliente.Nome = Console.ReadLine();

            Console.Write("Email...........: ");
            cliente.Email = Console.ReadLine();

            Console.Write("Telefone...........: ");
            cliente.Telefone = Console.ReadLine();

            var clienteRepository = new ClienteRepository(); // instanciando a classe de repositorio de cliente
            try
            {
                clienteRepository.Inserir(cliente);
                Console.WriteLine("Cliente Cadastrado com Sucesso!");
            }
            catch(Exception e)
            {
                Console.WriteLine("Erro ao cadastrar Cliente!");
            }

        }

        public void ConsultarTodosClientes()
        {
            var clienteRepositorio = new ClienteRepository();
            var clientes = clienteRepositorio.Consultar();

            Console.WriteLine("IMPRIMINDO CLIENTE");
            foreach (var cliente in clientes)
            {
                Console.WriteLine($"ID do cliente............: {cliente.Id}");
                Console.WriteLine($"NOME do cliente............: {cliente.Nome}");
                Console.WriteLine($"EMAIL do cliente............: {cliente.Email}");
                Console.WriteLine($"TELEFONE do cliente............: {cliente.Telefone}");
                Console.WriteLine($"DATA DE CADASTRO do cliente............: {cliente.DataCadastro}");
                Console.WriteLine("------------------------------------------------------------------------");
                Console.WriteLine("");
            }

        }

        public void ExcluirCliente()
        {
            Console.WriteLine("EXLCUSÃO DE CLIENTE");
            Console.Write("Entre com o ID do cliente que deseja excluir: ");
            Guid id = Guid.Parse(Console.ReadLine());
            var clienteRepositorio = new ClienteRepository();
            clienteRepositorio.Exlcuir(id);
            Console.WriteLine("Cliente excluido com sucesso!");
        }


        public void EditarCliente()
        {
            Console.WriteLine("EDIÇÃO DE CLIENTE");
            Console.Write("Entre com o ID do cliente : ");
            Guid id = Guid.Parse(Console.ReadLine());
            var clienteRepositorio = new ClienteRepository();

            var cliente = clienteRepositorio.GetClienteById(id);
            Console.WriteLine("INFORME OS DADOS DE EDIÇÂO: ");
            Console.Write("Nome...........: ");
            cliente.Nome = Console.ReadLine();

            Console.Write("Email...........: ");
            cliente.Email = Console.ReadLine();

            Console.Write("Telefone...........: ");
            cliente.Telefone = Console.ReadLine();

            clienteRepositorio.Atualizar(cliente);

            Console.WriteLine("Cliente Atualzido com sucesso!");

        }

    }
}
