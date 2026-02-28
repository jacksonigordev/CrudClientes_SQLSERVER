using CrudCliente.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudCliente.Repositories
{
    /// <summary>
    /// Classe de Repositorio de acesso de banco de dados 
    /// CRUD - CREATE , READ, UPDATE, DELETE
    /// atalho para importar = CTRl + PONTO  "."
    /// </summary>
    public class ClienteRepository
    {
        private string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DbCliente;Integrated Security=True;";

        public void Inserir(Cliente cliente ) {
            var query = """
                        INSERT INTO CLIENTE(ID, NOME, EMAIL, TELEFONE, DATACADASTRO)
                        VALUES(@Id, @Nome, @Email, @Telefone, @DataCadastro )
                """;

            //ABRINDO CONEXÃO COM O BANCO DE DADOS
            using (var connection = new SqlConnection(_connectionString))
            {
                //executando a query no banco de dados
                connection.Execute(query, cliente);
            }
        }

        //método para atulizar um registro no banco de dados
        public void Atualizar(Cliente cliente)
        {
            var query = """
                        UPDATE CLIENTE SET NOME = @Nome, EMAIL = @Email, TELEFONE = @Telefone WHERE ID = @Id 
                """;

            //ABRINDO CONEXÃO COM O BANCO DE DADOS
            using (var connection = new SqlConnection(_connectionString))
            {
                //executando a query no banco de dados
                connection.Execute(query, cliente);
            }
        }

        //método para exlcuir um registro de cliente do bamco de dados
        public void Exlcuir(Guid? id)
        {

            var query = """
                        DELETE FROM CLIENTE WHERE ID = @Id    
                """;

            //ABRINDO CONEXÃO COM O BANCO DE DADOS
            using (var connection = new SqlConnection(_connectionString))
            {
                //executando a query no banco de dados
                connection.Execute(query, new {id});
            }
        }

        public List<Cliente> Consultar()
        {

            var query = """
                        SELECT * FROM CLIENTE ORDER BY NOME
                """;

            //ABRINDO CONEXÃO COM O BANCO DE DADOS
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<Cliente>(query).ToList();
                
            }
        }

        public Cliente GetClienteById(Guid id)
        {
            var query = """
                        SELECT * FROM CLIENTE WHERE ID = @Id;
                """;

            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.QueryFirstOrDefault<Cliente>(query, new {id});
            }
        }

    }
}
