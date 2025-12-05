using System.ComponentModel.DataAnnotations;
using ProgracaoDozero.Common;
using ProgracaoDozero.Entities;
using ProgracaoDozero.Models;
using ProgracaoDozero.Repositories;

namespace ProgracaoDozero.Services
{//SERVECE VAI VALIDAR PRA VER SE OS DADOS DO USUARIO É VALIDO OU NÃO 
    public class UsuarioServece
    {
        private string _connectionString;
        public UsuarioServece(string connectionString)
        {
            _connectionString = connectionString;
        }
        public LoginResult Login(string email, string senha)
        {
            var result = new LoginResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario != null)
            {

                if (usuario.Senha == senha)
                {
                    //inseriu com sucesso o usuariguid tem que esta aqui tambem
                    //para retorna uma chave aleatoria na tela
                    result.sucesso = true;
                    result.usuarioGuid = usuario.UsuarioGuid;
                }
                else
                {   //senhas invalidas
                    result.sucesso = false;
                    result.mensagem = "Usuário ou senha inválidos";
                }    
            }
            else
            {
                //usuario não existe 
                result.sucesso = false;
                result.mensagem = "Usuário ou senha inválidos";


            }
                return result;
        }


        public CadastroResult Cadastro(string nome, string sobrenome, string telefone,  string email, string genero, string senha)
        {
            var result = new  CadastroResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario != null)
            {
                //usuario ja existe 
                result.sucesso = false;
                result.mensagem = "Usuario já existe no sistema";
            }
            else 
            {
                 
                usuario = new Usuario();
                usuario.Nome = nome;
                usuario.Sobrenome = sobrenome;
                usuario.Telefone = telefone;
                usuario.Email = email;
                usuario.Genero = genero;
                usuario.Senha = senha;
                usuario.UsuarioGuid = Guid.NewGuid();

               var affctedRows = usuarioRepository.Inserir(usuario);

               

                if (affctedRows > 0)
                {
                    //inseriu com sucesso o usuariguid tem que esta aqui tambem
                    //para retorna uma chave aleatoria na tela
                    result.sucesso = true;
                    result.usuarioGuid = usuario.UsuarioGuid;
                }
                else
                {
                    //erro ao inserir
                    result.sucesso = false;
                    result.mensagem = "Erro ao inserir usuário. Tente novamente";
                }
            }

                return result;
        }

        public EsqueceuSenhaResult EsqueceuSenha(string email)
        {
            var result = new EsqueceuSenhaResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario == null)
            {
                //não existe 
                result.sucesso = false;
                result.mensagem = "Usuario não existe para esse E-mail";
            }
            else
            {
                //usuario existe 
                var emailSender = new EmailSender();

                var assunto = "Recuperação de senha";
                var corpo = "Sua senha é " + usuario.Senha;

                emailSender.Enviar(assunto, corpo, usuario.Email);

            }

                return result;
        }
        public Usuario ObterUsuario(Guid usuarioGuid)
        {
            var usuario = new UsuarioRepository(_connectionString).ObterPorGuid(usuarioGuid);

            return usuario;
        }
    }
}
