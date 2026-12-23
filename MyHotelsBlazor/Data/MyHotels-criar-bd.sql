-- =====================================================================
-- MyHotels: script de criação da base de dados (SQL Server / LocalDB)
-- Gerado com: dotnet ef migrations script --idempotent
-- Migrations incluídas: 00000000000000_CreateIdentitySchema, BDInicial
--
-- Como correr no Visual Studio:
--   Exibir > Pesquisador de Objetos do SQL Server > (localdb)\MSSQLLocalDB
--   > clique direito > Nova Consulta > colar este script > Executar (Ctrl+Shift+E)
--
-- É "idempotente": pode correr-se mais do que uma vez sem estragar nada,
-- porque cada migration só é aplicada se ainda não estiver em __EFMigrationsHistory.
-- Fica igual ao que o Update-Database faria.
-- =====================================================================

IF DB_ID(N'MyHotels') IS NULL
    CREATE DATABASE [MyHotels];
GO

USE [MyHotels];
GO

-- Necessário para os índices filtrados do Identity (o Visual Studio já vem assim por omissão).
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'00000000000000_CreateIdentitySchema', N'8.0.21');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [AgregadoFamiliar] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [DataNascimento] date NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [DataRegisto] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [Estado] nvarchar(20) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [NIF] nvarchar(9) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [Nome] nvarchar(150) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Caracteristicas] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [Icone] nvarchar(100) NULL,
        [Ambito] nvarchar(50) NULL,
        CONSTRAINT [PK_Caracteristicas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Categorias] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [Descricao] nvarchar(500) NULL,
        [Ordem] int NOT NULL,
        [Ativa] bit NOT NULL,
        [CategoriaPaiId] int NULL,
        CONSTRAINT [PK_Categorias] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Categorias_Categorias_CategoriaPaiId] FOREIGN KEY ([CategoriaPaiId]) REFERENCES [Categorias] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Paises] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [CodigoISO] nvarchar(2) NULL,
        CONSTRAINT [PK_Paises] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Reservas] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(30) NOT NULL,
        [DataCriacao] datetime2 NOT NULL,
        [CheckIn] date NOT NULL,
        [CheckOut] date NOT NULL,
        [NumeroHospedes] int NOT NULL,
        [Estado] nvarchar(30) NOT NULL,
        [ValorTotal] decimal(10,2) NOT NULL,
        [Observacoes] nvarchar(1000) NULL,
        [UtilizadorId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_Reservas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reservas_AspNetUsers_UtilizadorId] FOREIGN KEY ([UtilizadorId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Cidades] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [PaisId] int NOT NULL,
        CONSTRAINT [PK_Cidades] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Cidades_Paises_PaisId] FOREIGN KEY ([PaisId]) REFERENCES [Paises] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Pagamentos] (
        [Id] int NOT NULL IDENTITY,
        [Metodo] nvarchar(30) NOT NULL,
        [Valor] decimal(10,2) NOT NULL,
        [Estado] nvarchar(30) NOT NULL,
        [Referencia] nvarchar(50) NULL,
        [DataCriacao] datetime2 NOT NULL,
        [DataPagamento] datetime2 NULL,
        [ReservaId] int NOT NULL,
        CONSTRAINT [PK_Pagamentos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Pagamentos_Reservas_ReservaId] FOREIGN KEY ([ReservaId]) REFERENCES [Reservas] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Moradas] (
        [Id] int NOT NULL IDENTITY,
        [Rua] nvarchar(200) NOT NULL,
        [Numero] nvarchar(20) NULL,
        [Complemento] nvarchar(100) NULL,
        [CodigoPostal] nvarchar(20) NOT NULL,
        [CidadeId] int NOT NULL,
        CONSTRAINT [PK_Moradas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Moradas_Cidades_CidadeId] FOREIGN KEY ([CidadeId]) REFERENCES [Cidades] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Faturas] (
        [Id] int NOT NULL IDENTITY,
        [Numero] nvarchar(30) NOT NULL,
        [DataEmissao] datetime2 NOT NULL,
        [DataEnvio] datetime2 NULL,
        [NomeCliente] nvarchar(150) NOT NULL,
        [NIFCliente] nvarchar(9) NULL,
        [MoradaFaturacao] nvarchar(300) NULL,
        [ValorBase] decimal(10,2) NOT NULL,
        [TaxaIVA] decimal(5,2) NOT NULL,
        [ValorIVA] decimal(10,2) NOT NULL,
        [Total] decimal(10,2) NOT NULL,
        [PagamentoId] int NOT NULL,
        CONSTRAINT [PK_Faturas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Faturas_Pagamentos_PagamentoId] FOREIGN KEY ([PagamentoId]) REFERENCES [Pagamentos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Estabelecimentos] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(150) NOT NULL,
        [Descricao] nvarchar(1000) NULL,
        [Tipo] nvarchar(50) NULL,
        [Estrelas] int NOT NULL,
        [Email] nvarchar(256) NULL,
        [Telefone] nvarchar(20) NULL,
        [HoraCheckIn] time NOT NULL,
        [HoraCheckOut] time NOT NULL,
        [Ativo] bit NOT NULL,
        [MoradaId] int NOT NULL,
        CONSTRAINT [PK_Estabelecimentos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Estabelecimentos_Moradas_MoradaId] FOREIGN KEY ([MoradaId]) REFERENCES [Moradas] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [UtilizadoresMoradas] (
        [UtilizadorId] nvarchar(450) NOT NULL,
        [MoradaId] int NOT NULL,
        [Designacao] nvarchar(100) NULL,
        [Tipo] nvarchar(50) NULL,
        [Principal] bit NOT NULL,
        CONSTRAINT [PK_UtilizadoresMoradas] PRIMARY KEY ([UtilizadorId], [MoradaId]),
        CONSTRAINT [FK_UtilizadoresMoradas_AspNetUsers_UtilizadorId] FOREIGN KEY ([UtilizadorId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UtilizadoresMoradas_Moradas_MoradaId] FOREIGN KEY ([MoradaId]) REFERENCES [Moradas] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Alojamentos] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(150) NOT NULL,
        [Descricao] nvarchar(1000) NULL,
        [AreaM2] decimal(8,2) NOT NULL,
        [LotacaoMax] int NOT NULL,
        [NumeroQuartos] int NOT NULL,
        [PrecoNoite] decimal(10,2) NOT NULL,
        [Quantidade] int NOT NULL,
        [Ativo] bit NOT NULL,
        [DataCriacao] datetime2 NOT NULL,
        [EstabelecimentoId] int NOT NULL,
        [CategoriaId] int NOT NULL,
        CONSTRAINT [PK_Alojamentos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Alojamentos_Categorias_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [Categorias] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Alojamentos_Estabelecimentos_EstabelecimentoId] FOREIGN KEY ([EstabelecimentoId]) REFERENCES [Estabelecimentos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [EstabelecimentosCaracteristicas] (
        [EstabelecimentoId] int NOT NULL,
        [CaracteristicaId] int NOT NULL,
        [Detalhe] nvarchar(200) NULL,
        CONSTRAINT [PK_EstabelecimentosCaracteristicas] PRIMARY KEY ([EstabelecimentoId], [CaracteristicaId]),
        CONSTRAINT [FK_EstabelecimentosCaracteristicas_Caracteristicas_CaracteristicaId] FOREIGN KEY ([CaracteristicaId]) REFERENCES [Caracteristicas] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_EstabelecimentosCaracteristicas_Estabelecimentos_EstabelecimentoId] FOREIGN KEY ([EstabelecimentoId]) REFERENCES [Estabelecimentos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Favoritos] (
        [UtilizadorId] nvarchar(450) NOT NULL,
        [EstabelecimentoId] int NOT NULL,
        [DataAdicionado] datetime2 NOT NULL,
        CONSTRAINT [PK_Favoritos] PRIMARY KEY ([UtilizadorId], [EstabelecimentoId]),
        CONSTRAINT [FK_Favoritos_AspNetUsers_UtilizadorId] FOREIGN KEY ([UtilizadorId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Favoritos_Estabelecimentos_EstabelecimentoId] FOREIGN KEY ([EstabelecimentoId]) REFERENCES [Estabelecimentos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [AlojamentosCaracteristicas] (
        [AlojamentoId] int NOT NULL,
        [CaracteristicaId] int NOT NULL,
        [Valor] nvarchar(100) NULL,
        CONSTRAINT [PK_AlojamentosCaracteristicas] PRIMARY KEY ([AlojamentoId], [CaracteristicaId]),
        CONSTRAINT [FK_AlojamentosCaracteristicas_Alojamentos_AlojamentoId] FOREIGN KEY ([AlojamentoId]) REFERENCES [Alojamentos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AlojamentosCaracteristicas_Caracteristicas_CaracteristicaId] FOREIGN KEY ([CaracteristicaId]) REFERENCES [Caracteristicas] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Disponibilidades] (
        [Id] int NOT NULL IDENTITY,
        [DataInicio] date NOT NULL,
        [DataFim] date NOT NULL,
        [Quantidade] int NOT NULL,
        [Observacao] nvarchar(500) NULL,
        [AlojamentoId] int NOT NULL,
        CONSTRAINT [PK_Disponibilidades] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Disponibilidades_Alojamentos_AlojamentoId] FOREIGN KEY ([AlojamentoId]) REFERENCES [Alojamentos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [Imagens] (
        [Id] int NOT NULL IDENTITY,
        [Url] nvarchar(300) NOT NULL,
        [TextoAlternativo] nvarchar(200) NULL,
        [Principal] bit NOT NULL,
        [Ordem] int NOT NULL,
        [UtilizadorId] nvarchar(450) NULL,
        [EstabelecimentoId] int NULL,
        [AlojamentoId] int NULL,
        [CategoriaId] int NULL,
        CONSTRAINT [PK_Imagens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Imagens_Alojamentos_AlojamentoId] FOREIGN KEY ([AlojamentoId]) REFERENCES [Alojamentos] ([Id]),
        CONSTRAINT [FK_Imagens_AspNetUsers_UtilizadorId] FOREIGN KEY ([UtilizadorId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_Imagens_Categorias_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [Categorias] ([Id]),
        CONSTRAINT [FK_Imagens_Estabelecimentos_EstabelecimentoId] FOREIGN KEY ([EstabelecimentoId]) REFERENCES [Estabelecimentos] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE TABLE [ReservasAlojamentos] (
        [ReservaId] int NOT NULL,
        [AlojamentoId] int NOT NULL,
        [Quantidade] int NOT NULL,
        [PrecoNoite] decimal(10,2) NOT NULL,
        [Subtotal] decimal(10,2) NOT NULL,
        CONSTRAINT [PK_ReservasAlojamentos] PRIMARY KEY ([ReservaId], [AlojamentoId]),
        CONSTRAINT [FK_ReservasAlojamentos_Alojamentos_AlojamentoId] FOREIGN KEY ([AlojamentoId]) REFERENCES [Alojamentos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ReservasAlojamentos_Reservas_ReservaId] FOREIGN KEY ([ReservaId]) REFERENCES [Reservas] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Alojamentos_CategoriaId] ON [Alojamentos] ([CategoriaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Alojamentos_EstabelecimentoId] ON [Alojamentos] ([EstabelecimentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_AlojamentosCaracteristicas_CaracteristicaId] ON [AlojamentosCaracteristicas] ([CaracteristicaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Categorias_CategoriaPaiId] ON [Categorias] ([CategoriaPaiId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Cidades_PaisId] ON [Cidades] ([PaisId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Disponibilidades_AlojamentoId] ON [Disponibilidades] ([AlojamentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Estabelecimentos_MoradaId] ON [Estabelecimentos] ([MoradaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_EstabelecimentosCaracteristicas_CaracteristicaId] ON [EstabelecimentosCaracteristicas] ([CaracteristicaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Faturas_Numero] ON [Faturas] ([Numero]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Faturas_PagamentoId] ON [Faturas] ([PagamentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Favoritos_EstabelecimentoId] ON [Favoritos] ([EstabelecimentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Imagens_AlojamentoId] ON [Imagens] ([AlojamentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Imagens_CategoriaId] ON [Imagens] ([CategoriaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Imagens_EstabelecimentoId] ON [Imagens] ([EstabelecimentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Imagens_UtilizadorId] ON [Imagens] ([UtilizadorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Moradas_CidadeId] ON [Moradas] ([CidadeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Pagamentos_ReservaId] ON [Pagamentos] ([ReservaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Reservas_Codigo] ON [Reservas] ([Codigo]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_Reservas_UtilizadorId] ON [Reservas] ([UtilizadorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_ReservasAlojamentos_AlojamentoId] ON [ReservasAlojamentos] ([AlojamentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    CREATE INDEX [IX_UtilizadoresMoradas_MoradaId] ON [UtilizadoresMoradas] ([MoradaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218220702_BDInicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218220702_BDInicial', N'8.0.21');
END;
GO

COMMIT;
GO

