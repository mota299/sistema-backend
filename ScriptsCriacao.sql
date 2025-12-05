-- 1 - CRIAR O BANCO ANOTAÇÃO DE COMANDOS DO MySQL
CREATE DATABASE programacao_do_zero;

-- USAR O BANCO

USE programacao_do_zero;

-- CRIAR TABELA USUÁRIO

CREATE TABLE usuario (
    id INT NOT NULL AUTO_INCREMENT,
    nome VARCHAR(50)NOT NULL,
    sobrenome VARCHAR(150)NOT NULL,
    telefone VARCHAR(15)NOT NULL,
    email VARCHAR(50)NOT NULL,
    genero VARCHAR(20)NOT NULL,
    senha VARCHAR(30)NOT NULL,
    PRIMARY KEY(id)
  
);
-- CRIAR TABELA ENDEREÇO

CREATE TABLE endereco (
  id INT NOT NULL AUTO_INCREMENT,
  rua VARCHAR(250) NOT NULL,
  numero VARCHAR(30) NOT NULL,
  bairro VARCHAR(150) NOT NULL,
  cidade VARCHAR(250) NOT NULL,
  complemento VARCHAR(150) NOT NULL,
  cep VARCHAR(9) NOT NULL,
  estado VARCHAR(2) NOT NULL,
  PRIMARY KEY (id)
);
-- ALTERAR TABELA ENDEREÇO
ALTER TABLE endereço ADD usuario_id INT NOT NULL;

-- ADICIONAR CHAVE ESTRANGEIRA 
ALTER TABLE endereco ADD CONSTRAINT FK_usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id);

--INSERIR USUARIO PARTE DO CRUD 
INSERT INTO 
usuario
(nome, sobrenome, telefone, email, genero, senha)
 VALUES 
 ('Renato', 'Gava', '(11) 995324543', 'renatogava2@live.com', 'Masculino', '123')

 INSERT INTO 
usuario
(nome, sobrenome, telefone, email, genero, senha)
 VALUES 
 ('Gustavo', 'Guga', '(11) 995324543', 'gugava2@live.com', 'Masculino', 'teste123');

 SELECT * FROM usuario;
 

 --SELECIONAR TODOS OS USUARIO
 SELECT * FROM usuario;

 --SELECIONAR USUARIO ESPECIFICO
  SELECT * FROM usuario WHERE email = 'renatogava2@live.com';

  --ALTERAR USUARIO
 
 UPDATE usuario SET email = 'maxjuniorto@htmart.com' WHERE id = 3;

 --EXCLUIR USUARIO
 
 DELETE FROM usuario WHERE id = 2;

 

