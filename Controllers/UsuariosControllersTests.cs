using apiAutenticacao.Controllers;
using apiAutenticacao.Models;
using apiAutenticacao.Models.DTO;
using apiAutenticacao.Models.Response;
using apiAutenticacao.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace apiAutenticacao.Tests.Controllers
{
    public class UsuariosControllersTests
    {
        // Criando Atributos para os Mocks dos Serviços e para o Controller que será testado

        private readonly Mock<IUsuarioService> _usuarioServiceMock;
        private readonly Mock<IAuthService> _authServiceMock;

        // Criando o atributo para o controller que será testado, que é a classe UsuariosController, e que receberá os serviços mockados como dependências
        private readonly UsuariosController _controller;


        // Inicializando o construtor da classe de teste, onde os serviços mockados são instanciados e o controller é criado, passando os serviços mockados como dependências para o controller
        public UsuariosControllersTests()
        {
            _usuarioServiceMock = new Mock<IUsuarioService>();
            _authServiceMock = new Mock<IAuthService>();

            _controller = new UsuariosController
               (_authServiceMock.Object,
                _usuarioServiceMock.Object);
        }

        [Fact]
        public async Task GetAllUser_QuandoExisteUsario_DeveretornarOK()
        {

            // Arrange - Configuração do cenário do teste, onde o serviço de usuário é configurado para retornar uma lista de usuários quando o método GetAllUsers for chamado
            List<Usuario> listafake = new List<Usuario>
            {
                new Usuario { Id = 1, Nome = "Usuario 1", Email = "Usuario@gmail.com" },
                new Usuario { Id = 2, Nome = "Usuario 2", Email = "Usuario2@gmail.com" }
            };


            // Configurando o serviço de usuário para retornar a lista de usuários fake quando o método GetAllUsers for chamado
            _usuarioServiceMock.Setup(setup => setup.GetAllUsers())
                .ReturnsAsync(listafake);

            // Act - Ação do teste, onde o método GetAllUser do controller é chamado
            // O resultado da chamada do método GetAllUser é armazenado na variável resultado, que é do tipo IActionResult, pois o método GetAllUser retorna um IActionResult
            IActionResult resultado = await _controller.GetAllUsers();

            // Assert - Verificação do resultado do teste, onde é verificado se o resultado é do tipo OkObjectResult e se o valor retornado é a lista de usuários fake configurada no serviço de usuário
            // Verificando se o resultado é do tipo OkObjectResult, que é o tipo de resultado esperado para uma resposta bem-sucedida com um objeto retornado
            OkObjectResult okResult = resultado.Should().BeOfType<OkObjectResult>().Subject;

            // Verificando se o valor retornado é a lista de usuários fake configurada no serviço de usuário, e se o tipo do valor retornado é uma lista de usuários
            List<Usuario> listaRetornados = okResult.Value.Should().BeAssignableTo<List<Usuario>>().Subject;

            listaRetornados.Should().HaveCount(2); // Verificando se a lista retornada tem a quantidade de usuários esperada, que é 2, conforme configurado no serviço de usuário
            listaRetornados.Should().Contain(u => u.Id == 1 && u.Nome == "Usuario 1" && u.Email == "Usuario@gmail.com");

        }

        [Fact]

        public async Task Cadastrar_QuandoModelSteteInvalida_DeveRetornar400()
        {


            // Arrange - Configuração do cenário do teste, onde o ModelState do controller é configurado para ser inválido, simulando um cenário onde os dados enviados para cadastrar um usuário não são válidos
            _controller.ModelState.AddModelError("Email", "O campo Email é obrigatório."); // Adicionando um erro de validação ao ModelState do controller, indicando que o campo Email é obrigatório
            CadastroUsuarioDTO usuarioDTO = new CadastroUsuarioDTO
            {
                Nome = "Usuario Teste",
                Email = "", // Deixando o campo Email vazio para simular um cenário de validação inválida, onde o campo Email é obrigatório
                Senha = "Senha123",
                ConfirmarSenha = "Senha123"

            };

            // Act - Ação do teste, onde o método Cadastrar do controller é chamado, passando o objeto usuarioDTO como parâmetro
            IActionResult resultado = await _controller.CadastrarUsuarioAsync(usuarioDTO); // Chamando o método CadastrarUsuarioAsync do controller, passando o objeto usuarioDTO como parâmetro, e armazenando o resultado da chamada na variável resultado, que é do tipo IActionResult, pois o método CadastrarUsuarioAsync retorna um IActionResult

            // Assert - Verificação do resultado do teste, onde é verificado se o resultado é do tipo BadRequestObjectResult e se o valor retornado é um objeto de erro contendo a mensagem de erro de validação configurada no ModelState do controller
            resultado.Should().BeOfType<BadRequestObjectResult>(); // Verificando se o resultado é do tipo BadRequestObjectResult, que é o tipo de resultado esperado para uma resposta de solicitação inválida

            _authServiceMock.Verify(verify => verify.CadastrarUsuarioAsync(It.IsAny<CadastroUsuarioDTO>()), Times.Never); // Verificando se o método CadastrarUsuarioAsync do serviço de autenticação não foi chamado, pois o ModelState do controller é inválido, e o método CadastrarUsuarioAsync não deve ser chamado em um cenário de validação inválida
        }

        [Fact]

        public async Task CadastrarQuandoEmailJaCadastrado_Retorno400()
        {
            // Arrange - Configuração do cenário do teste, onde o serviço de autenticação é configurado para retornar um objeto de resposta de cadastro indicando que houve um erro ao tentar cadastrar um usuário com um email já cadastrado

            ResponseCadastro responseFake = new ResponseCadastro
            {
                Erro = true,
                Message = "Este email já está cadastrado no sistema"
            };

            _authServiceMock.Setup(setup => setup.CadastrarUsuarioAsync(It.IsAny<CadastroUsuarioDTO>()))// Configurando o serviço de autenticação para retornar um objeto de resposta de cadastro fake quando o método CadastrarUsuarioAsync for chamado, independentemente dos parâmetros passados para o método
                .ReturnsAsync(responseFake); // Configurando o serviço de autenticação para retornar o objeto de resposta de cadastro fake quando o método CadastrarUsuarioAsync for chamado, independentemente dos parâmetros passados para o método

            // Act - Ação do teste, onde o método CadastrarUsuarioAsync do controller é chamado, passando um objeto de CadastroUsuarioDTO como parâmetro

            CadastroUsuarioDTO dtoValido = new CadastroUsuarioDTO
            {
                Nome = "Usuario Teste",
                Email = "usuario@teste.com",
                Senha = "Senha123",
                ConfirmarSenha = "Senha123"
            };

            IActionResult resultado = await _controller.CadastrarUsuarioAsync(dtoValido); // Chamando o método CadastrarUsuarioAsync do controller, passando um objeto de CadastroUsuarioDTO como parâmetro, e armazenando o resultado da chamada na variável resultado, que é do tipo IActionResult, pois o método CadastrarUsuarioAsync retorna um IActionResult

            // Assert - Verificação do resultado do teste, onde é verificado se o resultado é do tipo BadRequestObjectResult e se o valor retornado é um objeto de erro contendo a mensagem de erro configurada no objeto de resposta de cadastro fake retornado pelo serviço de autenticação

            BadRequestObjectResult result = resultado.Should().BeOfType<BadRequestObjectResult>().Subject; // Verificando se o resultado é do tipo BadRequestObjectResult, que é o tipo de resultado esperado para uma resposta de solicitação inválida
            ResponseCadastro resultResponse = result.Value.Should().BeOfType<ResponseCadastro>().Subject; // Verificando se o valor retornado é do tipo ResponseCadastro, que é o tipo de objeto de resposta de cadastro esperado para uma resposta de solicitação inválida

            resultResponse.Erro.Should().BeTrue(); // Verificando se a propriedade Erro do objeto de resposta de cadastro retornado é verdadeira, indicando que houve um erro ao tentar cadastrar um usuário com um email já cadastrado
            resultResponse.Message.Should().Be("Este email já está cadastrado no sistema"); // Verificando se a propriedade Message do objeto de resposta de cadastro retornado é igual à mensagem de erro configurada no objeto de resposta de cadastro fake retornado pelo serviço de autenticação, indicando que o email já está cadastrado no sistema
        }


        [Fact]
        public async Task CadastrarUsuarioAsync_QuandoCadastroBemSucedido_DeveRetornar201()
        {
            // Arrange - Configuração do cenário do teste, onde o serviço de autenticação é configurado para retornar um objeto de resposta de cadastro indicando que o cadastro do usuário foi bem-sucedido
            ResponseCadastro responseFake = new ResponseCadastro
            {
                Erro = false,
                Message = "Usuário cadastrado com sucesso"
            };
            _authServiceMock.Setup(setup => setup.CadastrarUsuarioAsync(It.IsAny<CadastroUsuarioDTO>())) // Configurando o serviço de autenticação para retornar um objeto de resposta de cadastro fake quando o método CadastrarUsuarioAsync for chamado, independentemente dos parâmetros passados para o método

                .ReturnsAsync(responseFake); // Configurando o serviço de autenticação para retornar o objeto de resposta de cadastro fake quando o método CadastrarUsuarioAsync for chamado, independentemente dos parâmetros passados para o método
            // Act - Ação do teste, onde o método CadastrarUsuarioAsync do controller é chamado, passando um objeto de CadastroUsuarioDTO como parâmetro


            CadastroUsuarioDTO dtoValido = new CadastroUsuarioDTO
            {
                Nome = "Usuario Teste",
                Email = "usuario.teste@example.com",
                Senha = "Senha123",
                ConfirmarSenha = "Senha123"
            };
            IActionResult resultado = await _controller.CadastrarUsuarioAsync(dtoValido); // Chamando o método CadastrarUsuarioAsync do controller, passando um objeto de CadastroUsuarioDTO como parâmetro, e armazenando o resultado da chamada na variável resultado, que é do tipo IActionResult, pois o método CadastrarUsuarioAsync retorna um IActionResult

            // Assert - Verificação do resultado do teste, onde é verificado se o resultado é do tipo BadRequestObjectResult e se o valor retornado é um objeto de erro contendo a mensagem de erro configurada no objeto de resposta de cadastro fake retornado pelo serviço de autenticação       
            CreatedResult createdResult = resultado.Should().BeOfType<CreatedResult>().Subject; // Verificando se o resultado é do tipo CreatedResult, que é o tipo de resultado esperado para uma resposta de criação bem-sucedida
            ResponseCadastro resultResponse = createdResult.Value.Should().BeOfType<ResponseCadastro>().Subject; // Verificando se o valor retornado é do tipo ResponseCadastro, que é o tipo de objeto de resposta de cadastro esperado para uma resposta de criação bem-sucedida


            resultResponse.Erro.Should().BeFalse(); // Verificando se a propriedade Erro do objeto de resposta de cadastro retornado é falsa, indicando que o cadastro do usuário foi bem-sucedido
            resultResponse.Message.Should().Be("Usuário cadastrado com sucesso"); // Verificando se a propriedade Message do objeto de resposta de cadastro retornado é igual à mensagem de sucesso configurada no objeto de resposta de cadastro fake retornado pelo serviço de autenticação, indicando que o usuário foi cadastrado com sucesso
            resultResponse.Usuario.Should().BeEquivalentTo(responseFake); // Verificando se a propriedade Body do objeto de resposta de cadastro retornado não é nula, indicando que o corpo da resposta contém informações adicionais sobre o cadastro do usuário

        }

        [Fact]

        public async Task Login_QuandoCredencialInvalida_DeveRetornar400()
        {
            // Arrange - Configuração do cenário do teste, onde o serviço de autenticação é configurado para retornar um objeto de resposta de login indicando que as credenciais fornecidas para o login são inválidas
            ResponseLogin responseFake = new ResponseLogin
            {
                Erro = true,
                Message = "Credenciais inválidas"
            };

            _authServiceMock.Setup(setup => setup.Login(It.IsAny<LoginDTO>())) // Configurando o serviço de autenticação para retornar um objeto de resposta de login fake quando o método Login for chamado, independentemente dos parâmetros passados para o método
                .ReturnsAsync(responseFake); // Configurando o serviço de autenticação para retornar o objeto de resposta de login fake quando o método Login for chamado, independentemente dos parâmetros passados para o método
            // Act - Ação do teste, onde o método Login do controller é chamado, passando um objeto de LoginDTO como parâmetro
            LoginDTO dtoValido = new LoginDTO
            {
                Email = "usuario.teste@example.com",
                Senha = "Senha123"
            };

            IActionResult resultado = await _controller.Login(dtoValido); // Chamando o método Login do controller, passando um objeto de LoginDTO como parâmetro, e armazenando o resultado da chamada na variável resultado, que é do tipo IActionResult, pois o método Login retorna um IActionResult,



            // Assert - Verificação do resultado do teste, onde é verificado se o resultado é do tipo BadRequestObjectResult e se o valor retornado é um objeto de erro contendo a mensagem de erro configurada no objeto de resposta de login fake retornado pelo serviço de autenticação

            BadRequestObjectResult badRequestResult = resultado.Should().BeOfType<BadRequestObjectResult>().Subject; // Verificando se o resultado é do tipo BadRequestObjectResult, que é o tipo de resultado esperado para uma resposta de solicitação inválida
            ResponseLogin resultResponse = badRequestResult.Value.Should().BeOfType<ResponseLogin>().Subject; // Verificando se o valor retornado é do tipo ResponseLogin, que é o tipo de objeto de resposta de login esperado para uma resposta de solicitação inválida

            resultResponse.Erro.Should().BeTrue(); // Verificando se a propriedade Erro do objeto de resposta de login retornado é verdadeira, indicando que as credenciais fornecidas para o login são inválidas
            resultResponse.Message.Should().Be("Credenciais inválidas"); // Verificando se a propriedade Message do objeto de resposta de login retornado é igual à mensagem de erro configurada no objeto de resposta de login fake retornado pelo serviço de autenticação, indicando que as credenciais fornecidas para o login são inválidas


        }

        [Fact]
        public async Task Login_QuandoCredenciaisValidas_DeveRetornar200()
        {
            // Arrange - Configuração do cenário do teste, onde o serviço de autenticação é configurado para retornar um objeto de resposta de login indicando que as credenciais fornecidas para o login são válidas
            ResponseLogin responseFake = new ResponseLogin
            {
                Erro = false,
                Message = "Login realizado com sucesso",
                Usuario = new Usuario
                {
                    Id = 1,
                    Nome = "Usuario Teste",
                    Email = "EmailTeste@example.com"
                }
            };


            // Configurando o serviço de autenticação para retornar um objeto de resposta de login fake quando o método Login for chamado, independentemente dos parâmetros passados para o método
            _authServiceMock.Setup(setup => setup.Login(It.IsAny<LoginDTO>()))
                .ReturnsAsync(responseFake);


            // Act - Ação do teste, onde o método Login do controller é chamado, passando um objeto de LoginDTO como parâmetro
            // Criando um objeto de LoginDTO com credenciais válidas para simular um cenário de login bem-sucedido, onde as credenciais fornecidas para o login são válidas
            LoginDTO dtoValido = new LoginDTO
            {
                Email = "usuario.teste@example.com",
                Senha = "Senha123"
            };

            // Chamando o método Login do controller, passando um objeto de LoginDTO como parâmetro, e armazenando o resultado da chamada na variável resultado, que é do tipo IActionResult, pois o método Login retorna um IActionResult

            IActionResult resultado = await _controller.Login(dtoValido);


            // Assert - Verificação do resultado do teste, onde é verificado se o resultado é do tipo OkObjectResult e se o valor retornado é um objeto de resposta de login contendo as informações do usuário retornadas no objeto de resposta de login fake configurado no serviço de autenticação
            // Verificando se o resultado é do tipo OkObjectResult, que é o tipo de resultado esperado para uma resposta bem-sucedida com um objeto retornado
            OkObjectResult okResult = resultado.Should().BeOfType<OkObjectResult>().Subject;
            ResponseLogin resultResponse = okResult.Value.Should().BeOfType<ResponseLogin>().Subject;


            // Verificando se a propriedade Erro do objeto de resposta de login retornado é falsa, indicando que o login foi realizado com sucesso
           
            resultResponse.Erro.Should().BeFalse();

            // Verificando se a propriedade Message do objeto de resposta de login retornado é igual à mensagem de sucesso configurada no objeto de resposta de login fake retornado pelo serviço de autenticação, indicando que o login foi realizado com sucesso

            resultResponse.Message.Should().Be("Login realizado com sucesso");

            // Verificando se a propriedade Usuario do objeto de resposta de login retornado é equivalente à propriedade Usuario do objeto de resposta de login fake configurado no serviço de autenticação, indicando que as informações do usuário retornadas na resposta do login são as mesmas configuradas no objeto de resposta de login fake
            resultResponse.Usuario.Should().BeEquivalentTo(responseFake.Usuario);
        }
    }
}
