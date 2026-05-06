using apiAutenticacao.Data;
using apiAutenticacao.Models;
using apiAutenticacao.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace apiAutenticacao.Tests.Services
{
    public class UsuarioServiceTests
    {
        private AppDbContext CreateContext() // Método auxiliar para criar uma instância do contexto do banco de dados para os testes
        {
            DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>() // Configura as opções para o contexto do banco de dados
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Nome da instacia do banco de dados em memoria, usando Guid para garantir que seja único
                .Options;

            return new AppDbContext(options); // Cria e retorna uma nova instância do contexto do banco de dados usando as opções configuradas
        }

        [Fact] // Atributo do xUnit para indicar que este método é um teste
        public async Task GetAllUsers_QuandoExisteUsuario_RetornaListaDeUsuarios() // Teste para verificar se o método GetAllUsers retorna uma lista de usuários quando existe pelo menos um usuário no banco de dados
        {
            // Arrange
            AppDbContext context = CreateContext(); // Cria uma instância do contexto do banco de dados para os testes

            context.Usuarios.AddRange // Adiciona uma lista de usuários ao banco de dados para configurar o cenário do teste
                (
                    new Models.Usuario { Nome = "Miguel", Email = "usuario1@example.com", Senha = "HeshSenha" },
                    new Models.Usuario { Nome = "Maria", Email = "Maria2gmail.com", Senha = "HeshSenha" },
                    new Models.Usuario { Nome = "João", Email = "Jao@gmail.com", Senha = "HeshSenha" }
                );
            await context.SaveChangesAsync(); // Salva as alterações no banco de dados para garantir que os usuários adicionados estejam disponíveis para o teste

            UsuarioService service = new UsuarioService(context); // Cria uma instância do serviço de usuário, passando o contexto do banco de dados como dependência para que a classe de serviço possa acessar os dados do banco de dados

            // Act - Ação do teste, onde o método GetAllUsers é chamado para obter a lista de usuários do banco de dados

            List<Usuario> userList = await service.GetAllUsers(); // Chama o método GetAllUsers do serviço de usuário para obter a lista de usuários do banco de dados

            // Assert - Verificação dos resultados do teste, onde se espera que a lista de usuários retornada não seja nula, tenha a quantidade esperada de usuários e contenha os usuários adicionados ao banco de dados


            userList.Should().OnlyContain(usuario => usuario.Nome != null && usuario.Email != null); // Verifica se todos os usuários na lista retornada têm o nome "Miguel", "Maria" ou "João", o que confirma que os usuários adicionados ao banco de dados para este teste estão presentes na lista retornada
            userList.Should().HaveCount(3); // Verifica se a lista de usuários retornada tem exatamente 3 usuários, o que corresponde à quantidade de usuários adicionados ao banco de dados para este teste
            userList.Should().Contain(usuario => usuario.Nome == "Miguel"); // Verifica se a lista de usuários retornada contém um usuário com o nome "Miguel", o que confirma que o usuário adicionado ao banco de dados para este teste está presente na lista retornada
            userList.Should().Contain(usuario => usuario.Email == "Maria2gmail.com"); // Verifica se a lista de usuários retornada contém um usuário com o email "Maria2gmail.com", o que confirma que o usuário adicionado ao banco de dados para este teste está presente na lista retornada

        }

        [Fact] // Atributo do xUnit para indicar que este método é um teste
        public async Task GetAllUsers_QuandoBancoVazio_RetornaListaVazia() // Teste para verificar se o método GetAllUsers retorna uma lista vazia quando não existe nenhum usuário no banco de dados
        {
            // Arrange
            AppDbContext context = CreateContext(); // Cria uma instância do contexto do banco de dados para os testes
            UsuarioService service = new UsuarioService(context); // Cria uma instância do serviço de usuário, passando o contexto do banco de dados como dependência para que a classe de serviço possa acessar os dados do banco de dados


            // Act - Ação do teste, onde o método GetAllUsers é chamado para obter a lista de usuários do banco de dados

            List<Usuario> userList = await service.GetAllUsers(); // Chama o método GetAllUsers do serviço de usuário para obter a lista de usuários do banco de dados

            // Assert - Verificação dos resultados do teste, onde se espera que a lista de usuários retornada seja vazia, o que confirma que o método GetAllUsers está funcionando corretamente quando não existe nenhum usuário no banco de dados

            userList.Should().BeEmpty(); // Verifica se a lista de usuários retornada está vazia, o que confirma que o método GetAllUsers está funcionando corretamente quando não existe nenhum usuário no banco de dados
        }

        [Fact] // Atributo do xUnit para indicar que este método é um teste
        public async Task GetUserById_QuandoUsuarioExiste_DeveRetornarUsuario()
        {
            // Arrange  
            AppDbContext context = CreateContext(); // Cria uma instância do contexto do banco de dados para os testes
            context.Usuarios.Add
                (
                    new Models.Usuario { Nome = "Felipe Bobão", Email = "Felipe@gmail.com", Senha = "soneca" }
                );

            await context.SaveChangesAsync(); // Salva as alterações no banco de dados para garantir que o usuário adicionado esteja disponível para o teste

            UsuarioService service = new UsuarioService(context); // Cria uma instância do serviço de usuário, passando o contexto do banco de dados como dependência para que a classe de serviço possa acessar os dados do banco de dados

            int IdGerado = context.Usuarios.First().Id; // Obtém o ID do usuário adicionado ao banco de dados para usar como parâmetro no teste

            // Act - Ação do teste, onde o método GetUserById é chamado para obter o usuário pelo ID
            Usuario? usuario = await service.GetUserById(IdGerado); // Chama o método GetUserById do serviço de usuário para obter o usuário pelo ID

            // Assert - Verificação dos resultados do teste, onde se espera que o usuário retornado não seja nulo e tenha os dados corretos
            usuario.Should().NotBeNull(); // Verifica se o usuário retornado não é nulo
            usuario!.Nome.Should().Be("Felipe Bobão"); // Verifica se o nome do usuário retornado é "Felipe Bobão", o que confirma que o usuário correto foi retornado
            usuario!.Email.Should().Be("Felipe@gmail.com"); // Verifica se o email do usuário retornado é "Felipe@gmail.com", o que confirma que o usuário correto foi retornado

        }

        [Fact] // Atributo do xUnit para indicar que este método é um teste
        public async Task GetUserById_QuandoUsuarioNaoExiste_DeveRetornarNull()
        {
            // Arrange  
            AppDbContext context = CreateContext(); // Cria uma instância do contexto do banco de dados para os testes

            UsuarioService service = new UsuarioService(context); // Cria uma instância do serviço de usuário, passando o contexto do banco de dados como dependência para que a classe de serviço possa acessar os dados do banco de dado

            // Act - Ação do teste, onde o método GetUserById é chamado para obter o usuário pelo ID
            Usuario? usuario = await service.GetUserById(125); // Chama o método GetUserById do serviço de usuário para obter o usuário pelo ID

            // Assert - Verificação dos resultados do teste, onde se espera que o usuário retornado seja nulo, o que confirma que o método GetUserById está funcionando corretamente quando o usuário não existe no banco de dados
            usuario.Should().BeNull(); // Verifica se o usuário retornado é nulo, o que confirma que o método GetUserById está funcionando corretamente quando o usuário não existe no banco de dados

        }
    }
}