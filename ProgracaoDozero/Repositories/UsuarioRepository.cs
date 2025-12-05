using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using MySql.Data.MySqlClient;
using ProgracaoDozero.Entities;
using ProgracaoDozero.Models;

namespace ProgracaoDozero.Repositories
{ //O REPOSITORY É UMA BASE DE DADOS QUE VAI LER, INSERIR, ATUALIZAR E APAGAR E RETORNA PARA O SERVECE
    public class UsuarioRepository
    {
        
        private string _connectionString;
        

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int Inserir(Usuario usuario)
        {
            var cnn = new MySqlConnection(_connectionString);

            var cmd = new MySqlCommand();
            cmd.Connection = cnn;

            cmd.CommandText = "INSERT INTO usuario(nome, sobrenome, telefone, email, genero, senha, usuarioGuid) VALUES  (@nome, @sobrenome, @telefone, @email, @genero, @senha, @usuarioGuid)";

            cmd.Parameters.AddWithValue("nome", usuario.Nome);
            cmd.Parameters.AddWithValue("sobrenome", usuario.Sobrenome);
            cmd.Parameters.AddWithValue("telefone", usuario.Telefone);
            cmd.Parameters.AddWithValue("email", usuario.Email);
            cmd.Parameters.AddWithValue("genero", usuario.Genero);
            cmd.Parameters.AddWithValue("senha", usuario.Senha);
            //NO FINAL COLOCAMOS ESSE Guid
            cmd.Parameters.AddWithValue("usuarioGuid", usuario.UsuarioGuid);


            cnn.Open();

            var affectedRows = cmd.ExecuteNonQuery();

            cnn.Close();

            return affectedRows;


        }

        public Usuario ObterUsuarioPorEmail(string email)
        {
            Usuario usuario = null;

            MySqlConnection cnn = new MySqlConnection(_connectionString);

            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = cnn;

            cmd.CommandText = "SELECT * FROM usuario WHERE email = @email";

            cmd.Parameters.AddWithValue("email", email);

            cnn.Open();

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                usuario = new Usuario();
               
                usuario.Nome = reader.GetString("nome");
                usuario.Sobrenome = reader.GetString("sobrenome");
                usuario.Telefone = reader.GetString("telefone");
                usuario.Genero = reader.GetString("genero");
                usuario.Email = reader.GetString("email");
                usuario.Senha = reader.GetString("senha");
                usuario.UsuarioGuid =  Guid.Parse(reader["usuarioGuid"].ToString());

               
               
            }
           
            return usuario;


        }

        public Usuario ObterPorGuid(Guid usuarioGuid)
        {
            Usuario usuario = null;

            var cnn = new MySqlConnection(_connectionString);

            var cmd = new MySqlCommand();
            cmd.Connection = cnn;
            cmd.CommandText = "SELECT * FROM usuario WHERE usuarioGuid = @usuarioGuid";

            cmd.Parameters.AddWithValue("usuarioGuid", usuarioGuid);

            cnn.Open();

            var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                usuario = new Usuario();

                usuario.Nome = reader.GetString("nome");
                usuario.Sobrenome = reader.GetString("sobrenome");
                usuario.Telefone = reader.GetString("telefone");
                usuario.Genero = reader.GetString("genero");
                usuario.Email = reader.GetString("email");
                usuario.Senha = reader.GetString("senha");
                usuario.UsuarioGuid = Guid.Parse(reader["usuarioGuid"].ToString());

            }

            return usuario;


        }

    }
}
