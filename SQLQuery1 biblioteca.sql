CREATE TABLE Autor (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL
);

CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL
);

CREATE TABLE Livro (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(100) NOT NULL,
    IdAutor INT NOT NULL,
    Disponivel BIT NOT NULL DEFAULT 1,--Essa parte vai cadastrar se o livro vai estar disponivel, 0 ou 1 e o DEFAULT permite quw nao precise colocar 0 ou 1 e ja vai cadastrar como disponivel ou emprestado--
    CONSTRAINT FK_Livro_Autor FOREIGN KEY (IdAutor) REFERENCES Autor(Id)
);

CREATE TABLE Emprestimo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    IdLivro INT NOT NULL,
    DataEmprestimo DATE NOT NULL,
    DataDevolucao DATE NULL,
    CONSTRAINT FK_Emprestimo_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(Id),
    CONSTRAINT FK_Emprestimo_Livro FOREIGN KEY (IdLivro) REFERENCES Livro(Id)
);