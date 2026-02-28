// See https://aka.ms/new-console-template for more information
using CrudCliente.Controllers;
using CrudCliente.Entities;
/*
    Cadastrar Cliente 
    Editar Cliente
    Consultar Todos Clientes
    Excluir 1 cliente;
*/

Console.WriteLine("SEJA BEM VINDO AO SISTEMA DE CRUD DE CLIENTE!");

Console.WriteLine("Escolha uma opção para seguir: ");
Console.WriteLine("1 - Cadastrar Cliente");
Console.WriteLine("2 - Consultar lista de clientes");
Console.WriteLine("3 - Exlcuir 1 cliente");
Console.WriteLine("4 - Editar 1 cliente");

var clienteController = new ClienteController();
string opcao = Console.ReadLine();

switch (opcao)
{
    case "1":
        clienteController.CadastrarCliente();
        break;
    case "2":
        clienteController.ConsultarTodosClientes();
        break;
    case "3":
        clienteController.ExcluirCliente();
        break;
    case "4":
        clienteController.EditarCliente();
        break;
}











