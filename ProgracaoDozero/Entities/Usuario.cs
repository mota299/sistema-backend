using System;
using MySql.Data.MySqlClient;
using ProgracaoDozero.Models;
using ProgracaoDozero.Repositories;


namespace ProgracaoDozero.Entities
{
    public class Usuario
    {
       
        public int  Id { get; set; }

        public   Guid UsuarioGuid { get; set; }
        // Guid sempre retorna uma chave aleatoria 

        public   string Nome  { get; set; }

        public   string Sobrenome  { get; set; }

        public  string Email { get; set; }

        public  string Telefone { get; set; }

        public  string Genero { get; set; }

        public  string Senha { get; set; }

        
    }
}
